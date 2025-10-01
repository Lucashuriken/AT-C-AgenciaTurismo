// Pages/CreateCliente.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages
{
    public class CreateClienteModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public CreateClienteModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cliente Cliente { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Verificar se o modelo é válido
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Validação customizada: Email único
            var emailExiste = _context.Clientes.Any(c => c.Email == Cliente.Email);
            if (emailExiste)
            {
                ModelState.AddModelError("Cliente.Email", "Este email já está cadastrado");
                return Page();
            }

            // Definir data de cadastro
            Cliente.DataCadastro = DateTime.Now;

            // Adicionar ao contexto
            _context.Clientes.Add(Cliente);

            // Salvar no banco
            await _context.SaveChangesAsync();

            // PARTE 1.2 - Registrar operação nos logs
            DelegatesService.RegistrarOperacao(
                $"Novo cliente cadastrado: {Cliente.Nome} (Email: {Cliente.Email})"
            );

            // Mensagem de sucesso
            TempData["SuccessMessage"] = "Cliente cadastrado com sucesso!";

            // Redirecionar para Index
            return RedirectToPage("./Index");
        }
    }
}