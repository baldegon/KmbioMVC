namespace KmbioMVC.Models
{
    public class Auditoria
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Accion { get; set; } = null!;
        public string? TargetType { get; set; }
        public int? TargetId { get; set; }
        public string? Detalle { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string? Meta { get; set; } // JSON

        public Usuario? Usuario { get; set; }
    }
}
