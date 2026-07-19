using GymSystemDAL.Models.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemDAL.Configuration
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(20);
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasData(new Category { Id = 1, Name = "Cardio" },
             
                new Category { Id = 3, Name = "Yoga" },
             
                new Category { Id = 4, Name = "Boxing" },
             
                new Category { Id = 2, Name = "Strength" },
             
                new Category { Id = 5, Name = "CrossFit" });

        }
    }
}
