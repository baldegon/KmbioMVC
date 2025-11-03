namespace KmbioMVC.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Usuario> Usuarios { get; set; } = new();
        public List<Gasto> GastosRecurrentes { get; set; } = new();
        public List<Capital> Capital{ get; set; } = new();
        public List<Recomendacion> Recomendaciones { get; set; } = new();
        public List<Auditoria> Auditorias { get; set; } = new();
    }
}
