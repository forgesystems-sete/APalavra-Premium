using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using APalavra.Application.Services;

namespace APalavra.Web.Pages.Admin.Usuarios;

[Authorize(Roles = "Admin")]
public class CadastrarModel : PageModel
{
    private readonly AuthService _auth;
    public CadastrarModel(AuthService auth) => _auth = auth;
    public string? Mensagem { get; set; }

    public async Task<IActionResult> OnPostAsync(string nome, string email, string senha, string papel)
    {
        try
        {
            await _auth.RegistrarAsync(nome, email, senha, papel);
            Mensagem = "✅ Usuário cadastrado!";
        }
        catch (Exception ex) { Mensagem = $"❌ {ex.Message}"; }
        return Page();
    }
}
