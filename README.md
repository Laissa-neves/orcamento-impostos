# orcamento-impostos

Orçamentos com o imposto do Simples Nacional já calculado. Cadastra o cliente com CNPJ, regime tributário e anexo, monta o orçamento com os itens, calcula a alíquota efetiva pela faixa de receita, gera o PDF e tem um simulador para responder "e se eu faturar X a mais?".

É um projeto de estudo. Empresas e CNPJs são fictícios.

## O que faz

- **Clientes** com CNPJ validado pelos dígitos verificadores, numérico ou alfanumérico, regime (Simples Nacional, Lucro Presumido, Lucro Real) e anexo do Simples (I a V) quando o regime é o Simples.
- **Orçamentos** com itens que entram e saem da lista, valores em reais com máscara e campos que dependem do cliente: só o Simples pede a receita dos últimos 12 meses, e só quem tem Fator R pede a folha de salários.
- **Cálculo do Simples Nacional** por anexo e faixa de RBT12, com a conta aberta na tela: alíquota nominal, parcela a deduzir, alíquota efetiva e DAS estimado sobre o orçamento.
- **Fator R**: para atividades dos Anexos III e V, a folha decide o anexo de cada orçamento.
- **Início de atividade**: empresa com menos de 12 meses usa o RBT12 proporcional.
- **Simulador** que soma um faturamento ao RBT12 e mostra a mudança de faixa, a variação da alíquota efetiva e quando a empresa passa do sublimite ou do limite do Simples.
- **PDF do orçamento** gerado na API.
- **Swagger** em `/swagger`.

## Stack

**API:** .NET 8, ASP.NET Core (minimal APIs), Entity Framework Core 8 com PostgreSQL (Npgsql), QuestPDF, Swagger (Swashbuckle) e xUnit.

**Front:** Next.js 16 (App Router), React 19, TypeScript, Tailwind CSS 4, TanStack Query, React Hook Form, Zod e Vitest.

Todos os formulários usam React Hook Form com schema Zod (`@hookform/resolvers`). Os schemas ficam em `web/src/schemas`, e os tipos saem deles com `z.infer`. Toda busca e envio de dados passa pelo TanStack Query.

## Como rodar

### Com Docker

```bash
docker compose up --build
```

Sobe o PostgreSQL, a API e o front. A API aplica as migrations e grava os dados de exemplo ao subir.

- Front: `http://localhost:3000`
- API: `http://localhost:5080`, com o Swagger em `http://localhost:5080/swagger`

A senha do banco tem um valor padrão para rodar sem configurar nada. Para trocar, copie `.env.example` para `.env` e mude `POSTGRES_PASSWORD`.

### Sem Docker

Precisa do .NET 8 SDK, do Node.js 22 e de um PostgreSQL. A conexão padrão é `Host=localhost;Database=orcamento;Username=orcamento;Password=orcamento`:

```bash
createuser --pwprompt orcamento   # senha: orcamento
createdb --owner orcamento orcamento
```

API, na porta 5080:

```bash
cd api
dotnet run --project src/OrcamentoImpostos.Api
```

Para outro banco, defina `ConnectionStrings__Banco` antes do `dotnet run`.

Front, na porta 3000, em outro terminal:

```bash
cd web
npm install
cp .env.example .env.local
npm run dev
```

Para criar uma migration nova:

```bash
cd api
dotnet tool restore
dotnet ef migrations add NomeDaMudanca -p src/OrcamentoImpostos.Infrastructure -s src/OrcamentoImpostos.Api -o Persistencia/Migrations
```

## API

| Método | Rota | O que faz |
|---|---|---|
| `GET` | `/clientes` | Clientes em ordem de razão social |
| `GET` | `/clientes/{id}` | Um cliente |
| `POST` | `/clientes` | Cadastra (`razaoSocial`, `cnpj`, `regime`, `anexo`, `sujeitoAoFatorR`) |
| `DELETE` | `/clientes/{id}` | Exclui, se o cliente não tiver orçamento (senão `409`) |
| `GET` | `/orcamentos` | Últimos 200 orçamentos (`?clienteId=` filtra) |
| `GET` | `/orcamentos/{id}` | Orçamento com itens e tributação |
| `POST` | `/orcamentos` | Cria e calcula o imposto |
| `GET` | `/orcamentos/{id}/pdf` | Orçamento em PDF |
| `GET` | `/simples/anexos` | Faixas dos Anexos I a V |
| `GET` | `/simples/simulacao` | `?anexo=III&rbt12Atual=300000&faturamentoAdicional=200000` |
| `GET` | `/health` | Situação da API e do banco |

