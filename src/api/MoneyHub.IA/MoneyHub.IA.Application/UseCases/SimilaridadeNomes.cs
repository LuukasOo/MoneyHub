using System.Globalization;
using System.Text;

namespace MoneyHub.IA.Application.UseCases
{
    /// <summary>Compara nomes de produtos pelos tokens relevantes (Jaccard), para detectar o mesmo produto anunciado com títulos diferentes.</summary>
    public static class SimilaridadeNomes
    {
        private static readonly HashSet<string> Irrelevantes = new(StringComparer.Ordinal)
        {
            "kit", "de", "da", "do", "das", "dos", "com", "e", "para", "em", "a", "o", "c", "p", "un", "und", "unidades", "pcs", "pecas", "peca"
        };

        public static HashSet<string> Tokens(string? nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return [];

            var sb = new StringBuilder(nome.Length);
            foreach (var c in nome.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                    continue;

                sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
            }

            return sb.ToString()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(t => !Irrelevantes.Contains(t) && !t.All(char.IsDigit))
                .ToHashSet(StringComparer.Ordinal);
        }

        public static double Jaccard(HashSet<string> a, HashSet<string> b)
        {
            if (a.Count == 0 || b.Count == 0)
                return 0;

            var intersecao = a.Count(b.Contains);
            return (double)intersecao / (a.Count + b.Count - intersecao);
        }
    }
}
