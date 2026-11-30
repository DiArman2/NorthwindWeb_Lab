using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Mensajes de DataAnnotations en español
    options.ModelMetadataDetailsProviders.Add(new SpanishValidationMetadataProvider());

    // Mensajes de enlace de modelo (ModelState) en español
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"El valor '{value}' no es válido para {field}.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Falta un valor para {field}.");
    messages.SetMissingKeyOrValueAccessor(() => "Falta un valor obligatorio.");
    messages.SetMissingRequestBodyRequiredValueAccessor(() => "El cuerpo de la solicitud es obligatorio.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor ingresado no es válido.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "El valor debe ser un número.");
    messages.SetUnknownValueIsInvalidAccessor(field => $"El valor ingresado para {field} no es válido.");
    messages.SetValueMustBeANumberAccessor(field => $"El campo {field} debe ser un número.");
    messages.SetValueMustNotBeNullAccessor(field => $"El campo {field} es obligatorio.");
});

builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Cultura fija es-EC: mismos formatos de número y fecha en cualquier equipo
var culture = new CultureInfo("es-EC");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = [culture],
    SupportedUICultures = [culture]
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
