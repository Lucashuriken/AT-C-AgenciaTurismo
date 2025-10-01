// Pages/Destinos/Index.cshtml.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages.Destinos
{
    [Authorize] // PARTE 4.12 - Proteger com autenticação
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public IList<Destino> Destinos { get; set; } = new List<Destino>();

        public async Task OnGetAsync()
        {
            // IgnoreQueryFilters para mostrar também os deletados
            Destinos = await _context.Destinos
                .IgnoreQueryFilters()
                .OrderBy(d => d.Pais)
                .ThenBy(d => d.Cidade)
                .ToListAsync();
        }
    }
}