using Microsoft.Extensions.FileProviders;

namespace MayelaPlumbing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Serve static files (HTML, CSS, JS, images)
            app.UseStaticFiles();

            // If you want to serve files from a specific folder
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
                RequestPath = ""
            });

            // Enable default files (index.html, default.html, etc.)
            app.UseDefaultFiles();

            // Add endpoints
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Map fallback to index.html for SPA-like behavior
            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}
