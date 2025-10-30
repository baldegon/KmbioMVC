namespace KmbioMVC.Models
{
    public class Capital
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal CapitalTotal { get; set; }
        public string? Currency { get; set; }
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
        public string? Note { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}
