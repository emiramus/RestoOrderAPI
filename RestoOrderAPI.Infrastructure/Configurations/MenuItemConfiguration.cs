using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Infrastructure.Configurations;

public class MenuItemConfiguration
    : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(
        EntityTypeBuilder<MenuItem> builder)
    {
        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);
    }
}