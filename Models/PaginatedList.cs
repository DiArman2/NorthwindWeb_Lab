using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Models;

// Datos de paginación sin tipo genérico, para que el partial _Pager sirva a cualquier módulo
public interface IPaginatedList
{
    int PageIndex { get; }
    int PageSize { get; }
    int TotalPages { get; }
    int TotalCount { get; }
    bool HasPreviousPage { get; }
    bool HasNextPage { get; }
}

// Lista con una sola página de resultados más el total de registros
public class PaginatedList<T> : List<T>, IPaginatedList
{
    public const int DefaultPageSize = 5;

    public int PageIndex { get; }
    public int PageSize { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    private PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = count;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        AddRange(items);
    }

    // Exige una consulta ordenada (OrderBy) para que Skip/Take den páginas estables
    public static async Task<PaginatedList<T>> CreateAsync(
        IOrderedQueryable<T> source, int? pageNumber, int pageSize = DefaultPageSize)
    {
        var count = await source.CountAsync();

        // Ajusta el número de página al rango válido
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        var pageIndex = Math.Clamp(pageNumber ?? 1, 1, totalPages);

        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
