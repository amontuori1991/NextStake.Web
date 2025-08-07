using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using NextStake.Web.Data;
using NextStake.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

// ?? Percorso in cui salvare il DB
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "Database", "bFootball.db");

// ?? Scarica il file dal Drive se non presente
var dbDownloaded = await DriveDownloader.DownloadDbIfNotExistsAsync(dbPath);
builder.Configuration["DatabaseDownloaded"] = dbDownloaded.ToString();


// ?? Aggiungi il contesto SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// ?? MVC + Sessioni
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");


app.Run();
