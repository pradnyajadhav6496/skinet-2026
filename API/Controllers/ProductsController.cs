using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Core.Interfaces;
using Core.Specifications;
using API.RequestHelpers;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{

    public class ProductsController(IUnitOfWork unit) : BaseApiController
    {       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts([FromQuery]ProductSpecParams specParams)
        {
            var spec = new ProductSpecification(specParams);
            return await CreatePagedResult(unit.Repository<Product>(), spec, specParams.PageIndex, specParams.PageSize);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await unit.Repository<Product>().GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            unit.Repository<Product>().Add(product);
            if(!await unit.Complete())
            {
                return BadRequest("Could not create product.");
            }
            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }
    
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody]Product product)
        {
            if (id != product.Id || !ProductExists(id))
            {
                return BadRequest("Can not update product. Product ID mismatch or product does not exist.");
            }

            unit.Repository<Product>().Update(product);
            if(! await unit.Complete())
            {
                return BadRequest("Could not update product.");
            }
            return NoContent();                        
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            unit.Repository<Product>().Remove(id);
            if(!await unit.Complete())
            {
                return BadRequest("Could not delete product.");
            }
            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return unit.Repository<Product>().Exists(id);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
        {
            var spec = new BrandListSpecification();
            var brands = await unit.Repository<Product>().ListAsync(spec);
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
        {
            var spec = new TypeListSpecification();
            var types = await unit.Repository<Product>().ListAsync(spec);
            return Ok(types);
        }
    }
}
