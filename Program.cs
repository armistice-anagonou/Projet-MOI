using Moi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllersWithViews();
builder.Services.AjouterBaseDeDonnees(builder.Configuration);

var app = builder.Build();

app.AppliquerMigrations();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erreur/500");
    app.UseHsts();
}
else
{
    app.UseHttpsRedirection(); // en production, Render gère déjà le HTTPS
}

app.UseStatusCodePagesWithReExecute("/erreur/{0}");
app.UseStaticFiles();
app.UseRouting();

// Pour UptimeRobot : ne touche pas à la base.
app.MapMethods("/health", new[] { "GET", "HEAD" }, () => Results.Ok("OK"));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();