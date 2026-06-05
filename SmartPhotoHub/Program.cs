using Microsoft.EntityFrameworkCore;
using SmartPhotoHub.Context;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);

var url = builder.Configuration["KeyVaultUri"];
if (!string.IsNullOrEmpty(url))
{
    try
    {
        builder.Configuration.AddAzureKeyVault(new Uri(url), new DefaultAzureCredential());
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Key Vault connection failed: {ex.Message}");
    }
}
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration["DefaultConnection"]);
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
