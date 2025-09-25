using Microsoft.AspNetCore.Routing.Constraints;

namespace Demo_Mvc_Session_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            //CLR will  Create instance/ object of Controllers , context , Actions ,........................
            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");
            #region Static Segment
            app.MapGet("/mohamed", () => "Hello Mohamed!"); 
            #endregion
            #region Variable Segment
            //app.MapGet("/{name}", async (context) =>
            //  {
            //      var Name = context.GetRouteValue("name");
            //      await context.Response.WriteAsync($"Hello {Name}!");
            //  });
            //or
            app.MapGet("/{name}", async (context) =>

             await context.Response.WriteAsync($"Hello {context.Request.RouteValues["name"]}"));


            #endregion
            #region Mixed
            app.MapGet("/x{name}", async (context) =>

            await context.Response.WriteAsync($"Hello {context.Request.RouteValues["name"]}"));
            #endregion
            app.UseStaticFiles();
            #region Controller Route
               app.MapControllerRoute(name: "default", pattern: "{Controller=Movie}/{Action=Index}/{id:int?}",
               //defaults: new { Controller = "Movie", Action = "Index" },
               constraints: new { /*Id=new IntRouteConstraint()*/Id = @"\d{2}" }); 
             #endregion


            app.Run();
        }
    }
}
