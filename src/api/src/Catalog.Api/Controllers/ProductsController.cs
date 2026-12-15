using Catalog.Application.Interfaces;
using Catalog.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers
{



    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductsController(IProductService service)
        {
            _service = service;
        }



        // GET /api/products/100000
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken ct)
        {
            var product = await _service.GetByIdAsync(id, ct);
            return Ok(product);
        }

        // POST /api/products
        [HttpPost]
        public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request, CancellationToken ct)
        {
            var created = await _service.CreateAsync(request, ct);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/products/100000
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductResponse>> Update(int id, UpdateProductRequest request, CancellationToken ct)
        {
            var updated = await _service.UpdateAsync(id, request, ct);

            return Ok(updated);
        }

        // DELETE /api/products/100000
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);

            return NoContent();
        }

        // GET /api/products?page=2&pageSize=20&sortBy=price&descending=true
        [HttpGet]
        public async Task<ActionResult<PagedResponse<ProductResponse>>> GetList(int page = 1, int pageSize = 10, string? sortBy = null, bool descending = false, CancellationToken ct = default)
        {
            var list = await _service.GetListAsync(page, pageSize, sortBy, descending, ct);
            return Ok(list);
        }

        // GET /api/products/search?name=lens
        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> Search(string name, CancellationToken ct)
        {
            var list = await _service.SearchByNameAsync(name, ct);

            return Ok(list);
        }

        // GET /api/products/stock-level?min=0&max=50
        [HttpGet("stock-level")]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetByStockLevel(int min = 0, int max = int.MaxValue, CancellationToken ct = default)
        {
            var list = await _service.GetByStockLevelAsync(min, max, ct);

            return Ok(list);
        }

        // POST /api/products/{id}/decrement-stock/{quantity}
        [HttpPost("{id:int}/decrement-stock/{quantity:int}")]
        public async Task<ActionResult<ProductResponse>> DecrementStock(int id, int quantity, CancellationToken ct)
        {
            var product = await _service.DecrementStockAsync(id, quantity, ct);

            return Ok(product);
        }

        // POST /api/products/{id}/add-to-stock/{quantity}
        [HttpPost("{id:int}/add-to-stock/{quantity:int}")]
        public async Task<ActionResult<ProductResponse>> AddToStock(int id, int quantity, CancellationToken ct)
        {
            var product = await _service.AddToStockAsync(id, quantity, ct);

            return Ok(product);
        }



    }
}
