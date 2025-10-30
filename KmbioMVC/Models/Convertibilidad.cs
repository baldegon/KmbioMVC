namespace KmbioMVC.Models
{
    public class Convertibilidad
    {
        public int Id { get; set; }
        public string MonedaOrigen { get; set; } = null!;
        public string MonedaDestino { get; set; } = null!;
        public decimal Tasa { get; set; }
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    }
}
