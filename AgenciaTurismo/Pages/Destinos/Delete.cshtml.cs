using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    [BindProperty]
    public Destino Destino { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        Destino = await _context.Destinos
            .Include(d => d.PacotesTuristicos)
            .FirstOrDefaultAsync(m => m.Id == id);
        return Destino == null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        Destino = await _context.Destinos.FindAsync(id);

        if (Destino != null)
        {
            // SOFT DELETE ao invés de remover
            Destino.IsDeleted = true;
            Destino.DeletedAt = DateTime.Now;

            _context.Destinos.Update(Destino);
            await _context.SaveChangesAsync();

            DelegatesService.RegistrarOperacao(
                $"Destino excluído (soft): {Destino.Cidade}"
            );

            TempData["SuccessMessage"] = "Destino excluído!";
        }

        return RedirectToPage("./Index");
    }
}