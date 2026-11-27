using Microsoft.EntityFrameworkCore;
using MyFinance.IA.Api.Handlers;
using MyFinance.IA.Api.Services;
using MyFinance.IA.Application.Interfaces;
using MyFinance.IA.Application.UseCases.Interfaces;
using MyFinance.IA.Infra.Data.Context;
using MyFinance.IA.IoC;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MyFinance")
    ?? throw new InvalidOperationException("Configure 'ConnectionStrings:MyFinance' no appsettings.");

// Banco SQLite, Unit of Work, repositórios e casos de uso
builder.Services.AddMyFinance(connectionString);

// PROVISÓRIO até existir autenticação: todas as requisições usam o mesmo usuário
builder.Services.AddScoped<IUsuarioAtual, UsuarioAtualDesenvolvimento>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MyFinance.IA"));

// Em desenvolvimento, cria/atualiza o banco SQLite ao subir a API
using var scope = app.Services.CreateScope();
await scope.ServiceProvider.GetRequiredService<MyFinanceDbContext>().Database.MigrateAsync();

// Cria "Despesas gerais" e "Receitas gerais" se ainda não existirem.
// TODO: quando existir usuário, chamar na criação da estrutura financeira de cada um.
var categoriasPadraoResult = await scope.ServiceProvider.GetRequiredService<IGarantirCategoriasPadraoUseCase>().ExecutarAsync();
if (categoriasPadraoResult.IsFailure)
    throw new InvalidOperationException($"Não foi possível criar as categorias padrão: {categoriasPadraoResult.Message}");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
