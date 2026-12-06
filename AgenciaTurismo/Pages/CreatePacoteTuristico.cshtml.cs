using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        [BindProperty]
        public PacoteTuristico Pacote { get; set; } = new();

        public string? MensagemSucesso { get; set; }
        public List<PacoteTuristico> PacotesCadastrados => DadosEmMemoria.Pacotes;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Pacote.Id = DadosEmMemoria.Pacotes.Count + 1;
            DadosEmMemoria.Pacotes.Add(Pacote);

            MensagemSucesso = $"Pacote '{Pacote.Titulo}' cadastrado com sucesso (ID: {Pacote.Id})!";
            Pacote = new PacoteTuristico();
            return Page();
        }
    }
}
