using FirstAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Extensions
{
    public static class PaginationExtensions
    {
        public static async Task<PagedResponseDto<T>> ToPaginatedListAsync<T>(
            this IQueryable<T> source,
            int pageNumber,
            int pageSize)
        {
            var totalRecords = await source.CountAsync();
            var data = await source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResponseDto<T>(data, pageNumber, pageSize, totalRecords);
        }
    }
}
