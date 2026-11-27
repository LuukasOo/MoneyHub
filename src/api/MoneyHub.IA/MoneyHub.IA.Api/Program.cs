using MoneyHub.IA.IoC;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MoneyHub")
    ?? throw new InvalidOperationException("Configure 'ConnectionStrings:MoneyHub' no appsettings.");

builder.Services.AddMoneyHub(connectionString);

// API de Afiliados da Shopee (AppId/Secret via user-secrets ou variáveis de ambiente)
builder.Services.AddShopee(builder.Configuration);

// OpenAI para geração de textos (ApiKey via user-secrets ou variáveis de ambiente)
builder.Services.AddOpenAI(builder.Configuration);

// WhatsApp via uazapi (Token via user-secrets ou variáveis de ambiente)
builder.Services.AddUazapi(builder.Configuration);

// Envio das ofertas salvas (seção "Ofertas")
builder.Services.AddOfertasEnvio(builder.Configuration);


builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
var app = builder.Build();

app.UseExceptionHandler();

// Antes do Swagger: página e /openapi/v1.json precisam ficar na mesma origem
app.UseHttpsRedirection();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MoneyHub.IA"));

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
