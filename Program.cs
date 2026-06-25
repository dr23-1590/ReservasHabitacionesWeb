using ReservasHabitacionesWeb.Components;
using ReservasHabitacionesWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Agrega los servicios de Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Lee la URL base del WebAPI desde appsettings.json
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];

// Configura HttpClient para conectarse al WebAPI
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl!)
});

// Registra los servicios creados por nosotros usando inyección de dependencias
builder.Services.AddScoped<IHabitacionService, HabitacionService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

var app = builder.Build();

// Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

// Mapea los componentes de Blazor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();