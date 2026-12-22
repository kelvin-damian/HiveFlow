using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class Project
    {
        private Project()
        {
            // Used by EF Core.
        }

        private Project(
            string name,
            string? description,
            int ownerId)
        {
            Name = name;
            Description = description;
            OwnerId = ownerId;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        // Foreign key to the project owner.
        public int OwnerId { get; private set; }

        // Navigation to the owner.
        public User? Owner { get; private set; }

        // All project memberships, including the owner.
        public ICollection<ProjectMember> Members { get; private set; }
            = new List<ProjectMember>();

        public ICollection<ProjectInvitation> Invitations { get; private set; }
            = new List<ProjectInvitation>();

        public ICollection<ProjectTask> Tasks { get; private set; }
            = new List<ProjectTask>();
        public ICollection<ActivityLog> ActivityLogs { get; private set; }
        = new List<ActivityLog>();

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public DateTimeOffset? ArchivedAt { get; private set; }

        public bool IsArchived => ArchivedAt.HasValue;

        public static Project Create(
            string name,
            string? description,
            int ownerId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (ownerId <= 0)
            {
                throw new ArgumentException(
                    "A valid project owner is required.");
            }

            name = name.Trim();

            description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();

            if (name.Length > 100)
            {
                throw new ArgumentException(
                    "Project name cannot exceed 100 characters.");
            }

            if (description?.Length > 1000)
            {
                throw new ArgumentException(
                    "Project description cannot exceed 1000 characters.");
            }

            return new Project(name, description, ownerId);
        }

        public void UpdateDetails(
            string name,
            string? description)
        {
            if (IsArchived)
            {
                throw new InvalidOperationException(
                    "An archived project cannot be modified.");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            name = name.Trim();

            description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();

            if (name.Length > 100)
            {
                throw new ArgumentException(
                    "Project name cannot exceed 100 characters.");
            }

            if (description?.Length > 1000)
            {
                throw new ArgumentException(
                    "Project description cannot exceed 1000 characters.");
            }

            Name = name;
            Description = description;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Archive()
        {
            if (IsArchived)
            {
                return;
            }

            ArchivedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
