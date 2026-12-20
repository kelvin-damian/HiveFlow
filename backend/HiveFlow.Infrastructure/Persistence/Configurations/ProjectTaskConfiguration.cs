using HiveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Infrastructure.Persistence.Configurations
{
    public sealed class ProjectTaskConfiguration
    : IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder.ToTable("Tasks");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Title)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(t => t.Description)
                .HasMaxLength(2000);

            builder.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.Priority)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.IsDeleted)
                .IsRequired();

            // A task belongs to one project.
            builder.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            // The assigned user must exist.
            builder.HasOne(t => t.AssignedToUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedToUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // The creator must exist.
            builder.HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // The deleting user must exist, when specified.
            builder.HasOne(t => t.DeletedByUser)
                .WithMany()
                .HasForeignKey(t => t.DeletedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Critical: the assigned user must belong to this project.
            builder.HasOne<ProjectMember>()
                .WithMany()
                .HasForeignKey(t => new
                {
                    t.ProjectId,
                    t.AssignedToUserId
                })
                .HasPrincipalKey(m => new
                {
                    m.ProjectId,
                    m.UserId
                })
                .OnDelete(DeleteBehavior.NoAction);

            // Query performance indexes.
            builder.HasIndex(t => new
            {
                t.ProjectId,
                t.IsDeleted,
                t.Status
            });

            builder.HasIndex(t => t.AssignedToUserId);
        }
    }
}
