using BookBorrow.Model.Responses;
using BookBorrow.Model.SearchObjects;
using BookBorrow.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookBorrow.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseController<TModel, TSearch>(IService<TModel, TSearch> service) : ControllerBase
    where TSearch : BaseSearchObject
{
    [HttpGet]
    public virtual Task<PagedResult<TModel>> Get([FromQuery] TSearch search) => service.GetAsync(search);

    [HttpGet("{id:int}")]
    public virtual Task<TModel> GetById(int id) => service.GetByIdAsync(id);
}

// Izmjene su po defaultu samo za Admina; kontroler koji dozvoljava članu mora to eksplicitno preklopiti.
public abstract class BaseCRUDController<TModel, TSearch, TInsert, TUpdate>(ICRUDService<TModel, TSearch, TInsert, TUpdate> service)
    : BaseController<TModel, TSearch>(service)
    where TSearch : BaseSearchObject
{
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public virtual Task<TModel> Create([FromBody] TInsert request) => service.CreateAsync(request);

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public virtual Task<TModel> Update(int id, [FromBody] TUpdate request) => service.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
