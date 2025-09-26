using TareaUnidad1.Models.Entities;

namespace TareaUnidad1.Models.ViewModels
{
    public class IndexViewModel
    {
        public List<CivilizacionModel> ListaCivilizaciones { get; set; } = new();
    

    }

    public class CivilizacionModel
    {
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }

    }
}
