using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly string _pastaArquivos;

        [BindProperty]
        public string TituloNota { get; set; } = string.Empty;

        [BindProperty]
        public string ConteudoNota { get; set; } = string.Empty;

        public List<string> ArquivosDisponiveis { get; set; } = new();
        public string? ArquivoSelecionado { get; set; }
        public string? ConteudoSelecionado { get; set; }
        public string? Mensagem { get; set; }

        public ViewNotesModel(IWebHostEnvironment env)
        {
            _pastaArquivos = Path.Combine(env.WebRootPath, "files");
            if (!Directory.Exists(_pastaArquivos))
            {
                Directory.CreateDirectory(_pastaArquivos);
            }
        }

        public void OnGet(string? file)
        {
            CarregarListaArquivos();

            if (!string.IsNullOrWhiteSpace(file))
            {
                // Path.GetFileName evita ataques de Path Traversal (ex: ../)
                var nomeSeguro = Path.GetFileName(file);
                var caminhoCompleto = Path.Combine(_pastaArquivos, nomeSeguro);

                if (System.IO.File.Exists(caminhoCompleto))
                {
                    ArquivoSelecionado = nomeSeguro;
                    ConteudoSelecionado = System.IO.File.ReadAllText(caminhoCompleto);
                }
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(TituloNota) || string.IsNullOrWhiteSpace(ConteudoNota))
            {
                Mensagem = "Preencha o título e o conteúdo da anotação.";
                CarregarListaArquivos();
                return Page();
            }

            var nomeLimpo = string.Concat(TituloNota.Split(Path.GetInvalidFileNameChars())).Trim();
            if (!nomeLimpo.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                nomeLimpo += ".txt";
            }

            var caminhoCompleto = Path.Combine(_pastaArquivos, nomeLimpo);
            System.IO.File.WriteAllText(caminhoCompleto, ConteudoNota);

            return RedirectToPage(new { file = nomeLimpo });
        }

        private void CarregarListaArquivos()
        {
            ArquivosDisponiveis = Directory.GetFiles(_pastaArquivos, "*.txt")
                .Select(Path.GetFileName)
                .Where(n => n != null)
                .Cast<string>()
                .OrderBy(n => n)
                .ToList();
        }
    }
}