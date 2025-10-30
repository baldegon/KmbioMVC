namespace KmbioMVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? CurrencyDefault { get; set; }

        // Relaciones
        public ICollection<MetodoDePago>? MetodosDePago { get; set; }
        public ICollection<Gasto>? Gastos { get; set; }
        public ICollection<GastoRecurrente>? GastosRecurrentes { get; set; }
        public ICollection<Capital>? Capitales { get; set; }
        public ICollection<Recomendacion>? Recomendaciones { get; set; }
        public ICollection<Auditoria>? Auditorias { get; set; }
    }
}
