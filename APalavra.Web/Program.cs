using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using APalavra.Application.Services;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;
using APalavra.Infrastructure.Repositories;
using APalavra.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados
var provider = builder.Configuration["DatabaseProvider"] ?? "SQLite";
var connStr  = builder.Configuration.GetConnectionString("Default")
               ?? "Data Source=apalavra-premium.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (provider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connStr);
    else
        options.UseSqlite(connStr);
});

// Apenas Razor Pages
builder.Services.AddRazorPages();

// Autenticação
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/admin/logout";
        options.AccessDeniedPath = "/login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Name = "apalavra.auth";
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// DI dos serviços
builder.Services.AddScoped<IPalavraRepository, PalavraRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IComentarioRepository, ComentarioRepository>();
builder.Services.AddScoped<ICurtidaRepository, CurtidaRepository>();
builder.Services.AddScoped<IInscritoNewsletterRepository, InscritoNewsletterRepository>();

builder.Services.AddScoped<PalavraService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<NewsletterService>();
builder.Services.AddScoped<CurtidaService>();
builder.Services.AddScoped<ComentarioService>();

builder.Services.AddScoped<IHtmlSanitizer, HtmlSanitizer>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IEncryptionService, AesEncryptionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h["X-Frame-Options"] = "SAMEORIGIN";
    h["X-Content-Type-Options"] = "nosniff";
    h["Referrer-Policy"] = "no-referrer";
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    await DatabaseSeeder.SeedAsync(db);
}

app.Run();
