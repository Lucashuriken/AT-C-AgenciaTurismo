using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    [BindProperty]
    public Destino Destino { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        Destino = await _context.Destinos.FindAsync(id);
        return Destino == null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _context.Attach(Destino).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Destino atualizado!";
        return RedirectToPage("./Index");
    }
}