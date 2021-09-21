using CvReferans.API.Filters;
using CvReferans.Core.Repositories;
using CvReferans.Core.Services;
using CvReferans.Core.UnitOfWorks;
using CvReferans.Data;
using CvReferans.Data.Repositories;
using CvReferans.Data.UnitOfWorks;
using CvReferans.Service.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CvReferans.WebWithoutAPI
{
   public class Startup
   {
      public Startup(IConfiguration configuration)
      {
         Configuration = configuration;
      }

      public IConfiguration Configuration { get; }

      // This method gets called by the runtime. Use this method to add services to the container.
      public void ConfigureServices(IServiceCollection services)
      {
         services.AddAutoMapper(typeof(Startup));
         services.AddScoped<NotFoundFilter>();
         services.AddScoped(typeof(IRepository<>), typeof(Repository<>)); /* Eðersen IRepository<> interface ile ile karþýlaþýrsan bunu git Repository<> Sýnýfýndan al nesne örneði oluþtur ve IRepository e ata demiþ oluyoruyz*/
         services.AddScoped(typeof(IService<>), typeof(Service.Services.Service<>));
         services.AddScoped<ICategoryService, CategoryService>();
         services.AddScoped<IProductService, ProductService>();
         services.AddScoped<IUnitOfWork, UnitOfWork>();
         services.AddControllersWithViews().AddRazorRuntimeCompilation();
         services.AddRazorPages();
         ///SONRADAN EKLEMELERÝMÝZ
         services.AddDbContext<AppDbContext>(options =>
         {
            options.UseSqlServer(Configuration.GetConnectionString("SqlConStr").ToString(),
               o =>
               {
                  o.MigrationsAssembly("CvReferans.Data");
               });
         });
      }

      // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
      public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
      {
         if (env.IsDevelopment())
         {
            app.UseDeveloperExceptionPage();
         }
         else
         {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
         }
         app.UseHttpsRedirection();
         app.UseStaticFiles();

         app.UseRouting();

         app.UseAuthorization();

         app.UseEndpoints(endpoints =>
         {
            endpoints.MapControllerRoute(
                   name: "default",
                   pattern: "{area=Admin}/{controller=Category}/{action=Index}/{id?}");
         });
      }
   }
}
