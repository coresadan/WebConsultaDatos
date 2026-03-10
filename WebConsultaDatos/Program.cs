using WebConsultaDatos.Components;
using WebConsultaDatos.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- SECCIÓN DE SERVICIOS ---

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddSingleton<ActualizacionService>();

var app = builder.Build();

// --- SECCIÓN DE CONFIGURACIÓN DEL SISTEMA ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}


app.UseAntiforgery();
app.MapStaticAssets();

// La "Puerta de Entrada" (Endpoint para el Webhook)
// Aquí es donde llamará tu API (localhost:5194/api/notificar-cambio)
app.MapPost("/api/notificar-cambio", (ActualizacionService service) =>
{
    service.NotificarCambio();
    return Results.Ok();
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// Clase auxiliar (puedes ponerla aquí mismo al final o en un archivo aparte)
public class ActualizacionService
{
    public event Action? OnNuevaPieza;
    public void NotificarCambio() => OnNuevaPieza?.Invoke();
}