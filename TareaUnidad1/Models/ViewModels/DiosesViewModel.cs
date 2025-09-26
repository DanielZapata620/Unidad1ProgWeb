namespace TareaUnidad1.Models.ViewModels
{
    public class DiosesViewModel
    {
        public string CivilizacionSeleccionada { get; set; } = null!;
        public List<string> NombreCivilizaciones { get; set; } = new();

        public List<DiosesModel> ListaDioses { get; set; } = new();
    }

    public class DiosesModel
    {
        public int Id { get; set; }

        public string Civilizacion { get; set; } = null!;

        public string NombreGeneral { get; set; } = null!;

        public string NombreLocal { get; set; } = null!;

        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }
    }
}
