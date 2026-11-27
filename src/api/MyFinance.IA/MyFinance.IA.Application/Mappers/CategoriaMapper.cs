using MyFinance.IA.Application.DTOs.CategoriaDTO;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Application.Mappers
{
    public static class CategoriaMapper
    {
        public static CategoriaResponse ToResponse(this Categoria categoria)
            => new(
                categoria.Id,
                categoria.Nome,
                categoria.Descricao,
                categoria.Tipo,
                categoria.Cor,
                categoria.LimiteMensal,
                categoria.Ativo,
                categoria.EhPadrao);

        public static IEnumerable<CategoriaResponse> ToResponse(this IEnumerable<Categoria> categorias)
            => categorias.Select(ToResponse).ToList();
    }
}
