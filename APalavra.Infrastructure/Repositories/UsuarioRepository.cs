using Microsoft.EntityFrameworkCore;
using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using APalavra.Infrastructure.Data;

namespace APalavra.Infrastructure.Repositories;

/// <summary>
/// Repositório de usuários.
/// BUG CORRIGIDO: AdicionarAsync agora chama SaveChangesAsync — sem isso
/// o registro era perdido porque o EF não fazia o INSERT no banco.
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _ctx;
    public UsuarioRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Usuario?> ObterPorIdAsync(int id) =>
        await _ctx.Usuarios.FindAsync(id);

    /// <summary>Busca por e‑mail normalizado (lowercase).</summary>
    public async Task<Usuario?> ObterPorEmailAsync(string email) =>
        await _ctx.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email.Trim().ToLower());

    public async Task<List<Usuario>> ObterTodosAsync() =>
        await _ctx.Usuarios.OrderBy(u => u.Nome).ToListAsync();

    /// <summary>
    /// Adiciona e persiste o usuário no banco.
    /// IMPORTANTE: SaveChangesAsync aqui é obrigatório — sem ele o INSERT não acontece.
    /// </summary>
    public async Task<Usuario> AdicionarAsync(Usuario u)
    {
        u.Email = u.Email.Trim().ToLower();    // normaliza antes de salvar
        _ctx.Usuarios.Add(u);
        await _ctx.SaveChangesAsync();         // ← BUG ORIGINAL: faltava esta linha
        return u;
    }

    public async Task<Usuario> AtualizarAsync(Usuario u)
    {
        _ctx.Usuarios.Update(u);
        await _ctx.SaveChangesAsync();
        return u;
    }

    public async Task RemoverAsync(int id)
    {
        var u = await _ctx.Usuarios.FindAsync(id);
        if (u is not null)
        {
            _ctx.Usuarios.Remove(u);
            await _ctx.SaveChangesAsync();
        }
    }
}
