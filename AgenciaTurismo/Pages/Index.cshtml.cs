// Pages/Index.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public List<PacoteTuristico> PacotesDisponiveis { get; set; } = new List<PacoteTuristico>();
        public int TotalClientes { get; set; }
        public int TotalReservas { get; set; }
        public int TotalPacotes { get; set; }
        public decimal ReceitaTotal { get; set; }

        public async Task OnGetAsync()
        {
            // Carregar estatísticas
            TotalClientes = await _context.Clientes.CountAsync();
            TotalReservas = await _context.Reservas.CountAsync();
            TotalPacotes = await _context.PacotesTuristicos.CountAsync();
            ReceitaTotal = await _context.Reservas.SumAsync(r => r.ValorTotal);

            // Carregar pacotes disponíveis (com data futura)
            PacotesDisponiveis = await _context.PacotesTuristicos
                .Include(p => p.Destinos)
                .Include(p => p.Reservas)
                .Where(p => p.DataInicio > DateTime.Now)
                .OrderBy(p => p.DataInicio)
                .Take(6) // Apenas os 6 primeiros
                .ToListAsync();
        }
    }
}