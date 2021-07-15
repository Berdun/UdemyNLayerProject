using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CvReferans.API.DTO;
using CvReferans.API.Filters;
using CvReferans.Core.Repositories;
using CvReferans.Core.Services;
using CvReferans.Core.UnitOfWorks;
using CvReferans.Data;
using CvReferans.Data.Repositories;
using CvReferans.Data.UnitOfWorks;
using CvReferans.Service.Services;
using CvReferans.API.Extensions;

namespace CvReferans.API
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

         ///SONRADAN EKLEMELERÝMÝZ
         services.AddDbContext<AppDbContext>(options =>
         {
            options.UseSqlServer(Configuration.GetConnectionString("SqlConStr").ToString(),
               o =>
               {
                  o.MigrationsAssembly("CvReferans.Data");
               });
         });

         //services.AddTransient<>();
         //SONRADAN EKLEMELERÝMÝZ SONU

         services.AddControllers(o =>
         {
            o.Filters.Add(new ValidationFilter());
         }
         );

         services.Configure<ApiBehaviorOptions>(options =>
            {
               options.SuppressModelStateInvalidFilter = true; //bu denetlem eyi kendim yazýcam için bunu kapattýk true diyerek
            });

         services.AddSwaggerGen(c =>
         {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "CvReferans.API", Version = "v1" });
         });
      }

      // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
      public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
      {
         if (env.IsDevelopment())
         {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CvReferans.API v1"));
         }

         app.UseCustomException();

         app.UseRouting();

         app.UseAuthorization();

         app.UseEndpoints(endpoints =>
         {
            endpoints.MapControllers();
         });
      }
   }
}
