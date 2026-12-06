using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }
        public DateTime DataReserva { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "O nome do responsável pela reserva é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
        public string NomeResponsavel { get; set; } = string.Empty;

        public static event Action<string>? CapacityReached;

        public static bool RegistrarReserva(PacoteTuristico pacote, Reserva novaReserva)
        {
            if (pacote.Reservas.Count >= pacote.CapacidadeMaxima)
            {
                CapacityReached?.Invoke(
                    $"[ALERTA] Capacidade máxima ({pacote.CapacidadeMaxima}) atingida/ultrapassada para o pacote '{pacote.Titulo}'!");
                return false;
            }

            pacote.Reservas.Add(novaReserva);
            return true;
        }
    }
}
