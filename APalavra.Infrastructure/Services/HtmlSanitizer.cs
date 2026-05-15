using Ganss.Xss;
using DomainSanitizer = APalavra.Domain.Interfaces.IHtmlSanitizer;

namespace APalavra.Infrastructure.Services;

public class HtmlSanitizer : DomainSanitizer
{
    private readonly Ganss.Xss.HtmlSanitizer _sanitizer = new();

    public string Sanitizar(string html)
    {
        try
        {
            Console.WriteLine(">>> [HtmlSanitizer] Iniciando sanitização...");
            var result = _sanitizer.Sanitize(html);
            Console.WriteLine(">>> [HtmlSanitizer] Sanitização concluída.");
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> [HtmlSanitizer] ERRO: " + ex.ToString());
            throw;
        }
    }
}
