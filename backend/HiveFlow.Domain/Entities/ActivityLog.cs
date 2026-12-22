using HiveFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class ActivityLog
    {
        private ActivityLog() { }

        private ActivityLog(
            int projectId,
            int actorUserId,
            ActivityAction action,
            string description,
            string? targetType,
            int? targetId,
            string? metadataJson,
            DateTimeOffset createdAt)
        {
            ProjectId = projectId;
            ActorUserId = actorUserId;
            Action = action;
            Description = description;
            TargetType = targetType;
            TargetId = targetId;
            MetadataJson = metadataJson;
            CreatedAt = createdAt;
        }

        public long Id { get; private set; }

        public int ProjectId { get; private set; }

        public int ActorUserId { get; private set; }

        public ActivityAction Action { get; private set; }

        public string Description { get; private set; } = string.Empty;

        public string? TargetType { get; private set; }

        public int? TargetId { get; private set; }

        public string? MetadataJson { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public Project? Project { get; private set; }

        public User? Actor { get; private set; }

        public static ActivityLog Create(
            int projectId,
            int actorUserId,
            ActivityAction action,
            string description,
            string? targetType,
            int? targetId,
            string? metadataJson,
            DateTimeOffset createdAt)
        {
            if (projectId <= 0)
                throw new ArgumentException("A valid project is required.");

            if (actorUserId <= 0)
                throw new ArgumentException("A valid actor is required.");

            if (!Enum.IsDefined(action))
                throw new ArgumentOutOfRangeException(nameof(action));

            ArgumentException.ThrowIfNullOrWhiteSpace(description);

            description = description.Trim();

            if (description.Length > 500)
                throw new ArgumentException(
                    "Activity description cannot exceed 500 characters.");

            if (targetType?.Length > 50)
                throw new ArgumentException(
                    "Target type cannot exceed 50 characters.");

            if (targetId is <= 0)
                throw new ArgumentException("Target ID must be positive.");

            return new ActivityLog(
                projectId,
                actorUserId,
                action,
                description,
                targetType,
                targetId,
                metadataJson,
                createdAt);
        }
    }
}
