using GymSystemBLL.Services.Member.Interface;
using GymSystemBLL.Services.plan;
using GymSystemBLL.Services.plan.intefaces;
using GymSystemBLL.Services.Session.Interfacess;
using GymSystemDAL.Context;
using GymSystemDAL.Models.Entites;
using GymSystemDAL.Repository.classes;
using GymSystemDAL.Repository.Interfacess;
using GymSystemPL.ProgranExtention;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace GymSystemBLL.Utilites;



    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymdbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            //builder.Services.AddScoped(typeof(IGenericReposetery<>),typeof(GenericReposetery<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IMemberServices,MemberServices>();
            //builder.Services.AddScoped<IplanServices, PlanService>();
            builder.Services.AddScoped<ISessionService, SessionServices>();
            builder.Services.AddAutoMapper(m=>m.AddProfile(new MappingProfile()));

            var app = builder.Build();
            await app.MigrationAndSeedAsync();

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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

