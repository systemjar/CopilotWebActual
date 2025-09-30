using Application.DTOs.Access.Modulos;
using Application.DTOs.Empresas;
using Application.Interfaces.Access;
using Application.Interfaces.Empresas;
using Application.Interfaces.Users;
using Application.Services.Empresas;
using Application.Services.Users;
using Application.Validators.Access;
using Application.Validators.Empresas;
using Application.Validators.Users;
using Businnes.Services.Access;
using Domain.Interfaces.Common;
using Domain.Interfaces.Empresas;
using Domain.Interfaces.Genericos;
using FluentValidation;
using Infrastructure.Common;
using Infrastructure.Data;
using Infrastructure.Repositories.Empresas;
using Infrastructure.Repositories.Genericos;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Presentation.WebApp.Shared.Services;
using Web.Components;
using Web.Components.Auth;
using Web.Components.Common.Services;
using Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthenticationProviderJWT>();
builder.Services.AddScoped<Web.Services.AuthStateService>();
builder.Services.AddScoped<AuthenticationStateProvider, AuthenticationProviderJWT>(x => x.GetRequiredService<AuthenticationProviderJWT>());
builder.Services.AddScoped<ILoginService, AuthenticationProviderJWT>(x => x.GetRequiredService<AuthenticationProviderJWT>());

// Registrar HttpClient para consumir la API
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7238"); // URL de tu API
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servicios
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IValidator<CrearEmpresaDto>, CrearEmpresaDtoValidator>();
builder.Services.AddScoped<IValidator<ActualizarEmpresaDto>, ActualizarEmpresaDtoValidator>();
builder.Services.AddScoped<ConfirmDialogService>();
builder.Services.AddScoped<EstadoDeFormularioService>();
builder.Services.AddScoped<EmpresaGridService>();

// Servicios Modulos
builder.Services.AddScoped<IModuloService, ModuloService>();
builder.Services.AddScoped<IValidator<CrearModuloDto>, CrearModuloDtoValidator>();
builder.Services.AddScoped<IValidator<ActualizarModuloDto>, ActualizarModuloDtoValidator>();

// AuditLogger
builder.Services.AddScoped<IAuditLogger, AuditLogger>();

// context para tener el nombre del usuario
builder.Services.AddHttpContextAccessor();

//Repositorios
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();

// MudBlazor
builder.Services.AddMudServices();

//Fluent Validation
builder.Services.AddValidatorsFromAssemblyContaining<UpdateUserDtoValidator>();

// Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options => { options.DetailedErrors = true; });

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();