Erros de regra voltam com `400`, a mensagem em `error` e o campo em `fields`. Erro em item aponta a linha: `itens[1].valorUnitario`.

```bash
curl -X POST http://localhost:5080/orcamentos \
  -H 'Content-Type: application/json' \
  -d '{"clienteId":4,"titulo":"App","itens":[{"descricao":"Desenvolvimento","quantidade":1,"valorUnitario":10000}],"rbt12":500000,"folha12Meses":100000}'
```

## Arquitetura

```
api/
  src/
    OrcamentoImpostos.Domain/          entidades e regras, sem dependência de nada
      Clientes/                        Cliente, Cnpj, regime e anexo
      Simples/                         tabelas, calculadora, Fator R e RBT12 proporcional
      Orcamentos/                      Orcamento e itens
    OrcamentoImpostos.Application/     commands, queries, handlers e interfaces
    OrcamentoImpostos.Infrastructure/  EF Core, migrations, repositórios, dados de exemplo e PDF
    OrcamentoImpostos.Api/             rotas, Swagger e conversão de erro em HTTP
  tests/OrcamentoImpostos.Tests/       xUnit
web/
  src/
    app/          páginas
    components/   formulários e tabelas por assunto
    schemas/      schemas Zod
    lib/          cliente da API, CNPJ, moeda e regras dos campos
  tests/
```

As dependências apontam para dentro: a Api conhece a Infrastructure, que implementa as interfaces da Application, que usa o Domain. O Domain não referencia nenhum pacote.

**CQRS.** O que muda estado é command (`CriarClienteCommand`, `CriarOrcamentoCommand`, `ExcluirClienteCommand`) e o que só lê é query (`ListarOrcamentosQuery`, `SimularFaturamentoQuery`, `GerarPdfOrcamentoQuery`). Cada um tem o seu handler, registrado no contêiner de injeção por varredura do assembly. A rota recebe o handler pronto (`ICommandHandler<CriarOrcamentoCommand, OrcamentoDto>`) e chama `Handle`. Não usei MediatR: com um handler por mensagem e sem pipeline de comportamentos, a injeção direta resolve com duas interfaces e deixa claro o que cada rota executa.

**Regras ficam no domínio.** `Cliente.Criar` recusa anexo fora do Simples e Fator R fora dos Anexos III e V. `Orcamento.Criar` soma os itens, escolhe o anexo pelo Fator R e calcula o imposto. O handler busca o cliente, monta o RBT12 de início de atividade e grava. O front repete as mesmas regras nos schemas Zod, para avisar antes de enviar, mas quem decide é a API.

## Regra de cálculo

```
alíquota efetiva = (RBT12 x alíquota nominal - parcela a deduzir) / RBT12
DAS estimado     = valor do orçamento x alíquota efetiva
```

RBT12 é a receita bruta dos 12 meses anteriores ao mês do orçamento. Ela define a faixa, e a faixa traz a alíquota nominal e a parcela a deduzir.

**Exemplo.** Cliente do Anexo III com RBT12 de R$ 500.000,00 cai na 3ª faixa (R$ 360.000,01 a R$ 720.000,00), com nominal de 13,5% e parcela de R$ 17.640,00:

```
(500.000,00 x 0,135 - 17.640,00) / 500.000,00 = 49.860,00 / 500.000,00 = 9,972%
orçamento de R$ 13.200,00 x 9,972% = R$ 1.316,30
```

Com Fator R, o anexo sai da folha. Folha de R$ 150.000,00 sobre RBT12 de R$ 500.000,00 dá 30%, igual ou acima de 28%, e o cálculo é o do Anexo III acima. Com folha de R$ 100.000,00 o fator é 20%, e vale o Anexo V: `(500.000,00 x 0,195 - 9.900,00) / 500.000,00 = 17,52%`.

Esses dois casos estão nos dados de exemplo e nos testes.

