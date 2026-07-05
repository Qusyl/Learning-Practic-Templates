using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistance.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name).HasMaxLength(100).IsRequired();

            builder.Property(u => u.Email).HasMaxLength(100).IsRequired();

            builder.HasMany(u => u.Rooms).WithMany(r => r.Users).UsingEntity(j => j.ToTable("RoomUsers"));
        }
    }
}
