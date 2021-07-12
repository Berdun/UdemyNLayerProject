using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyNLayerProject.Core.Models;

namespace UdemyNLayerProject.Data.Configurations
{
   public class PersonConfiguration:IEntityTypeConfiguration<Person>
   {
      public void Configure(EntityTypeBuilder<Person> builder)
      {

         builder.HasKey(x=>x.Id);
         builder.Property(x => x.Id).UseIdentityColumn();
         builder.Property(x=>x.Name).HasMaxLength(100);
         builder.Property(x => x.SureName).HasMaxLength(100);

         builder.ToTable("Persons");

      }

   }
}
