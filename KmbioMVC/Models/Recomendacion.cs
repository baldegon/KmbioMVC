namespace KmbioMVC.Models
{
    public class Recomendacion
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? PresupuestoId { get; set; }
        public decimal Balance { get; set; }
        public string? TipoDeInversion { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
        public Capital? Presupuesto { get; set; }
    }
}
