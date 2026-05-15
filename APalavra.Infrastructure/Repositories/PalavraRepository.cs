using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório para Palavra.
/// </summary>
public class PalavraRepository : IPalavraRepository
{
    private readonly AppDbContext _context;
    public PalavraRepository(AppDbContext context) => _context = context;

    public async Task<List<Palavra>> ObterTodasAsync()
        => await _context.Palavras.Include(p => p.Categoria).Include(p => p.Autor)
            .OrderByDescending(p => p.DataCriacao).ToListAsync();

    public async Task<List<Palavra>> ObterPublicadasAsync()
        => await _context.Palavras.Where(p => p.Publicado).Include(p => p.Categoria).Include(p => p.Autor)
            .OrderByDescending(p => p.DataCriacao).ToListAsync();

    public async Task<Palavra?> ObterPorIdAsync(int id)
        => await _context.Palavras.Include(p => p.Categoria).Include(p => p.Autor)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Palavra>> BuscarAsync(string termo)
        => await _context.Palavras.Where(p => p.Titulo.Contains(termo) || p.Conteudo.Contains(termo)).ToListAsync();

    public async Task<List<Palavra>> ObterPorCategoriaAsync(int categoriaId)
        => await _context.Palavras.Where(p => p.CategoriaId == categoriaId).ToListAsync();

    public async Task AdicionarAsync(Palavra palavra)
    {
        Console.WriteLine($">>> [Repo] Adicionando: Titulo={palavra.Titulo}, CatId={palavra.CategoriaId}, AutorId={palavra.AutorId}, Publicado={palavra.Publicado}");
        try
        {
            await _context.Palavras.AddAsync(palavra);
            Console.WriteLine(">>> [Repo] ANTES SaveChangesAsync");
            await _context.SaveChangesAsync();
            Console.WriteLine(">>> [Repo] SALVO com sucesso. Id gerado: " + palavra.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> [Repo] ERRO SaveChanges: " + ex.ToString());
            throw;
        }
    }

    public async Task AtualizarAsync(Palavra palavra)
    {
        _context.Palavras.Update(palavra);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var p = await _context.Palavras.FindAsync(id);
        if (p != null) { _context.Palavras.Remove(p); await _context.SaveChangesAsync(); }
    }
}
