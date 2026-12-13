using BookBorrow.Model.Exceptions;
using BookBorrow.Model.Requests;
using BookBorrow.Model.Responses;
using BookBorrow.Model.SearchObjects;
using BookBorrow.Services.Database;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace BookBorrow.Services;

public class CategoryService(BookBorrowDbContext database, IMapper mapper)
    : BaseCRUDService<CategoryResponse, BaseSearchObject, Category, CategoryUpsertRequest, CategoryUpsertRequest>(database, mapper), ICategoryService
{
    protected override IQueryable<Category> ApplyFilter(IQueryable<Category> query, BaseSearchObject search)
    {
        if (!string.IsNullOrWhiteSpace(search.FTS))
        {
            query = query.Where(category => category.Name.Contains(search.FTS));
        }
        return query;
    }

    protected override async Task BeforeDelete(Category category)
    {
        var bookCount = await Database.Books.CountAsync(book => book.CategoryId == category.Id);
        if (bookCount > 0)
        {
            throw new BusinessException($"Kategoriju \"{category.Name}\" nije moguće obrisati jer je koristi {bookCount} knjiga.");
        }
    }
}
