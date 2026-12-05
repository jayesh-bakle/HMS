using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore.Domain.Entities;

/// <summary>
/// Junction entity linking roles and permissions.
/// </summary>
public class RolePermission
{
    [Key]
    [Column(Order = 0)]
    public Guid RoleId { get; set; }

    [Key]
    [Column(Order = 1)]
    public Guid PermissionId { get; set; }

    [ForeignKey("RoleId")]
    public virtual Role Role { get; set; } = null!;

    [ForeignKey("PermissionId")]
    public virtual Permission Permission { get; set; } = null!;
}
