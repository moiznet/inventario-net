using Inventario.Api.Services ;
using Inventario.Api.Options;
using Inventario.Api.Errores; 
using Inventario.Api.Data;
using Inventario.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// ── FASE 1: registrar servicios ──
builder.Services.AddControllers();  // conecta con los controllers
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// crear documentacio
builder.Services.AddOpenApi(o =>
    o.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//options
builder.Services.AddOptions<InventarioOptions>()                       // ← paréntesis VACÍOS
    .Bind(builder.Configuration.GetSection(InventarioOptions.Seccion)) // ← la sección va AQUÍ
    .ValidateDataAnnotations()
    .ValidateOnStart();          

builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration("Jwt")
    .ValidateDataAnnotations()
    .ValidateOnStart();

//jwt and autentication

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;   // deja los claims con sus nombres cortos: "sub", "role"
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),   // tolerancia de reloj (por defecto son 5 minutos)
            RoleClaimType = "role",                 // para que [Authorize(Roles = ...)] lea este claim
            NameClaimType = JwtRegisteredClaimNames.Email,
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("GestionaProductos", p => p.RequireRole("Admin"));
    options.AddPolicy("CreaPedidos",       p => p.RequireRole("Admin", "Vendedor"));
    options.AddPolicy("CorreoCorporativo", p => p.RequireAssertion(ctx =>
        ctx.User.FindFirst("email")?.Value.EndsWith("@inventario.com") == true));
});


builder.Services.AddAuthorization();
builder.Services.AddScoped<ITokenService, TokenService>();


builder.Services.AddScoped<IProductoService, ProductoServices>();   // scope por que usan dbcontext
builder.Services.AddScoped<ICategoriaService, CategoriaServices>(); // scope por que usan dbcontext
builder.Services.AddScoped<IPedidoService, PedidoService>();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))); // registro de DbContext con SQL Server



var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy => policy
        .WithOrigins(origenes)          // SOLO estos orígenes
        .AllowAnyHeader()               // Authorization, Content-Type...
        .AllowAnyMethod());             // GET, POST, PUT, DELETE
});



var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    var adminEmail = app.Configuration["AdminInicial:Email"];
    var adminPassword = app.Configuration["AdminInicial:Password"];

    if (adminEmail is not null && adminPassword is not null)
    {
        using var scope = app.Services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        await authService.RegistrarAsync(adminEmail, adminPassword, RolUsuario.Admin);   // si ya existe, no hace nada
    }
}


// ── FASE 2: configurar el pipeline (middleware) ──

var logger = app.Logger;

app.UseExceptionHandler();          // 1. primero: atrapa errores de todo lo que sigue


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // epxone openapi para desarrollo
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Inventario API"));
}

app.Use(async (context, next) =>
{
    // ANTES: la petición va de entrada
    var inicio = DateTime.UtcNow;
 
    await next(context);     // pasa a la siguiente pieza

    // DESPUÉS: la respuesta va de salida
    var ms = (DateTime.UtcNow - inicio).TotalMilliseconds;
    logger.LogInformation("{Method} {Path} → {StatusCode}  ({TiempoMs:F0} ms)",context.Request.Method, context.Request.Path,context.Response.StatusCode,ms);
    
});


app.UseHttpsRedirection();   // redirige solicitudes http a https

app.UseCors("Angular"); 

app.UseAuthentication();   // ¿quién eres? lee y valida el JWT, y llena HttpContext.User
app.UseAuthorization();    // ¿puedes? revisa [Authorize], roles y policies-

app.MapControllers(); //conecta las rutas con os controllers

app.Run(); // ejecuta el servidor
