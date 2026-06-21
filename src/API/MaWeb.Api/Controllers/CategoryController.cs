
using MediatR;
using MaWeb.API.Utility;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Grouping;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Grouping.Requests.Queries;
using MaWeb.Application.Features.Grouping.Requests.Commands;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategoryById(int id)
        {
            var category = await _mediator.Send(new GetCategoryByIdRequest { Id = id });
            return Ok(category);
        }


        [HttpGet("main")]
        public async Task<ActionResult<List<CategoryDTO>>> GetMainCategories()
        {
            var categories = await _mediator.Send(new GetMainCategoriesRequest());
            return Ok(categories);
        }


        [HttpGet("sub/{id}")]
        public async Task<ActionResult<List<CategoryDTO>>> GetSubCategories(int id)
        {
            var categories = await _mediator.Send(new GetSubCategoriesRequest { CategoryId = id });
            return Ok(categories);
        }


        [HttpGet("type/{categoryType}")]
        public async Task<ActionResult<List<CategoryDTO>>> GetCategoriesByType(string categoryType)
        {
            var categories = await _mediator.Send(new GetCategoriesByTypeRequest { CategoryType = categoryType });
            return Ok(categories);
        }


        [HttpGet]
        public async Task<ActionResult<List<CategoryDTO>>> GetCategories()
        {
            var categories = await _mediator.Send(new GetCategoriesRequest());
            return Ok(categories);
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] CreateCategoryDTO categoryDTO)
        {
            var response = await _mediator.Send(new CreateCategoryCommand { CreateCategoryDTO = categoryDTO });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] EditCategoryDTO categoryDTO)
        {
            await _mediator.Send(new EditCategoryCommand { Id = id, EditCategoryDTO = categoryDTO });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteCategoryByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpDelete("permanent/{id}")]
        public async Task<ActionResult> DeletePermanent(int id)
        {
            await _mediator.Send(new DeleteCategoryPermanentByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpDelete("multiple")]
        public async Task<ActionResult> DeleteMultipleCategories([FromBody] List<int> categoryIds)
        {
            await _mediator.Send(new DeleteManyCategoriesCommand { EntitiesId = categoryIds });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> ExistsById(int id)
        {
            var response = await _mediator.Send(new CategoryExistsByIdRequest { Id = id });
            return Ok(response);
        }


        [HttpGet("exists/slug/{slug}")]
        public async Task<ActionResult<bool>> ExistsBySlug(string slug)
        {
            var response = await _mediator.Send(new CategoryExistsBySlugRequest { Slug = slug });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(3)]
        [HttpGet("{id}/match-slug/{slug}")]
        public async Task<ActionResult<bool>> MatchIdWithSlug(int id, string slug)
        {
            var response = await _mediator.Send(new MatchIdWithSlugRequest { Id = id, Slug = slug });
            return Ok(response);
        }
    }
}
