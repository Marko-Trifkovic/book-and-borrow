using BookBorrow.Model.Exceptions;
using BookBorrow.Model.Responses;
using BookBorrow.Model.SearchObjects;
using BookBorrow.Services.Database;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace BookBorrow.Services;

public abstract class BaseService<TModel, TSearch, TDbEntity>(BookBorrowDbContext database, IMapper mapper) : IService<TModel, TSearch>
    where TSearch : BaseSearchObject
    where TDbEntity : class
{
    protected readonly BookBorrowDbContext Database = database;
    protected readonly IMapper Mapper = mapper;

    public virtual async Task<PagedResult<TModel>> GetAsync(TSearch search)
    {
        var query = ApplyFilter(AddIncludes(Database.Set<TDbEntity>().AsNoTracking()), search);

        int? totalCount = search.IncludeTotalCount ? await query.CountAsync() : null;

        // PageSize je ograničen i ovdje, ne samo validacijom, jer servis mogu zvati i drugi servisi.
        var pageSize = Math.Clamp(search.PageSize, 1, 100);
        var entities = await query
            .OrderBy(entity => EF.Property<int>(entity, "Id"))
            .Skip(Math.Max(search.Page, 0) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<TModel> { Items = entities.Select(MapToResponse).ToList(), TotalCount = totalCount };
    }

    public virtual async Task<TModel> GetByIdAsync(int id)
    {
        var entity = await AddIncludes(Database.Set<TDbEntity>().AsNoTracking())
            .FirstOrDefaultAsync(entity => EF.Property<int>(entity, "Id") == id)
            ?? throw new NotFoundException("Traženi zapis ne postoji.");
        return MapToResponse(entity);
    }

    protected virtual IQueryable<TDbEntity> AddIncludes(IQueryable<TDbEntity> query) => query;

    protected virtual IQueryable<TDbEntity> ApplyFilter(IQueryable<TDbEntity> query, TSearch search) => query;

    protected virtual TModel MapToResponse(TDbEntity entity) => Mapper.Map<TModel>(entity);
}
