using examenWeb3_2.models.Enums;

namespace examenWeb3_2.models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public EstadoTarea Estado { get; set; }
    }
}
