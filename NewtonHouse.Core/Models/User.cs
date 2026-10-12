
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class User
{
    public int UserID { get; set; }

    public string Username { get; set; }

    public string PasswordHash { get; set; }

    public string Firstname { get; set; }

    public string Lastname { get; set; }

    public string Email { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public UserRoles UserRole { get; set; }

    public virtual Parent Parent { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}