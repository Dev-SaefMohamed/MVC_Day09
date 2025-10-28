using Microsoft.EntityFrameworkCore;
using MVC_G01.Data.DbContexts;
using MVC_G01.Repositories;

namespace MVC_G01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services Container/Provider
            // service container
            // services :
            // 1- Fw services      : already declared , already registered > Iconfiguration
            // 2- Built_in services: already decalred , need to be registered > AddControllersWithViews
            // 3- custom services  : need to declred and registered
            //                      AddScoped<IDepartmentRepository,DepartmentRepository>()

            // Service collection, Service Descriptor , Service Provider

            // Add(Register) - Use - end

            // Services lifetime // REgiter services

            // Add services to the container.
            // Builder Design pattern >> self
            builder.Services.AddControllersWithViews();
            // Configure dependency creation 
            builder.Services.AddScoped<IDepartmentRepository,DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository,EmployeeRepository>();
            //builder.Services.AddSingleton<IEmployeeRepository,EmployeeRepository>();
            //builder.Services.AddTransient<IEmployeeRepository,EmployeeRepository>();
            
            //builder.Services.AddDbContext<CorporateDbContext>();
            //builder.Services.AddDbContext<CorporateDbContext>(options =>
            //{
            //    options.UseSqlServer("Data Source=.;Initial Catalog=Corporate02;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            //});
            builder.Services.AddDbContext<CorporateDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60);
            });
            #endregion

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            #region Http Req middlewares
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseSession();

            app.UseRouting();

            //app.UseAuthorization();

            // http requests : handle
            // /Employee/Add
            // /Employee/Index 
            
            // Default >> navigate to which in case nothing written
            // /Employee

            // /Employee/Details?id=5
            // /Employee/Details/5
            // /Employee/Details/ali
            // Contraints 
            // nullable : ?
            // int
            // renge
            // get item specific >> select : where  :  by id 

            // more than Route // ordering // static segment
            // Constraint >> alpha >> self

            // Convention_based Routing 

            // Route_based Routing >> api

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id:int?}");
            #endregion

            app.Run();
        }
    }
}
