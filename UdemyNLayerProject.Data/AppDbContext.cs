using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyNLayerProject.Core.Models;
using UdemyNLayerProject.Data.Configurations;
using UdemyNLayerProject.Data.Seeds;

namespace UdemyNLayerProject.Data
{
   public class AppDbContext : DbContext
   {
      public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) //bu options u biz startapp cs de API de tanımlayacagız
      {
      }

      public DbSet<Category> Categories { get; set; }
      public DbSet<Product> Products { get; set; }
      public DbSet<Person> Persons { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
         base.OnModelCreating(modelBuilder);
         //modelBuilder.ApplyConfiguration(new ProductConfiguration());
         //modelBuilder.ApplyConfiguration(new CategoryConfiguration());

         //modelBuilder.ApplyConfiguration(new ProductSeed(new int[] { 1, 2 }));
         //modelBuilder.ApplyConfiguration(new CategorySeed(new int[] { 1, 2 }));



      }
   }
}
