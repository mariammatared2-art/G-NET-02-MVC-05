using GymManagementSystem.DAL.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.services.Classes;
using AutoMapper;
using GymManagementSystem.BLL.Helpers;
using GymManagementSystem.DAL.Data.DataSeed;
using System.Threading.Tasks;
using GymManagementSystem.PL;

namespace GymManagementSystem.DAL.Repositories.Classes
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region Project
            var builder = WebApplication.CreateBuilder(args);

            //Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddAutoMapper(M=>M.AddProfile(new MappingProfile()));
            builder.Services.AddDbContext<GymDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });



            var app = builder.Build();
             app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
            #endregion
        }
    }
}
