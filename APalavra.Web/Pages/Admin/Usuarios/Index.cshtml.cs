using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Domain.Interfaces;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages.Admin.Usuarios;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IUsuarioRepository _repo;
    public List<Usuario> Usuarios { get; set; } = new();
    public IndexModel(IUsuarioRepository repo) => _repo = repo;
    public async Task OnGetAsync() => Usuarios = await _repo.ObterTodosAsync();
}
