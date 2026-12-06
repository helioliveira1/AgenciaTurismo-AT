using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do pacote é obrigatório.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de início é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "A capacidade máxima é obrigatória.")]
        [Range(1, 500, ErrorMessage = "A capacidade deve estar entre 1 e 500 participantes.")]
        public int CapacidadeMaxima { get; set; } = 10;

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Range(0.01, 100000, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        public List<CidadeDestino> Destinos { get; set; } = new();
        public List<Reserva> Reservas { get; set; } = new();
    }
}
