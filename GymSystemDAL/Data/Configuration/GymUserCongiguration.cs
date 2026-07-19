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
    public class GymUserCongiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.HasIndex(p => p.Email).IsUnique();
            builder.HasIndex(p => p.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("EmailCheck", "Email like'_%@_%._%'");
                tb.HasCheckConstraint("PhoneCheck", "Phone like'010%' or Phone like'011%' or Phone like'015%'");
            });

            builder.OwnsOne(x => x.Address, address =>
            {
                address.Property(p => p.Street).HasColumnType("varchar").HasMaxLength(50);
                address.Property(p => p.City).HasColumnType("varchar").HasMaxLength(50);
            });
        }
    }
}
