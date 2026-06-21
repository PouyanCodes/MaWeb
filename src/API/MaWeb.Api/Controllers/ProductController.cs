
using MediatR;
using MaWeb.API.Utility;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Shop;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Shop.Requests.Queries;
using MaWeb.Application.Features.Shop.Requests.Commands;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : Controller
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await _mediator.Send(new GetProductByIdRequest { Id = id });
            return Ok(product);
        }


        [HttpGet("url/{url}")]
        public async Task<ActionResult<ProductDTO>> GetProductByUrl(string url)
        {
            var product = await _mediator.Send(new GetProductByUrlRequest { Url = url });
            return Ok(product);
        }


        [HttpGet]
        public async Task<ActionResult<List<ProductDTO>>> GetProducts()
        {
            var products = await _mediator.Send(new GetProductsRequest { });
            return Ok(products);
        }


        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<List<ProductDTO>>> GetProductsByCategoryId(int categoryId)
        {
            var products = await _mediator.Send(new GetProductsByCategoryIdRequest { CategoryId = categoryId });
            return Ok(products);
        }


        [HttpGet("category/slug/{slug}")]
        public async Task<ActionResult<List<ProductDTO>>> GetProductsByCategorySlug(string slug)
        {
            var products = await _mediator.Send(new GetProductsByCategorySlugRequest { Slug = slug });
            return Ok(products);
        }


        [HttpGet("{productId}/categories")]
        public async Task<ActionResult<List<int>>> GetProductCategories(int productId)
        {
            var categories = await _mediator.Send(new GetProductCategoriesRequest { ProductId = productId });
            return Ok(categories);
        }


        [HttpGet("owner/{ownerId}")]
        public async Task<ActionResult<List<ProductDTO>>> GetOwnerProducts(int ownerId, [FromQuery] int count = 0)
        {
            var products = await _mediator.Send(new GetOwnerProductsRequest { OwnerId = ownerId, Count = count });
            return Ok(products);
        }


        [HttpGet("filter")]
        public async Task<ActionResult<List<ProductDTO>>> GetProductsByFilter([FromQuery] string filter = "", [FromQuery] string? brand = "", [FromQuery] int? categoryId = null, [FromQuery] int pageId = 1, [FromQuery] int take = 5)
        {
            var products = await _mediator.Send(new GetProductsByFilterRequest
            {
                CategoryId = categoryId,
                Filter = filter,
                Brand = brand,
                Page = pageId,
                Take = take
            });

            return Ok(products);
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] CreateProductDTO productDTO)
        {
            var response = await _mediator.Send(new CreateProductCommand { CreateProductDTO = productDTO });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] EditProductDTO productDTO)
        {
            await _mediator.Send(new EditProductCommand { EditProductDTO = productDTO });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpPost("{productId}/categories/{categoryId}")]
        public async Task<ActionResult> AddCategoryToProduct(int productId, int categoryId)
        {
            var response = await _mediator.Send(new AddCategoryToProductCommand { ProductId = productId, CategoryId = categoryId });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpPost("{productId}/categories")]
        public async Task<ActionResult> AddCategoriesToProduct(int productId, [FromBody] List<int> categoryIds)
        {
            var response = await _mediator.Send(new AddCategoriesToProductCommand { ProductId = productId, CategoryIds = categoryIds });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteProductByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpDelete("permanent/{id}")]
        public async Task<ActionResult> DeletePermanent(int id)
        {
            await _mediator.Send(new DeleteProductPermanentByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpDelete("multiple")]
        public async Task<ActionResult> DeleteMultipleProducts([FromBody] List<int> productIds)
        {
            await _mediator.Send(new DeleteManyProductsCommand { ProductsId = productIds });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpDelete("{productId}/categories")]
        public async Task<ActionResult> DeleteProductCategories(int productId)
        {
            await _mediator.Send(new DeleteProductCategoriesCommand { ProductId = productId });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> ExistsById(int id)
        {
            var response = await _mediator.Send(new ProductExistsByIdRequest { Id = id });
            return Ok(response);
        }


        [HttpGet("exists/url/{url}")]
        public async Task<ActionResult<bool>> ExistsByUrl(string url)
        {
            var response = await _mediator.Send(new ProductExistsByUrlRequest { Url = url });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(5)]
        [HttpGet("{id}/match-url/{url}")]
        public async Task<ActionResult<bool>> MatchIdWithUrl(int id, string url)
        {
            var response = await _mediator.Send(new MatchIdWithUrlRequest { Id = id, Url = url });
            return Ok(response);
        }


        [HttpGet("{productId}/has-category")]
        public async Task<ActionResult<bool>> HasCategory(int productId)
        {
            var response = await _mediator.Send(new HasCategoryRequest { ProductId = productId });
            return Ok(response);
        }


        [HttpGet("{productId}/owner/{ownerId}/check")]
        public async Task<ActionResult<bool>> CheckProductOwner(int productId, int ownerId)
        {
            var response = await _mediator.Send(new CheckProductOwnerRequest { OwnerId = ownerId, ProductId = productId });
            return Ok(response);
        }
    }
}
