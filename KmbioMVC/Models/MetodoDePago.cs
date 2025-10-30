namespace KmbioMVC.Models
{
    public class MetodoDePago
    {
        public int Id { get; set; }
        public string NombreMetodo { get; set; } = null!;
        public int? UserId { get; set; }
        public string? Details { get; set; }  // JSON
        public bool Active { get; set; } = true;

        public Usuario? Usuario { get; set; }
    }
}
