namespace TareaUnidad1.Models.ViewModels
{
    public class CivilizacionesViewModel
    {
        public List<CivilizacionesModel> ListaCompletaCivilizaciones { get; set; } = new();
    }

    public class CivilizacionesModel
    {
        

        public string Nombre { get; set; } = null!;
        public string Periodo { get; set; } = null!;

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }
    }
}
