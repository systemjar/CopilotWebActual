using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Application.Services.Empresas;
using Application.Validators.Empresas;
using Domain.Repositories.Empresas;
using Domain.Repositories.Genericos;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.Persistence.Repositories.Empresas;
using Infrastructure.Persistence.Repositories.Genericos;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Presentation.WebApp.Shared.Services;
using Web.Components;
using Web.Components.Common.Services;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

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

//Repositorios
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();

// MudBlazor
builder.Services.AddMudServices();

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