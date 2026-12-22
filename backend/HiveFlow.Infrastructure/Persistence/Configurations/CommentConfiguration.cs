using HiveFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Infrastructure.Persistence.Configurations
{
    public sealed class CommentConfiguration
    : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Content)
                .HasMaxLength(2000)
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.IsDeleted)
                .IsRequired();

            builder.HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Author)
                .WithMany(u => u.AuthoredComments)
                .HasForeignKey(c => c.AuthorUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.DeletedByUser)
                .WithMany(u => u.DeletedComments)
                .HasForeignKey(c => c.DeletedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(c => new
            {
                c.TaskId,
                c.CreatedAt
            });
        }
    }
}
