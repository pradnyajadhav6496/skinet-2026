using API.RequestHelpers;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected async Task<ActionResult> CreatePagedResult<T>(IGenericRepository<T> repository,
             ISpecification<T> spec, int pageIndex, int pageSize) where T : BaseEntity
        {
            var data = await repository.ListAsync(spec);
            var count = await repository.CountAsync(spec);
            var pagination = new Pagination<T>(pageIndex, pageSize, count, data);
            return Ok(pagination);
        } 

        protected async Task<ActionResult> CreatePagedResult<T, TDto>(IGenericRepository<T> repo, ISpecification<T> spec,
            int pageIndex, int pageSize, Func<T, TDto> toDto) where T : BaseEntity, IDtoConvertible where TDto : class
        {
            var data = await repo.ListAsync(spec);
            var count = await repo.CountAsync(spec);
            var dtoItems = data.Select(toDto).ToList();
            var pagination = new Pagination<TDto>(pageIndex, pageSize, count, dtoItems);
            return Ok(pagination);
        }
    }
}
