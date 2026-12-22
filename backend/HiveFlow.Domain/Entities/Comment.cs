using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class Comment
    {
        private Comment() { }

        private Comment(
            int taskId,
            int authorUserId,
            string content,
            DateTimeOffset createdAt)
        {
            TaskId = taskId;
            AuthorUserId = authorUserId;
            Content = content;
            CreatedAt = createdAt;
        }

        public int Id { get; private set; }

        public int TaskId { get; private set; }

        public int AuthorUserId { get; private set; }

        public string Content { get; private set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public bool IsDeleted { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        public int? DeletedByUserId { get; private set; }

        // Navigation properties
        public ProjectTask? Task { get; private set; }

        public User? Author { get; private set; }

        public User? DeletedByUser { get; private set; }

        public static Comment Create(
            int taskId,
            int authorUserId,
            string content,
            DateTimeOffset createdAt)
        {
            if (taskId <= 0)
                throw new ArgumentException("A valid task is required.");

            if (authorUserId <= 0)
                throw new ArgumentException("A valid author is required.");

            ArgumentException.ThrowIfNullOrWhiteSpace(content);

            content = content.Trim();

            if (content.Length > 2000)
                throw new ArgumentException(
                    "Comment cannot exceed 2000 characters.");

            return new Comment(
                taskId,
                authorUserId,
                content,
                createdAt);
        }

        public void Edit(string content, DateTimeOffset now)
        {
            EnsureNotDeleted();

            ArgumentException.ThrowIfNullOrWhiteSpace(content);

            content = content.Trim();

            if (content.Length > 2000)
                throw new ArgumentException(
                    "Comment cannot exceed 2000 characters.");

            Content = content;
            UpdatedAt = now;
        }

        public void SoftDelete(
            int deletedByUserId,
            DateTimeOffset now)
        {
            EnsureNotDeleted();

            if (deletedByUserId <= 0)
                throw new ArgumentException(
                    "A valid deleting user is required.");

            IsDeleted = true;
            DeletedAt = now;
            DeletedByUserId = deletedByUserId;
        }

        private void EnsureNotDeleted()
        {
            if (IsDeleted)
                throw new InvalidOperationException(
                    "A deleted comment cannot be modified.");
        }
    }
}
