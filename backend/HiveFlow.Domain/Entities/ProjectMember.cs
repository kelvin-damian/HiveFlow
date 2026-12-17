using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class ProjectMember
    {
        private ProjectMember()
        {
            // Used by EF Core.
        }

        private ProjectMember(int projectId, int userId)
        {
            ProjectId = projectId;
            UserId = userId;
            JoinedAt = DateTimeOffset.UtcNow;
        }

        public int ProjectId { get; private set; }

        public int UserId { get; private set; }

        public DateTimeOffset JoinedAt { get; private set; }

        // Navigation to the associated project.
        public Project? Project { get; private set; }

        // Navigation to the associated user.
        public User? User { get; private set; }

        public static ProjectMember Create(
            int projectId,
            int userId)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException(
                    "A valid project ID is required.");
            }

            if (userId <= 0)
            {
                throw new ArgumentException(
                    "A valid user ID is required.");
            }

            return new ProjectMember(projectId, userId);
        }
    }
}
