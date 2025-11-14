using examenWeb3_2.models.Enums;

namespace examenWeb3_2.models
{
    public class Miembro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public RolMiembro Rol { get; set; }
    }
}
