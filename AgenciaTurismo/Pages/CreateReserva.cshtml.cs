using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CreateReservaModel : PageModel
    {
        [BindProperty]
        public Reserva Reserva { get; set; } = new();

        public List<PacoteTuristico> PacotesDisponiveis => DadosEmMemoria.Pacotes;
        public string? MensagemSucesso { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Reserva.Id = DadosEmMemoria.Reservas.Count + 1;
            Reserva.DataReserva = DateTime.Now;
            DadosEmMemoria.Reservas.Add(Reserva);

            MensagemSucesso = $"Reserva #{Reserva.Id} cadastrada com sucesso para {Reserva.NomeResponsavel}!";
            Reserva = new Reserva();
            return Page();
        }
    }
}