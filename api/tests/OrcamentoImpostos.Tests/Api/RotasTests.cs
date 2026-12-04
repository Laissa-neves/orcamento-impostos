using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrcamentoImpostos.Tests.Api;

public sealed class RotasTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _http = factory.CreateClient();

    private static async Task<JsonElement> Json(HttpResponseMessage resposta) =>
        JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement;

    [Fact]
    public async Task Health_confere_o_banco()
    {
        var resposta = await _http.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("ok", (await Json(resposta)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Swagger_documenta_as_rotas()
    {
        var documento = await _http.GetStringAsync("/swagger/v1/swagger.json");
        Assert.Contains("\"/orcamentos/{id}/pdf\"", documento);
        Assert.Contains("\"/simples/simulacao\"", documento);
        Assert.Contains("\"SimplesNacional\"", documento);
    }

    [Fact]
    public async Task Sobe_com_os_dados_de_exemplo()
    {
        var clientes = await Json(await _http.GetAsync("/clientes"));
        Assert.True(clientes.GetArrayLength() >= 6);
        Assert.Contains(clientes.EnumerateArray(), c => c.GetProperty("cnpj").GetString() == "QM.7R2.K5T/0001-16");
    }

    [Fact]
    public async Task Cnpj_invalido_volta_400_com_o_campo()
    {
        var resposta = await _http.PostAsJsonAsync("/clientes", new
        {
            razaoSocial = "Empresa Teste Ltda",
            cnpj = "12.345.678/0001-00",
            regime = "LucroReal",
        });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var corpo = await Json(resposta);
        Assert.Equal("CNPJ inválido. Confira os números.", corpo.GetProperty("fields").GetProperty("cnpj").GetString());
    }

    [Fact]
    public async Task Regime_desconhecido_volta_400()
    {
        var resposta = await _http.PostAsJsonAsync("/clientes", new { razaoSocial = "Teste", cnpj = "49.720.352/0001-00", regime = "Mei" });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Contains("Requisição inválida", (await Json(resposta)).GetProperty("error").GetString());
    }

    [Fact]
    public async Task Fluxo_de_cliente_orcamento_e_pdf()
    {
        var cliente = await _http.PostAsJsonAsync("/clientes", new
        {
            razaoSocial = "Estúdio Maré Design Ltda",
            cnpj = "99363983000198",
            regime = "SimplesNacional",
            anexo = "III",
            sujeitoAoFatorR = false,
        });
        Assert.Equal(HttpStatusCode.Created, cliente.StatusCode);
        var clienteId = (await Json(cliente)).GetProperty("id").GetInt32();

        var orcamento = await _http.PostAsJsonAsync("/orcamentos", new
        {
            clienteId,
            titulo = "Identidade visual",
            itens = new[] { new { descricao = "Logotipo", quantidade = 1, valorUnitario = 10_000m } },
            rbt12 = 500_000m,
        });
        Assert.Equal(HttpStatusCode.Created, orcamento.StatusCode);
        var corpo = await Json(orcamento);
        Assert.Equal(0.09972m, corpo.GetProperty("simples").GetProperty("aliquotaEfetiva").GetDecimal());
        Assert.Equal(997.20m, corpo.GetProperty("simples").GetProperty("impostoEstimado").GetDecimal());
        Assert.Equal("III", corpo.GetProperty("simples").GetProperty("anexo").GetString());
        Assert.Equal($"/orcamentos/{corpo.GetProperty("id").GetInt32()}", orcamento.Headers.Location?.OriginalString);

        var pdf = await _http.GetAsync($"/orcamentos/{corpo.GetProperty("id").GetInt32()}/pdf");
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        var exclusao = await _http.DeleteAsync($"/clientes/{clienteId}");
        Assert.Equal(HttpStatusCode.Conflict, exclusao.StatusCode);
    }

    [Fact]
    public async Task Erro_no_item_aponta_a_linha()
    {
        var resposta = await _http.PostAsJsonAsync("/orcamentos", new
        {
            clienteId = 5,
            titulo = "Material",
            itens = new[] { new { descricao = "Caneta", quantidade = 0, valorUnitario = 1m } },
        });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.True((await Json(resposta)).GetProperty("fields").TryGetProperty("itens[0].quantidade", out _));
    }

    [Fact]
    public async Task Simulacao_pela_query_string()
    {
        var resposta = await _http.GetAsync("/simples/simulacao?anexo=III&rbt12Atual=300000&faturamentoAdicional=200000");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await Json(resposta);
        Assert.True(corpo.GetProperty("mudouDeFaixa").GetBoolean());
        Assert.Equal(3, corpo.GetProperty("projetado").GetProperty("faixa").GetInt32());
    }

    [Fact]
    public async Task Simulacao_invalida_volta_400()
    {
        var resposta = await _http.GetAsync("/simples/simulacao?anexo=III&rbt12Atual=300000&faturamentoAdicional=0");
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.True((await Json(resposta)).GetProperty("fields").TryGetProperty("faturamentoAdicional", out _));
    }

    [Fact]
    public async Task Anexos_vem_com_as_faixas()
    {
        var anexos = await Json(await _http.GetAsync("/simples/anexos"));
        Assert.Equal(5, anexos.GetArrayLength());
        Assert.Equal(0.155m, anexos[4].GetProperty("faixas")[0].GetProperty("aliquotaNominal").GetDecimal());
    }

    [Theory]
    [InlineData("/orcamentos/9999")]
    [InlineData("/orcamentos/9999/pdf")]
    [InlineData("/clientes/9999")]
    public async Task Inexistente_volta_404(string rota) =>
        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync(rota)).StatusCode);

    [Fact]
    public async Task Cors_libera_o_front()
    {
        var pedido = new HttpRequestMessage(HttpMethod.Options, "/clientes");
        pedido.Headers.Add("Origin", "http://localhost:3000");
        pedido.Headers.Add("Access-Control-Request-Method", "POST");
        var resposta = await _http.SendAsync(pedido);
        Assert.Equal("http://localhost:3000", resposta.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }
}
