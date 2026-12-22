using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class User
    {
        private User()
        {
            // Used by Entity Framework Core when materializing an entity.
        }

        private User(
            string fullName,
            string email,
            string passwordHash)
        {
            FullName = fullName;
            Email = email;
            NormalizedEmail = email.ToUpperInvariant();
            PasswordHash = passwordHash;
            CreatedAt = DateTimeOffset.UtcNow;
            IsActive = true;
        }

        public int Id { get; private set; }

        public string FullName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string NormalizedEmail { get; private set; } = string.Empty;

        public string PasswordHash { get; private set; } = string.Empty;

        public ICollection<ProjectMember> ProjectMemberships { get; private set; }
            = new List<ProjectMember>();

        public ICollection<Project> OwnedProjects { get; private set; }
            = new List<Project>();

        public ICollection<ProjectInvitation> SentInvitations { get; private set; }
            = new List<ProjectInvitation>();

        public ICollection<Comment> AuthoredComments { get; private set; }
            = new List<Comment>();

        public ICollection<Comment> DeletedComments { get; private set; }
            = new List<Comment>();
        public ICollection<ActivityLog> PerformedActivities { get; private set; }
            = new List<ActivityLog>();

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        public bool IsActive { get; private set; }

        public static User Create(
            string fullName,
            string email,
            string passwordHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            fullName = fullName.Trim();
            email = email.Trim();

            if (fullName.Length > 100)
            {
                throw new ArgumentException(
                    "Full name cannot exceed 100 characters.");
            }

            if (email.Length > 254)
            {
                throw new ArgumentException(
                    "Email cannot exceed 254 characters.");
            }

            return new User(fullName, email, passwordHash);
        }

        public void UpdateProfile(string fullName, string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);

            fullName = fullName.Trim();
            email = email.Trim();

            if (fullName.Length > 100)
            {
                throw new ArgumentException(
                    "Full name cannot exceed 100 characters.");
            }

            if (email.Length > 254)
            {
                throw new ArgumentException(
                    "Email cannot exceed 254 characters.");
            }

            FullName = fullName;
            Email = email;
            NormalizedEmail = email.ToUpperInvariant();
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void UpdatePasswordHash(string passwordHash)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

            PasswordHash = passwordHash;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Deactivate()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Reactivate()
        {
            if (IsActive)
            {
                return;
            }

            IsActive = true;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
