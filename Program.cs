using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 1. Configurar Autenticación basada en Cookies Seguras
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "AppSessionCookie";
        options.Cookie.HttpOnly = true; // Protege contra XSS
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Requiere HTTPS
        options.Cookie.SameSite = SameSiteMode.None; // Necesario si Angular y .NET corren en puertos/dominios distintos
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        
        // Evitar redirección HTML en APIs; devolver códigos HTTP 401/403 puros
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// 2. Protección CSRF / XSRF
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
});

// 3. CORS permitiendo credenciales (withCredentials)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AngularPolicy");
app.UseAuthentication();
app.UseAuthorization();

// Middleware para enviar el token XSRF en una cookie legible por Angular
app.Use(async (context, next) =>
{
    var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
    var tokens = antiforgery.GetAndStoreTokens(context);
    context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
    {
        HttpOnly = false, // Angular necesita leer esta cookie para enviarla en el header X-XSRF-TOKEN
        Secure = true,
        SameSite = SameSiteMode.None
    });
    await next();
});

app.MapControllers();
app.Run();
