using HiveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Infrastructure.Persistence.Configurations
{
    public sealed class ProjectInvitationConfiguration
    : IEntityTypeConfiguration<ProjectInvitation>
    {
        public void Configure(EntityTypeBuilder<ProjectInvitation> builder)
        {
            builder.ToTable("ProjectInvitations");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id)
                .ValueGeneratedOnAdd();

            builder.Property(i => i.InvitedEmail)
                .HasMaxLength(254)
                .IsRequired();

            builder.Property(i => i.NormalizedEmail)
                .HasMaxLength(254)
                .IsRequired();

            builder.Property(i => i.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(i => i.TokenHash)
                .IsUnique();

            builder.Property(i => i.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(i => i.ExpiresAt)
                .IsRequired();

            builder.Property(i => i.CreatedAt)
                .IsRequired();

            // One pending invitation per project and normalized email.
            builder.HasIndex(i => new
            {
                i.ProjectId,
                i.NormalizedEmail
            })
            .IsUnique()
            .HasFilter("[Status] = N'Pending'");

            // Invitation -> Project
            builder.HasOne(i => i.Project)
                .WithMany(p => p.Invitations)
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            // Invitation -> Inviting User
            builder.HasOne(i => i.InvitedByUser)
                .WithMany(u => u.SentInvitations)
                .HasForeignKey(i => i.InvitedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
