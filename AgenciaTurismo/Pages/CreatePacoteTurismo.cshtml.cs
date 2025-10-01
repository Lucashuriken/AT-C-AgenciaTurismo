// Pages/CreatePacoteTuristico.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; }

        [BindProperty]
        public List<int> DestinosSelecionados { get; set; } = new List<int>();

        public MultiSelectList DestinosMultiSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            await CarregarDestinos();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // VALIDAÇÃO CUSTOMIZADA: Título deve ter pelo menos 3 caracteres
            if (string.IsNullOrWhiteSpace(PacoteTuristico.Titulo) ||
                PacoteTuristico.Titulo.Length < 3)
            {
                ModelState.AddModelError("PacoteTuristico.Titulo",
                    "O título deve ter pelo menos 3 caracteres");
            }

            // Validar data futura
            if (PacoteTuristico.DataInicio <= DateTime.Now)
            {
                ModelState.AddModelError("PacoteTuristico.DataInicio",
                    "A data de início deve ser futura");
            }

            if (!ModelState.IsValid)
            {
                await CarregarDestinos();
                return Page();
            }

            // Adicionar destinos selecionados
            if (DestinosSelecionados != null && DestinosSelecionados.Any())
            {
                var destinos = await _context.Destinos
                    .Where(d => DestinosSelecionados.Contains(d.Id))
                    .ToListAsync();
                PacoteTuristico.Destinos = destinos;
            }

            _context.PacotesTuristicos.Add(PacoteTuristico);
            await _context.SaveChangesAsync();

            // PARTE 1.2 - Registrar nos logs
            DelegatesService.RegistrarOperacao(
                $"Novo pacote criado: {PacoteTuristico.Titulo} (ID: {PacoteTuristico.Id})"
            );

            TempData["SuccessMessage"] = "Pacote turístico criado com sucesso!";
            return RedirectToPage("./Index");
        }

        private async Task CarregarDestinos()
        {
            var destinos = await _context.Destinos
                .Select(d => new
                {
                    d.Id,
                    Display = $"{d.Cidade}, {d.Pais}"
                })
                .ToListAsync();

            DestinosMultiSelectList = new MultiSelectList(destinos, "Id", "Display");
        }

        // PARTE 1.1 - Handler para calcular desconto usando delegate
        public IActionResult OnPostCalcularDesconto(decimal preco)
        {
            // Usar o delegate customizado
            CalculateDelegate calcularDesconto = DelegatesService.AplicarDesconto10Porcento;
            var precoComDesconto = calcularDesconto(preco);

            return new JsonResult(new
            {
                precoOriginal = preco,
                precoComDesconto = precoComDesconto,
                desconto = preco - precoComDesconto
            });
        }
    }
}