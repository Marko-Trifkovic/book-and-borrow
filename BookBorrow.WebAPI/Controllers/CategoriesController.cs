using BookBorrow.Model.Requests;
using BookBorrow.Model.Responses;
using BookBorrow.Model.SearchObjects;
using BookBorrow.Services;

namespace BookBorrow.WebAPI.Controllers;

public class CategoriesController(ICategoryService service)
    : BaseCRUDController<CategoryResponse, BaseSearchObject, CategoryUpsertRequest, CategoryUpsertRequest>(service);
