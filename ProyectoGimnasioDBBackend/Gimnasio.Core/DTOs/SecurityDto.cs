using Gimnasio.Core.Enum;

namespace Gimnasio.Core.DTOs
{
    public class SecurityDto
    {
        public string Login { get; set; }
        public string Password { get; set; }

        public string Name { get; set; }

        public RoleType? Role { get; set; }
        public int UsuarioId { get; set; }
        public UsuarioDto? Usuario { get; set; }
    }
}