////(local)\SQLEXPRESS
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using SSimulyasiya.DAL;
//using SSimulyasiya.Models;
//using System;

//namespace SSimulyasiya
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);
//            builder.Services.AddDbContext<AppDbContext>(ops =>
//                ops.UseSqlServer(builder.Configuration.GetConnectionString("default"))
//            );
//            builder.Services.AddControllersWithViews();

//            var app = builder.Build();


//            app.UseStaticFiles();

//            app.UseRouting();

//            app.MapControllerRoute(
//                name: "areas",
//                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
//            );

//            app.MapControllerRoute(
//                name: "default",
//                pattern: "{controller=Home}/{action=Index}/{id?}"
//            );

//            app.Run();
//        }
//    }
//}






//using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SSimulasiya.DAL;
using SSimulasiya.Models;

namespace ticket
{
    class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(
                opt =>

                    opt.UseSqlServer(builder.Configuration.GetConnectionString("default"))

                );
            builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
            {
                opt.Password.RequireUppercase = false;
                opt.Password.RequiredLength = 8;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireNonAlphanumeric = false;
            }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
            var app = builder.Build();

            app.UseAuthorization();
            app.UseAuthentication();
            app.UseRouting();
            app.UseStaticFiles();
            app.MapControllerRoute(name: "admin", pattern: "{area:exists}/{controller=home}/{action=index}/{id?}");
            app.MapControllerRoute(name: "default", pattern: "{controller=home}/{action=index}/{id?}");
            app.Run();

        }
    }
}










//using Microsoft.EntityFrameworkCore;
//using SafeCamUpdate.DAL;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<AppDbContext>(ops =>
//    ops.UseSqlServer(builder.Configuration.GetConnectionString("default"))
//);

//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//app.UseStaticFiles();

//app.UseRouting();

//app.MapControllerRoute(
//    name: "areas",
//    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
//);

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}"
//);

//app.Run();





