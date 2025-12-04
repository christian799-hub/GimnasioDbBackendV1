using System;
using System.Collections.Generic;
using Gimnasio.Core.Entities;
using Gimnasio.Core.Enum;

namespace Gimnasio.Infrastructure.Data;

public partial class Security : BaseEntity
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public RoleType Role { get; set; }

    public int UsuarioId { get; set; }
}
