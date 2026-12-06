using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class PacoteTuristicoDetailsModel : PageModel
    {
        public PacoteTuristico? Pacote { get; set; }

        public IActionResult OnGet(int id)
        {
            Pacote = DadosEmMemoria.Pacotes.FirstOrDefault(p => p.Id == id);

            if (Pacote == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
