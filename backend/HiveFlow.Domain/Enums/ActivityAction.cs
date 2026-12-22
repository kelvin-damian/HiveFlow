using System;
using System.Collections.Generic;
using System.Text;

namespace HiveFlow.Domain.Enums
{
    public enum ActivityAction
    {
        ProjectCreated = 1,
        ProjectUpdated = 2,
        ProjectArchived = 3,

        MemberAdded = 10,
        MemberRemoved = 11,

        InvitationSent = 20,
        InvitationAccepted = 21,
        InvitationRevoked = 22,
        InvitationExpired = 23,

        TaskCreated = 30,
        TaskUpdated = 31,
        TaskAssigned = 32,
        TaskUnassigned = 33,
        TaskStatusChanged = 34,
        TaskPriorityChanged = 35,
        TaskDeleted = 36,

        CommentCreated = 40,
        CommentEdited = 41,
        CommentDeleted = 42
    }
}
