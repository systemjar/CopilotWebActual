using Application.DTOs.Empresas;
using Application.Interfaces.Empresas;
using Application.Validators.Empresas;
using Business.UseCases;
using Domain.Repositories.Empresas;
using FluentValidation;
using Infrastucture.Data;
using Infrastucture.Persistence.Repositories.Empresas;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Web.Components;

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

//Repositorios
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