**Fonte.** As tabelas são as dos Anexos I a V da [Lei Complementar 123/2006](https://www.planalto.gov.br/ccivil_03/leis/lcp/lcp123.htm), na redação da Lei Complementar 155/2016, em vigor desde 2018. Ficam em um lugar só, `api/src/OrcamentoImpostos.Domain/Simples/TabelasSimplesNacional.cs`. A fórmula da alíquota efetiva é a do art. 18, § 1º-A, e o Fator R, a dos § 5º-J e § 5º-M.

**Arredondamento.** A alíquota efetiva fica com 6 casas (9,9720%) e o imposto é arredondado em centavos, com meio centavo para cima. Cada item é arredondado em centavos antes da soma.

## Decisões e limites

- **PDF na API, com QuestPDF (licença Community).** O PDF usa os mesmos números gravados no banco, sem refazer conta no navegador, sai igual para qualquer cliente da API e é testado no xUnit. A licença Community é gratuita para pessoa física e empresa com faturamento anual abaixo de US$ 1 milhão.
- **O RBT12 é informado, não apurado.** O sistema não guarda o histórico de faturamento do cliente. Quem faz o orçamento digita a receita dos últimos 12 meses, ou os meses de atividade e a receita acumulada.
- **O orçamento guarda o retrato da tributação.** Regime, anexo, faixa, alíquotas e imposto ficam gravados. Mudar o cliente depois não altera o que já foi orçado.
- **DAS estimado, não apurado.** O DAS real é calculado sobre a receita do mês inteiro e repartido entre os tributos (IRPJ, CSLL, PIS, COFINS, CPP, ICMS, ISS). Aqui é o valor do orçamento vezes a alíquota efetiva, o que serve para precificar.
- **Limite de R$ 4,8 milhões.** RBT12 acima do limite é recusado no orçamento, e no simulador aparece como "fora do Simples". A tolerância de 20% de excesso e a exclusão só no ano seguinte não foram tratadas.
- **Sublimite de R$ 3,6 milhões.** Acima dele o ICMS e o ISS saem do DAS. O simulador avisa, mas o cálculo não separa esses tributos.
- **Início de atividade.** No primeiro mês, o RBT12 é a receita do mês vezes 12, e a receita do mês é o próprio orçamento. Do 2º ao 12º mês, é a média dos meses anteriores vezes 12. A folha do Fator R é usada como informada, sem proporcionalizar.
- **RBT12 zero.** A fórmula divide por zero. Vale a alíquota nominal da 1ª faixa, que é o limite da fórmula, já que a 1ª faixa não tem parcela a deduzir. No Fator R com receita zero, o fator é 1 se houver folha e 0,01 se não houver.
- **Anexo IV.** A contribuição previdenciária patronal desse anexo é paga fora do DAS e não entra na estimativa.
- **Lucro Presumido e Lucro Real ficam sem cálculo.** O cliente pode ser cadastrado e receber orçamento, que sai sem estimativa de imposto. Calcular os dois exige presunção por atividade, regime de PIS e COFINS e, no Real, o lucro contábil, o que foge do escopo.
- **O simulador soma, não desliza a janela.** O RBT12 projetado é o de hoje mais o valor simulado. Os meses que sairiam da janela de 12 meses não são descontados.
- **CNPJ alfanumérico.** A validação segue a IN RFB 2.229/2024: letras maiúsculas nas 12 primeiras posições e cada caractere valendo o código ASCII menos 48 no cálculo do dígito. O CNPJ é gravado sem máscara e é único.
- **Dados fictícios.** Os CNPJs dos dados de exemplo e dos testes foram gerados ao acaso com dígitos verificadores válidos. Não foi conferido na Receita se algum está atribuído a uma empresa. As razões sociais são inventadas.
- **Sem login.** Qualquer pessoa com acesso à API cadastra e exclui clientes.
- **Testes com SQLite.** Os testes de handler, repositório e rota usam SQLite em memória criado pelo modelo do EF Core, sem as migrations, que são específicas do PostgreSQL. As migrations e o `docker compose` são exercitados no CI, que sobe os três serviços e confere a API, o PDF e o front.

## Testes

```bash
cd api && dotnet test
cd web && npm test
```

Na API são 275 testes. O cálculo do Simples tem 161: a alíquota nominal e a parcela das 30 faixas conferidas com a lei, a alíquota efetiva em cada faixa de cada anexo com o valor calculado à parte, as 12 fronteiras de faixa nos 5 anexos (R$ 180.000,00 fica na 1ª faixa, R$ 180.000,01 vai para a 2ª), limite de R$ 4,8 milhões, RBT12 zero, arredondamento, Fator R em 28% e logo abaixo, e RBT12 proporcional de início de atividade. O resto cobre CNPJ válido e inválido (numérico e alfanumérico), as regras de cliente e orçamento, os handlers com o banco em memória, a gravação e leitura pelo EF Core, e as rotas com `WebApplicationFactory`, incluindo Swagger, PDF, erros `400`, `404` e `409` e CORS.

No front são 72 testes dos schemas Zod (cliente, orçamento e simulador), da máscara de moeda e de CNPJ, das regras dos campos que dependem do regime e do anexo, da conversão do formulário para o que vai à API e do cliente da API.
