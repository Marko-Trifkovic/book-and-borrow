using BookBorrow.Model.Exceptions;
using BookBorrow.Model.SearchObjects;
using BookBorrow.Services.Database;
using MapsterMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookBorrow.Services;

public abstract class BaseCRUDService<TModel, TSearch, TDbEntity, TInsert, TUpdate>(BookBorrowDbContext database, IMapper mapper)
    : BaseService<TModel, TSearch, TDbEntity>(database, mapper), ICRUDService<TModel, TSearch, TInsert, TUpdate>
    where TSearch : BaseSearchObject
    where TDbEntity : class, new()
{
    public virtual async Task<TModel> CreateAsync(TInsert request)
    {
        var entity = new TDbEntity();
        Mapper.Map(request, entity);
        await BeforeInsert(entity, request);

        Database.Set<TDbEntity>().Add(entity);
        await SaveChangesWithClearErrorsAsync();
        return MapToResponse(entity);
    }

    public virtual async Task<TModel> UpdateAsync(int id, TUpdate request)
    {
        var entity = await Database.Set<TDbEntity>().FindAsync(id)
            ?? throw new NotFoundException("Traženi zapis ne postoji.");
        Mapper.Map(request, entity);
        await BeforeUpdate(entity, request);

        await SaveChangesWithClearErrorsAsync();
        return MapToResponse(entity);
    }

    public virtual async Task DeleteAsync(int id)
    {
        var entity = await Database.Set<TDbEntity>().FindAsync(id)
            ?? throw new NotFoundException("Traženi zapis ne postoji.");
        await BeforeDelete(entity);

        Database.Set<TDbEntity>().Remove(entity);
        await SaveChangesWithClearErrorsAsync();
    }

    protected virtual Task BeforeInsert(TDbEntity entity, TInsert request) => Task.CompletedTask;

    protected virtual Task BeforeUpdate(TDbEntity entity, TUpdate request) => Task.CompletedTask;

    // Servis ovdje provjerava veze i baca BusinessException sa porukom koji podaci koriste zapis.
    protected virtual Task BeforeDelete(TDbEntity entity) => Task.CompletedTask;

    // Zadnja linija odbrane: ako servis nije uhvatio duplikat ili vezu, baza ga odbije, a korisnik dobija razumljivu poruku umjesto 500.
    protected async Task SaveChangesWithClearErrorsAsync()
    {
        try
        {
            await Database.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new BusinessException("Zapis sa ovim podacima već postoji.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            throw new BusinessException("Zapis nije moguće obrisati ili izmijeniti jer ga koriste drugi podaci.");
        }
    }
}
