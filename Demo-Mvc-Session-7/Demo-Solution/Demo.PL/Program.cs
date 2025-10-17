using Demo_DAL.Data.Context;
using Microsoft.EntityFrameworkCore;
using Demo_DAL.Data.Repositories.Interfaces;
using Demo_DAL.Data.Repositories.Classes;
using Demo_BLL.Services.Classes;
using Demo_BLL.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Demo_BLL.Profiles;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

            });

            // Register DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.UseLazyLoadingProxies();
            });

            // Register Repositories
            builder.Services.AddScoped<IDepartment_Repository, Department_Repository>();
            builder.Services.AddScoped<IEmployee_Repository, Employee_Repository>();

            builder.Services.AddScoped<IDepartment_Service, Department_Service>();
            builder.Services.AddScoped<IEmployee_Services, Employee_Service>();


            // Register AutoMapper with the Mapping_Profile

            //builder.Services.AddAutoMapper(typeof(Demo_BLL.Profiles.Mapping_Profile).Assembly);
            builder.Services.AddAutoMapper(m=>m.AddProfile(new Mapping_Profile()));


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
