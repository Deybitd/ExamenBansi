using Examen.Application.Interfaces;
using Examen.Application.Services;
using Examen.Domain.Interfaces;
using Examen.FrontEndMVC.Services;
using Examen.SP.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? "http://localhost:5212";
if (!apiBaseUrl.EndsWith('/')) apiBaseUrl += "/";

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddHttpClient("AuthClient");
builder.Services.AddTransient<JwtAuthHandler>();

builder.Services.AddHttpClient<ExamenApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
}).AddHttpMessageHandler<JwtAuthHandler>();

builder.Services.AddKeyedScoped<IExamenService>("EF",
    (sp, _) => sp.GetRequiredService<ExamenApiService>());

builder.Services.AddKeyedScoped<IExamenService>("SP", (_, _) =>
    new ExamenService(new ExamenSPRepository(connectionString)));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Examen}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
