using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UFP.Modules.Identity.Domain.Entities
{
    public sealed class AuthenticationAudit
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public bool Success { get; set; }

        public string? FailureReason { get; set; }

        public string? IpAddress { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }
            = DateTimeOffset.UtcNow;

    }
}