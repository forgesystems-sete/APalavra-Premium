using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;

namespace APalavra.Application.Services;

/// <summary>
/// Serviço de aplicação para operações relacionadas a Palavra.
/// </summary>
public class PalavraService
{
    private readonly IPalavraRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public PalavraService(IPalavraRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<List<Palavra>> ObterPublicadasAsync() => await _repo.ObterPublicadasAsync();
    public async Task<List<Palavra>> ObterTodasAsync() => await _repo.ObterTodasAsync();
    
        /// <summary>
        /// Realiza a operação ObterPorIdAsync.
        /// </summary>
        public async Task<Palavra?> ObterPorIdAsync(int id) => await _repo.ObterPorIdAsync(id);

    public async Task SalvarAsync(Palavra palavra)
    {
        Console.WriteLine($">>> [PalavraService] SalvarAsync: Id={palavra.Id}, Título={palavra.Titulo}, CategoriaId={palavra.CategoriaId}");
        try
        {
            palavra.Conteudo = _sanitizer.Sanitizar(palavra.Conteudo);
            if (palavra.Id == 0)
                await _repo.AdicionarAsync(palavra);
            else
                await _repo.AtualizarAsync(palavra);
            Console.WriteLine(">>> [PalavraService] Persistência concluída.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> [PalavraService] ERRO: " + ex.ToString());
            throw;
        }
    }

    public async Task RemoverAsync(int id) => await _repo.RemoverAsync(id);
}
