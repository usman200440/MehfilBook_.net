using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;

namespace FYP__MehfilBook_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<FYP_Context>();
            builder.Services.AddMvc(options =>
            {
                options.Filters.Add(new ResponseCacheAttribute
                {
                    Location = ResponseCacheLocation.None,
                    NoStore = true
                });
            });
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Auth}/{id?}");

            app.Run();
        }
    }
}