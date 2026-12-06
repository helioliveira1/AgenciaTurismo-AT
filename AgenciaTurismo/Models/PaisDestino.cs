using AgenciaTurismo.Models;

namespace AgenciaTurismo.Models
{
    public class PaisDestino
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public List<CidadeDestino> Cidades { get; set; } = new();
    }
}
