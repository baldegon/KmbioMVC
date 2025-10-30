namespace KmbioMVC.Models
{
    public class GastoRecurrente
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Monto { get; set; }
        public string Currency { get; set; } = "ARS";
        public string? Descripcion { get; set; }
        public string FrecuenciaKind { get; set; } = null!; // daily, monthly, custom
        public string? Schedule { get; set; } // rrule o cron
        public DateTime? NextRun { get; set; }
        public bool Active { get; set; } = true;
        public int? CategoriaId { get; set; }
        public int? MetodoPagoId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
        public Categoria? Categoria { get; set; }
        public MetodoDePago? MetodoDePago { get; set; }
    }
}
