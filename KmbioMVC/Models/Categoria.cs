namespace KmbioMVC.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int? UserId { get; set; }

        public Usuario? Usuario { get; set; }
        public ICollection<Gasto>? Gastos { get; set; }
    }
}
