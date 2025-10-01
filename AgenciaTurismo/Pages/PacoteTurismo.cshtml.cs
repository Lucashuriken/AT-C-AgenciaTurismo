// Pages/PacoteTuristicoDetails.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Pages
{
    // PARTE 2.7 - Detalhamento via Roteamento na URL
    public class PacoteTuristicoDetailsModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public PacoteTuristicoDetailsModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; }
        public int TotalReservas { get; set; }
        public decimal ReceitaTotal { get; set; }

        // ROTEAMENTO: Recebe ID via URL
        public async Task<IActionResult> OnGetAsync(int id)
        {
            PacoteTuristico = await _context.PacotesTuristicos
                .Include(p => p.Destinos)           // Incluir destinos
                .Include(p => p.Reservas)           // Incluir reservas
                    .ThenInclude(r => r.Cliente)    // Incluir cliente de cada reserva
                .FirstOrDefaultAsync(p => p.Id == id);

            if (PacoteTuristico == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            // Calcular estatísticas
            TotalReservas = PacoteTuristico.Reservas.Count(r => !r.IsDeleted);
            ReceitaTotal = PacoteTuristico.Reservas
                .Where(r => !r.IsDeleted)
                .Sum(r => r.ValorTotal);

            return Page();
        }
    }
}