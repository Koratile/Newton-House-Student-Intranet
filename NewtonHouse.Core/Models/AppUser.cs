
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AppUser
{
    public int UserID { get; set; }

    public string Username { get; set; }

    public string PasswordHash { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }

    public string UserRole { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeletedAt { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual Parent Parent { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}