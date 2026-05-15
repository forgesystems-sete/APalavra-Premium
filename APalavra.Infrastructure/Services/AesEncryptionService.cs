using APalavra.Domain.Interfaces;

namespace APalavra.Infrastructure.Services;

public class AesEncryptionService : IEncryptionService
{
    public string Criptografar(string textoPlano) => textoPlano;
    public string Descriptografar(string textoCifrado) => textoCifrado;
}
