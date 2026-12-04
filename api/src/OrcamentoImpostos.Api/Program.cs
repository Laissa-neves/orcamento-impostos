using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Api;
using OrcamentoImpostos.Api.Endpoints;
using OrcamentoImpostos.Application;
using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Infrastructure;
using OrcamentoImpostos.Infrastructure.Persistencia;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// enums trafegam pelo nome ("SimplesNacional", "III"), tanto nas rotas quanto no Swagger
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// JSON malformado ou parâmetro faltando vira exceção, para sair no mesmo formato de erro das regras
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
builder.Services.AddExceptionHandler<TratadorDeErros>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Orçamento com impostos", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "OrcamentoImpostos.Api.xml"));
});

var origens = builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? ["http://localhost:3000"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health", async (AppDbContext db, CancellationToken ct) =>
        await db.Database.CanConnectAsync(ct)
            ? Results.Ok(new { status = "ok" })
            : Results.Json(new { status = "sem banco" }, statusCode: StatusCodes.Status503ServiceUnavailable))
    .WithTags("Saúde");

app.MapClientes();
app.MapOrcamentos();
app.MapSimples();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var relogio = scope.ServiceProvider.GetRequiredService<IRelogio>();
    await InicializadorDoBanco.InicializarAsync(db, relogio.Agora);
}

app.Run();

public partial class Program;
