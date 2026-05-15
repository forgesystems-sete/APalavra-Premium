using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

/// <summary>
/// Serviço de aplicação para operações relacionadas a Categoria.
/// </summary>
public class CategoriaService
{
    private readonly ICategoriaRepository _repo;

    public CategoriaService(ICategoriaRepository repo) => _repo = repo;

    public async Task<List<Categoria>> ObterTodasAsync() => await _repo.ObterTodasAsync();
    
        /// <summary>
        /// Realiza a operação ObterPorIdAsync.
        /// </summary>
        public async Task<Categoria?> ObterPorIdAsync(int id) => await _repo.ObterPorIdAsync(id);

    public async Task SalvarAsync(Categoria categoria)
    {
        Console.WriteLine($">>> [CategoriaService] SalvarAsync: Id={categoria.Id}, Nome={categoria.Nome}");
        try
        {
            if (categoria.Id == 0)
                await _repo.AdicionarAsync(categoria);
            else
                await _repo.AtualizarAsync(categoria);
            Console.WriteLine(">>> [CategoriaService] Persistência concluída.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> [CategoriaService] ERRO: " + ex.ToString());
            throw;
        }
    }

    public async Task RemoverAsync(int id) => await _repo.RemoverAsync(id);
}
