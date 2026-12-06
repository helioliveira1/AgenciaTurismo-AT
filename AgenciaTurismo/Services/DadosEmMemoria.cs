using AgenciaTurismo.Models;

namespace AgenciaTurismo.Services
{
    public static class DadosEmMemoria
    {
        public static List<PacoteTuristico> Pacotes { get; } = new()
        {
            new PacoteTuristico
            {
                Id = 1,
                Titulo = "Pacote Europa Clássica",
                DataInicio = DateTime.Today.AddDays(30),
                CapacidadeMaxima = 20,
                Preco = 500.00m
            },
            new PacoteTuristico
            {
                Id = 2,
                Titulo = "Praias do Nordeste",
                DataInicio = DateTime.Today.AddDays(15),
                CapacidadeMaxima = 15,
                Preco = 350.00m
            }
        };

        public static List<Reserva> Reservas { get; } = new();
    }
}
