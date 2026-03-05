using WebConsultaDatos.Components;
using WebConsultaDatos.Data; 
using Microsoft.EntityFrameworkCore; 

var builder = WebApplication.CreateBuilder(args);

// --- SECCIÓN DE SERVICIOS (Configuramos las herramientas) ---

// 1. Agregamos los servicios de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. REGISTRAMOS TU BASE DE DATOS (El "Enchufe")
builder.Services.AddDbContext<AppDbContext>();

var app = builder.Build();

// --- SECCIÓN DE CONFIGURACIÓN DEL SISTEMA (El pipeline) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

// 3. Mapeamos los componentes y activamos el modo interactivo del servidor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();