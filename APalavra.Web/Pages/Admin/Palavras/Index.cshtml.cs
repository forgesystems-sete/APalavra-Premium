using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages.Admin.Palavras;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly PalavraService _svc;
    public List<Palavra> Palavras { get; set; } = new();
    [TempData] public string? Mensagem { get; set; }

    public IndexModel(PalavraService svc) => _svc = svc;

    public async Task OnGetAsync() => Palavras = await _svc.ObterTodasAsync();

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        await _svc.RemoverAsync(id);
        Mensagem = "🗑️ Palavra removida.";
        return RedirectToPage();
    }
}
