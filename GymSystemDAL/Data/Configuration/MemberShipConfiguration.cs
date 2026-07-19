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
    internal class MemberShipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.CreatedAt).HasColumnName("StartDate").HasDefaultValueSql("GETDATE()");
        }
    }
}
