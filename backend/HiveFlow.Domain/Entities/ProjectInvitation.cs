using HiveFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Entities
{
    public sealed class ProjectInvitation
    {
        private ProjectInvitation()
        {
            // Used by EF Core.
        }

        private ProjectInvitation(
            int projectId,
            string invitedEmail,
            int invitedByUserId,
            string tokenHash,
            DateTimeOffset expiresAt,
            DateTimeOffset createdAt)
        {
            ProjectId = projectId;
            InvitedEmail = invitedEmail;
            NormalizedEmail = invitedEmail.ToUpperInvariant();
            InvitedByUserId = invitedByUserId;
            TokenHash = tokenHash;
            ExpiresAt = expiresAt;
            CreatedAt = createdAt;
            Status = InvitationStatus.Pending;
        }

        public int Id { get; private set; }

        public int ProjectId { get; private set; }

        public string InvitedEmail { get; private set; } = string.Empty;

        public string NormalizedEmail { get; private set; } = string.Empty;

        public int InvitedByUserId { get; private set; }

        // Store the hash, never the original invitation secret.
        public string TokenHash { get; private set; } = string.Empty;

        public InvitationStatus Status { get; private set; }

        public DateTimeOffset ExpiresAt { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? AcceptedAt { get; private set; }

        public Project? Project { get; private set; }

        public User? InvitedByUser { get; private set; }

        public static ProjectInvitation Create(
            int projectId,
            string invitedEmail,
            int invitedByUserId,
            string tokenHash,
            DateTimeOffset expiresAt,
            DateTimeOffset createdAt)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException(
                    "A valid project ID is required.");
            }

            if (invitedByUserId <= 0)
            {
                throw new ArgumentException(
                    "A valid inviter ID is required.");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(invitedEmail);
            ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);

            invitedEmail = invitedEmail.Trim();

            if (invitedEmail.Length > 254)
            {
                throw new ArgumentException(
                    "Email cannot exceed 254 characters.");
            }

            if (expiresAt <= createdAt)
            {
                throw new ArgumentException(
                    "Expiration must be later than creation.");
            }

            return new ProjectInvitation(
                projectId,
                invitedEmail,
                invitedByUserId,
                tokenHash,
                expiresAt,
                createdAt);
        }

        public bool ExpireIfNecessary(DateTimeOffset now)
        {
            if (Status != InvitationStatus.Pending ||
                now < ExpiresAt)
            {
                return false;
            }

            Status = InvitationStatus.Expired;
            return true;
        }

        public void Accept(
            string authenticatedEmail,
            DateTimeOffset now)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(authenticatedEmail);

            if (Status != InvitationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending invitations can be accepted.");
            }

            if (now >= ExpiresAt)
            {
                throw new InvalidOperationException(
                    "This invitation has expired.");
            }

            var normalizedAuthenticatedEmail =
                authenticatedEmail.Trim().ToUpperInvariant();

            if (normalizedAuthenticatedEmail != NormalizedEmail)
            {
                throw new InvalidOperationException(
                    "The authenticated email does not match the invitation.");
            }

            Status = InvitationStatus.Accepted;
            AcceptedAt = now;
        }

        public void Revoke()
        {
            if (Status != InvitationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending invitations can be revoked.");
            }

            Status = InvitationStatus.Revoked;
        }
    }
}
