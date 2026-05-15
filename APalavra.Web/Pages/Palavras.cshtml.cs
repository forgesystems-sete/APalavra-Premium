using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages;
public class PalavrasModel : PageModel
{
    private readonly PalavraService _svc;
    public List<Palavra> Palavras { get; set; } = new();
    public PalavrasModel(PalavraService svc) => _svc = svc;
    public async Task OnGetAsync() => Palavras = await _svc.ObterPublicadasAsync();
}
