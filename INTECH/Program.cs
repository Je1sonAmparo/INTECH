using ApexCharts;
using INTECH.Context;
using INTECH.Services;
using INTECH.Components;
using INTECH.Components.Account;
using INTECH.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddSingleton<SesionesAbiertas>();
builder.Services.AddScoped<CircuitHandler, SesionCircuitHandler>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = false;

    options.Events.OnSignedIn = context =>
    {
        var usuarioId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId != null)
        {
            var sesionesAbiertas = context.HttpContext.RequestServices.GetRequiredService<SesionesAbiertas>();
            sesionesAbiertas.RegistrarActividad(usuarioId);
        }
        return Task.CompletedTask;
    };

    options.Events.OnValidatePrincipal = async context =>
    {
        var usuarioId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioId != null)
        {
            var sesionesAbiertas = context.HttpContext.RequestServices.GetRequiredService<SesionesAbiertas>();
            if (sesionesAbiertas.Expirada(usuarioId, TimeSpan.FromMinutes(30)))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                return;
            }
            sesionesAbiertas.RegistrarActividad(usuarioId);
        }

        await SecurityStampValidator.ValidatePrincipalAsync(context);
    };
});

var ConStr = builder.Configuration.GetConnectionString("SqlConStr") ?? throw new InvalidOperationException("Connection string 'SqlConStr' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(ConStr));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDbContextFactory<Contexto>(options =>
    options.UseSqlServer(ConStr));

builder.Services.AddScoped<EstadosSolicitudesService>();
builder.Services.AddScoped<SolicitudesService>();
builder.Services.AddScoped<ClientesService>();
builder.Services.AddScoped<LevantamientosService>();
builder.Services.AddScoped<AgendasService>();
builder.Services.AddScoped<OrdenesTrabajoService>();
builder.Services.AddScoped<TiposComprobantesService>();
builder.Services.AddScoped<MetodosPagoService>();
builder.Services.AddScoped<CobrosService>();
builder.Services.AddScoped<HistorialesService>();
builder.Services.AddScoped<CategoriasServiciosService>();
builder.Services.AddScoped<ServiciosService>();
builder.Services.AddScoped<ProveedoresService>();
builder.Services.AddScoped<CategoriasArticulosService>();
builder.Services.AddScoped<ArticulosService>();
builder.Services.AddScoped<EntradasService>();
builder.Services.AddScoped<CotizacionesService>();
builder.Services.AddScoped<NotificacionesService>();

builder.Services.AddBlazorBootstrap();
builder.Services.AddApexCharts();
builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
app.MapGet("/", (HttpContext http) =>
{
    if (http.User.IsInRole("Técnico"))
    {
        return Results.Redirect("/Tecnico/Inicio");
    }
    if (http.User.IsInRole("Gerente"))
    {
        return Results.Redirect("/Gerente/Inicio");
    }
    if (http.User.IsInRole("Administrador"))
    {
        return Results.Redirect("/Administrador/Usuario/Index");
    }
    if (http.User.Identity?.IsAuthenticated == true)
    {
        return Results.Redirect("/Account/Manage");
    }

    return Results.Redirect("/Account/Login");
});
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapHub<NotificacionesHub>("/notificacionesHub");

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
