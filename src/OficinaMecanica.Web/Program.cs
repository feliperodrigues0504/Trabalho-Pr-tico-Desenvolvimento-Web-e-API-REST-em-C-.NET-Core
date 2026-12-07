using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using OficinaMecanica.Application;
using OficinaMecanica.Infrastructure;
using OficinaMecanica.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// String de conexão lida do appsettings.json (nada de senha fixa no código)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "A connection string 'DefaultConnection' não foi encontrada no appsettings.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Injeção de dependência das camadas (repositórios + serviços)
builder.Services
    .AddInfrastructure()
    .AddApplication();

builder.Services.AddControllersWithViews(options =>
{
    // Mensagens padrão de validação/model binding em português
    var mensagens = options.ModelBindingMessageProvider;
    mensagens.SetValueMustNotBeNullAccessor(_ => "Este campo é obrigatório.");
    mensagens.SetMissingBindRequiredValueAccessor(campo => $"O campo {campo} é obrigatório.");
    mensagens.SetMissingKeyOrValueAccessor(() => "Este campo é obrigatório.");
    mensagens.SetMissingRequestBodyRequiredValueAccessor(() => "O corpo da requisição é obrigatório.");
    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para o campo {campo}.");
    mensagens.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetUnknownValueIsInvalidAccessor(campo => $"O valor informado para o campo {campo} é inválido.");
    mensagens.SetNonPropertyUnknownValueIsInvalidAccessor(() => "O valor informado é inválido.");
    mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido.");
    mensagens.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
    mensagens.SetNonPropertyValueMustBeANumberAccessor(() => "O campo deve ser um número.");
});

// Mantém acentos (ç, ã, é...) legíveis no HTML gerado, sem virar &#xE7;
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Documento OpenAPI usado pelo Swagger UI
builder.Services.AddOpenApi();

var app = builder.Build();

// Cultura invariante na leitura dos formulários/JSON: o separador decimal é sempre o ponto
// (ex.: 150.50), igual ao <input type="number"> do navegador e ao JSON da API.
// A exibição em R$ e dd/MM/yyyy é feita explicitamente nas Views (Helpers/Formatacao.cs).
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture),
    SupportedCultures = [CultureInfo.InvariantCulture],
    SupportedUICultures = [CultureInfo.InvariantCulture]
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Oficina Mecânica API v1");
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Rotas da API REST ([ApiController] + api/[controller])
app.MapControllers();

// Rotas do MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
