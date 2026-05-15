using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using APalavra.Application.Services;
using APalavra.Domain.Entities;

namespace APalavra.Web.Pages.Admin.Palavras;

[Authorize(Roles = "Admin")]
public class GerenciarModel : PageModel
{
    private readonly PalavraService _palavraService;
    private readonly CategoriaService _categoriaService;

    public GerenciarModel(PalavraService palavraService, CategoriaService categoriaService)
    {
        _palavraService = palavraService;
        _categoriaService = categoriaService;
    }

    [BindProperty] public Palavra Palavra { get; set; } = new();
    public List<SelectListItem> Categorias { get; set; } = new();
    [TempData] public string? Erro { get; set; }

    public async Task OnGetAsync(int? id)
    {
        var cats = await _categoriaService.ObterTodasAsync();
        Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();

        if (id.HasValue)
        {
            var existente = await _palavraService.ObterPorIdAsync(id.Value);
            if (existente != null) Palavra = existente;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var cats = await _categoriaService.ObterTodasAsync();
            Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();
            return Page();
        }

        try
        {
            if (Palavra.DataCriacao == default) Palavra.DataCriacao = DateTime.UtcNow;
            Palavra.AutorId = null;
            await _palavraService.SalvarAsync(Palavra);
            TempData["Mensagem"] = Palavra.Id == 0 ? "✅ Palavra criada!" : "✅ Palavra atualizada!";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            Erro = $"❌ Erro: {ex.Message}";
            var cats = await _categoriaService.ObterTodasAsync();
            Categorias = cats.Select(c => new SelectListItem(c.Nome, c.Id.ToString())).ToList();
            return Page();
        }
    }
}
