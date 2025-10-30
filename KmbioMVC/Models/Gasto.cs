namespace KmbioMVC.Models
{
    public class Gasto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MetodoPagoId { get; set; }
        public decimal Monto { get; set; }
        public string Currency { get; set; } = "ARS";
        public string? Descripcion { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int? CategoriaId { get; set; }
        public string Status { get; set; } = "posted";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
        public MetodoDePago MetodoDePago { get; set; } = null!;
        public Categoria? Categoria { get; set; }
    }
}
