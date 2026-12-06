using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class DelegatesDemoModel : PageModel
    {
        private readonly DescontoService _descontoService = new();
        private readonly LogService _logService = new();

        // Pacote em memória para simular o limite de capacidade (Item 4)
        private static readonly PacoteTuristico _pacoteTeste = new()
        {
            Id = 1,
            Titulo = "Pacote Europa Clássica",
            DataInicio = DateTime.Now.AddDays(30),
            CapacidadeMaxima = 2,
            Preco = 500.00m
        };

        // Item 1: CalculateDelegate
        [BindProperty]
        public decimal PrecoDiaria { get; set; }
        public decimal? PrecoComDesconto { get; set; }

        // Item 3: Func<int, int, decimal>
        [BindProperty]
        public int QuantidadeDiarias { get; set; }
        [BindProperty]
        public int ValorDiariaInteiro { get; set; }
        public decimal? ValorTotalReserva { get; set; }

        // Itens 2 e 4: Logs e Evento
        public string? MensagemEvento { get; set; }
        public int TotalReservasAtuais => _pacoteTeste.Reservas.Count;
        public int CapacidadeMaxima => _pacoteTeste.CapacidadeMaxima;
        public List<string> LogsMemoria => LogService.LogsEmMemoria;

        public void OnGet()
        {
        }

        // Item 1: Aplicar 10% de desconto usando CalculateDelegate
        public void OnPostCalcularDesconto()
        {
            CalculateDelegate calcularDesconto = _descontoService.AplicarDesconto10Porcento;
            PrecoComDesconto = calcularDesconto(PrecoDiaria);

            _logService.RegistrarLog($"Desconto de 10% calculado: {PrecoDiaria:C} -> {PrecoComDesconto:C}");
        }

        // Item 3: Calcular total da reserva usando Func<int, int, decimal> com Lambda
        public void OnPostCalcularTotal()
        {
            Func<int, int, decimal> calcularTotalReserva = (tamanhoPacote, valorDiaria) =>
                (decimal)tamanhoPacote * valorDiaria;

            ValorTotalReserva = calcularTotalReserva(QuantidadeDiarias, ValorDiariaInteiro);

            _logService.RegistrarLog($"Total da reserva calculado (Func): {QuantidadeDiarias} x R$ {ValorDiariaInteiro} = {ValorTotalReserva:C}");
        }

        // Itens 2 e 4: Criar reserva, registrar no Multicast Delegate e disparar CapacityReached
        public void OnPostSimularReserva()
        {
            Action<string> manipuladorAlerta = msg =>
            {
                Console.WriteLine(msg);
                MensagemEvento = msg;
                _logService.RegistrarLog(msg);
            };

            Reserva.CapacityReached += manipuladorAlerta;

            var novaReserva = new Reserva
            {
                Id = _pacoteTeste.Reservas.Count + 1,
                ClienteId = 1,
                PacoteTuristicoId = _pacoteTeste.Id,
                DataReserva = DateTime.Now
            };

            bool sucesso = Reserva.RegistrarReserva(_pacoteTeste, novaReserva);

            if (sucesso)
            {
                MensagemEvento = $"Reserva #{novaReserva.Id} confirmada com sucesso!";
                _logService.RegistrarLog($"Nova reserva #{novaReserva.Id} criada para '{_pacoteTeste.Titulo}'.");
            }

            Reserva.CapacityReached -= manipuladorAlerta;
        }
    }
}