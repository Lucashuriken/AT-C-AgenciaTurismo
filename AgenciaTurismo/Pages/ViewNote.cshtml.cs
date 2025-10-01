// Pages/ViewNotes.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    // PARTE 2.8 - Sistema de Notas com I/O de Arquivos
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string _notesPath;

        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
            _notesPath = Path.Combine(_environment.WebRootPath, "files");
        }

        [BindProperty]
        public string NomeArquivo { get; set; }

        [BindProperty]
        public string ConteudoNota { get; set; }

        public List<string> Arquivos { get; set; } = new List<string>();
        public string? ConteudoSelecionado { get; set; }
        public string? ArquivoSelecionado { get; set; }

        public void OnGet(string? arquivo)
        {
            // Criar diretório se não existir
            Directory.CreateDirectory(_notesPath);

            // Listar arquivos .txt
            CarregarListaArquivos();

            // Se um arquivo foi selecionado, carregar seu conteúdo
            if (!string.IsNullOrEmpty(arquivo))
            {
                LerArquivo(arquivo);
            }
        }

        // SALVAR NOTA
        public IActionResult OnPostSalvar()
        {
            if (string.IsNullOrWhiteSpace(NomeArquivo) || string.IsNullOrWhiteSpace(ConteudoNota))
            {
                ModelState.AddModelError("", "Nome e conteúdo são obrigatórios");
                CarregarListaArquivos();
                return Page();
            }

            try
            {
                // Garantir que o diretório existe
                Directory.CreateDirectory(_notesPath);

                // Sanitizar nome do arquivo (remover caracteres perigosos)
                string nomeSeguro = SanitizarNomeArquivo(NomeArquivo);

                // Adicionar .txt se não tiver
                if (!nomeSeguro.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    nomeSeguro += ".txt";
                }

                string caminhoCompleto = Path.Combine(_notesPath, nomeSeguro);

                // ESCREVER ARQUIVO
                System.IO.File.WriteAllText(caminhoCompleto, ConteudoNota);

                TempData["SuccessMessage"] = $"Nota '{nomeSeguro}' salva com sucesso!";
                return RedirectToPage(new { arquivo = nomeSeguro });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erro ao salvar: {ex.Message}");
                CarregarListaArquivos();
                return Page();
            }
        }

        // EXCLUIR NOTA
        public IActionResult OnPostExcluir(string arquivo)
        {
            if (string.IsNullOrWhiteSpace(arquivo))
            {
                TempData["ErrorMessage"] = "Arquivo não especificado";
                return RedirectToPage();
            }

            try
            {
                string caminhoCompleto = Path.Combine(_notesPath, arquivo);

                if (System.IO.File.Exists(caminhoCompleto))
                {
                    System.IO.File.Delete(caminhoCompleto);
                    TempData["SuccessMessage"] = $"Nota '{arquivo}' excluída!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erro ao excluir: {ex.Message}";
            }

            return RedirectToPage();
        }

        private void CarregarListaArquivos()
        {
            if (Directory.Exists(_notesPath))
            {
                var arquivos = Directory.GetFiles(_notesPath, "*.txt");
                Arquivos = arquivos
                    .Select(Path.GetFileName)
                    .OrderByDescending(f => f)
                    .ToList();
            }
        }

        private void LerArquivo(string nomeArquivo)
        {
            try
            {
                // Sanitizar para prevenir path traversal
                string nomeSeguro = Path.GetFileName(nomeArquivo);
                string caminhoCompleto = Path.Combine(_notesPath, nomeSeguro);

                if (System.IO.File.Exists(caminhoCompleto))
                {
                    // LER ARQUIVO
                    ConteudoSelecionado = System.IO.File.ReadAllText(caminhoCompleto);
                    ArquivoSelecionado = nomeSeguro;
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erro ao ler: {ex.Message}");
            }
        }

        private string SanitizarNomeArquivo(string nome)
        {
            // Remover caracteres inválidos
            string invalidChars = new string(Path.GetInvalidFileNameChars());
            foreach (char c in invalidChars)
            {
                nome = nome.Replace(c.ToString(), "");
            }

            // Remover espaços e limitar tamanho
            nome = nome.Trim().Replace(" ", "_");
            if (nome.Length > 50)
            {
                nome = nome.Substring(0, 50);
            }

            return nome;
        }
    }
}