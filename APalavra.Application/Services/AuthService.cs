using APalavra.Domain.Entities;
using APalavra.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace APalavra.Application.Services;

/// <summary>
/// Serviço de aplicação para operações relacionadas a Auth.
/// </summary>
public class AuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUsuarioRepository repo, ILogger<AuthService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    
        /// <summary>
        /// Realiza a operação ValidarLoginAsync.
        /// </summary>
        public async Task<Usuario?> ValidarLoginAsync(string email, string senha)
    {
        try
        {
            _logger.LogInformation("Tentativa de login para: {Email}", email);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                _logger.LogWarning("Login falhou: campos vazios");
                return null;
            }

            var emailNorm = email.Trim().ToLower();
            var usuario = await _repo.ObterPorEmailAsync(emailNorm);
            
            if (usuario is null)
            {
                _logger.LogWarning("Login falhou: usuário não encontrado - {Email}", emailNorm);
                return null;
            }

            if (!usuario.Ativo)
            {
                _logger.LogWarning("Login falhou: usuário inativo - {Email}", emailNorm);
                return null;
            }

            var verified = BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash);
            _logger.LogInformation("Verificação de senha para {Email}: {Result}", emailNorm, verified);
            
            return verified ? usuario : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar login para {Email}", email);
            return null;
        }
    }

    public async Task RegistrarAsync(string nome, string email, string senha, string papel)
    {
        _logger.LogInformation("Tentativa de registro: {Email}", email);

        if (string.IsNullOrWhiteSpace(nome))
            throw new InvalidOperationException("Nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("E‑mail é obrigatório.");

        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
            throw new InvalidOperationException("Senha deve ter pelo menos 6 caracteres.");

        var emailNorm = email.Trim().ToLower();
        var existente = await _repo.ObterPorEmailAsync(emailNorm);
        
        if (existente is not null)
        {
            _logger.LogWarning("Registro falhou: e-mail já existe - {Email}", emailNorm);
            throw new InvalidOperationException("E‑mail já cadastrado.");
        }

        if (!Enum.TryParse<PapelUsuario>(papel, true, out var papelEnum))
            papelEnum = PapelUsuario.Autor;

        var usuario = new Usuario
        {
            Nome = nome.Trim(),
            Email = emailNorm,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha),
            Papel = papelEnum,
            Ativo = true, // ← Para teste: ativo por padrão. Em prod, mude para false
            CriadoEm = DateTime.UtcNow
        };

        await _repo.AdicionarAsync(usuario);
        _logger.LogInformation("Usuário registrado com sucesso: {Email}", emailNorm);
    }
}
