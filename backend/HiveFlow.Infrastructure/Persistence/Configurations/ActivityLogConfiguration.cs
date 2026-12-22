using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class ActivityLogConfiguration
    : IEntityTypeConfiguration<ActivityLog>
    {
        public void Configure(EntityTypeBuilder<ActivityLog> builder)
        {
            builder.ToTable("ActivityLogs");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.Action)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(a => a.TargetType)
                .HasMaxLength(50);

            builder.Property(a => a.MetadataJson)
                .HasColumnType("nvarchar(max)");

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            builder.HasOne(a => a.Project)
                .WithMany(p => p.ActivityLogs)
                .HasForeignKey(a => a.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.Actor)
                .WithMany(u => u.PerformedActivities)
                .HasForeignKey(a => a.ActorUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(a => new
            {
                a.ProjectId,
                a.CreatedAt
            });

            builder.HasIndex(a => new
            {
                a.ActorUserId,
                a.CreatedAt
            });
        }
    }
}

