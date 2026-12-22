using HiveFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class ProjectTask
    {
        private ProjectTask() { }

        private ProjectTask(
            int projectId,
            int createdByUserId,
            string title,
            string? description,
            DateTimeOffset? dueDate,
            DateTimeOffset createdAt)
        {
            ProjectId = projectId;
            CreatedByUserId = createdByUserId;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Status = ProjectTaskStatus.ToDo;
            Priority = TaskPriority.Medium;
            CreatedAt = createdAt;
        }

        public int Id { get; private set; }

        public int ProjectId { get; private set; }

        public int CreatedByUserId { get; private set; }

        public int? AssignedToUserId { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public ProjectTaskStatus Status { get; private set; }

        public TaskPriority Priority { get; private set; }

        public DateTimeOffset? DueDate { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public bool IsDeleted { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        public int? DeletedByUserId { get; private set; }

        // Navigation properties
        public Project? Project { get; private set; }

        public User? AssignedToUser { get; private set; }

        public User? CreatedByUser { get; private set; }

        public User? DeletedByUser { get; private set; }
        public ICollection<Comment> Comments { get; private set; }
            = new List<Comment>();

        public static ProjectTask Create(
            int projectId,
            int createdByUserId,
            string title,
            string? description,
            DateTimeOffset? dueDate,
            DateTimeOffset createdAt)
        {
            if (projectId <= 0)
                throw new ArgumentException("A valid project is required.");

            if (createdByUserId <= 0)
                throw new ArgumentException("A valid creator is required.");

            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            title = title.Trim();

            if (title.Length > 150)
                throw new ArgumentException(
                    "Task title cannot exceed 150 characters.");

            description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();

            if (description?.Length > 2000)
                throw new ArgumentException(
                    "Task description cannot exceed 2000 characters.");

            return new ProjectTask(
                projectId,
                createdByUserId,
                title,
                description,
                dueDate,
                createdAt);
        }

        public void UpdateDetails(
            string title,
            string? description,
            DateTimeOffset? dueDate,
            DateTimeOffset now)
        {
            EnsureNotDeleted();

            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            title = title.Trim();

            if (title.Length > 150)
                throw new ArgumentException(
                    "Task title cannot exceed 150 characters.");

            description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();

            if (description?.Length > 2000)
                throw new ArgumentException(
                    "Task description cannot exceed 2000 characters.");

            Title = title;
            Description = description;
            DueDate = dueDate;
            UpdatedAt = now;
        }

        public void AssignTo(int userId, DateTimeOffset now)
        {
            EnsureNotDeleted();

            if (userId <= 0)
                throw new ArgumentException("A valid user is required.");

            AssignedToUserId = userId;
            UpdatedAt = now;
        }

        public void Unassign(DateTimeOffset now)
        {
            EnsureNotDeleted();

            AssignedToUserId = null;
            UpdatedAt = now;
        }

        public void ChangeStatus(ProjectTaskStatus status, DateTimeOffset now)
        {
            EnsureNotDeleted();

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status));

            Status = status;
            CompletedAt = status == ProjectTaskStatus.Done ? now : null;
            UpdatedAt = now;
        }

        public void ChangePriority(
            TaskPriority priority,
            DateTimeOffset now)
        {
            EnsureNotDeleted();

            if (!Enum.IsDefined(priority))
                throw new ArgumentOutOfRangeException(nameof(priority));

            Priority = priority;
            UpdatedAt = now;
        }

        public void SoftDelete(int deletedByUserId, DateTimeOffset now)
        {
            EnsureNotDeleted();

            if (deletedByUserId <= 0)
                throw new ArgumentException("A valid user is required.");

            IsDeleted = true;
            DeletedAt = now;
            DeletedByUserId = deletedByUserId;
            UpdatedAt = now;
        }

        private void EnsureNotDeleted()
        {
            if (IsDeleted)
                throw new InvalidOperationException(
                    "A deleted task cannot be modified.");
        }
    }
}
