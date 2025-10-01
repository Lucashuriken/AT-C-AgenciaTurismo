// Pages/CreateReserva.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages
{
    // PARTE 2.5 - Cadastro de Reserva com Validação
    public class CreateReservaModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public CreateReservaModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reserva Reserva { get; set; }

        public SelectList ClientesSelectList { get; set; }
        public SelectList PacotesSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            await CarregarSelectLists();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // VALIDAÇÃO 1: ModelState
            if (!ModelState.IsValid)
            {
                await CarregarSelectLists();
                return Page();
            }

            // Carregar o pacote com suas reservas
            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

            if (pacote == null)
            {
                ModelState.AddModelError("", "Pacote turístico não encontrado");
                await CarregarSelectLists();
                return Page();
            }

            // VALIDAÇÃO 2: Pacote disponível (data futura e com vagas)
            if (!pacote.EstaDisponivel)
            {
                ModelState.AddModelError("", "Pacote não está disponível (data passada ou sem vagas)");
                await CarregarSelectLists();
                return Page();
            }

            // VALIDAÇÃO 3: Cliente não pode reservar mesmo pacote na mesma data
            var reservaExistente = await _context.Reservas
                .AnyAsync(r => r.ClienteId == Reserva.ClienteId
                    && r.PacoteTuristicoId == Reserva.PacoteTuristicoId
                    && r.DataReserva.Date == pacote.DataInicio.Date);

            if (reservaExistente)
            {
                ModelState.AddModelError("", "Cliente já possui reserva para este pacote nesta data");
                await CarregarSelectLists();
                return Page();
            }

            // VALIDAÇÃO 4: Verificar capacidade disponível
            int reservasAtivas = pacote.Reservas.Count(r => !r.IsDeleted);
            if (reservasAtivas >= pacote.CapacidadeMaxima)
            {
                ModelState.AddModelError("", "Pacote sem vagas disponíveis");
                await CarregarSelectLists();
                return Page();
            }

            // PARTE 1.3 - Usar Func para calcular valor total
            // Func<int, decimal, decimal> recebe participantes e preço, retorna total
            Reserva.ValorTotal = DelegatesService.CalcularValorTotal(
                Reserva.NumeroParticipantes,
                pacote.Preco
            );

            // Salvar reserva
            _context.Reservas.Add(Reserva);
            await _context.SaveChangesAsync();

            // PARTE 1.2 - Registrar operação usando Multicast Delegate
            string operacao = $"Nova reserva criada: ID {Reserva.Id}, Cliente {Reserva.ClienteId}, " +
                            $"Pacote {Reserva.PacoteTuristicoId}, Valor: R$ {Reserva.ValorTotal:F2}";
            DelegatesService.RegistrarOperacao(operacao);

            // PARTE 1.4 - Verificar e disparar evento de capacidade
            var totalReservas = await _context.Reservas
                .CountAsync(r => r.PacoteTuristicoId == Reserva.PacoteTuristicoId && !r.IsDeleted);

            Reserva.CheckCapacity(totalReservas, pacote.CapacidadeMaxima);

            TempData["SuccessMessage"] = "Reserva criada com sucesso!";
            return RedirectToPage("./Index");
        }

        private async Task CarregarSelectLists()
        {
            // SelectList para Clientes
            ClientesSelectList = new SelectList(
                await _context.Clientes.ToListAsync(),
                "Id",
                "Nome"
            );

            // SelectList para Pacotes (apenas disponíveis)
            var pacotesDisponiveis = await _context.PacotesTuristicos
                .Where(p => p.DataInicio > DateTime.Now)
                .Select(p => new
                {
                    p.Id,
                    Display = $"{p.Titulo} - {p.DataInicio:dd/MM/yyyy} - R$ {p.Preco:F2}"
                })
                .ToListAsync();

            PacotesSelectList = new SelectList(pacotesDisponiveis, "Id", "Display");
        }

        // PARTE 1.3 - Método AJAX para calcular valor em tempo real
        public async Task<IActionResult> OnGetCalcularValorAsync(int pacoteId, int participantes)
        {
            var pacote = await _context.PacotesTuristicos.FindAsync(pacoteId);
            if (pacote == null)
                return new JsonResult(new { error = "Pacote não encontrado" });

            // Usar o Func para calcular
            var valorTotal = DelegatesService.CalcularValorTotal(participantes, pacote.Preco);

            return new JsonResult(new { valorTotal = valorTotal });
        }
    }
}