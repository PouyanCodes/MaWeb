
using MediatR;
using MaWeb.API.Utility;
using Microsoft.AspNetCore.Mvc;
using MaWeb.Application.DTOs.Blog;
using Microsoft.AspNetCore.Authorization;
using MaWeb.Application.Features.Blog.Requests.Queries;
using MaWeb.Application.Features.Blog.Requests.Commands;

namespace MaWeb.API.Controllers
{
    [ApiController]
    [Route("api/articles")]
    public class ArticleController : Controller
    {
        private readonly IMediator _mediator;

        public ArticleController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ArticleDTO>> GetArticleById(int id)
        {
            var article = await _mediator.Send(new GetArticleByIdRequest { Id = id });
            return Ok(article);
        }


        [HttpGet("url/{url}")]
        public async Task<ActionResult<ArticleDTO>> GetArticleByUrl(string url)
        {
            var article = await _mediator.Send(new GetArticleByUrlRequest { Url = url });
            return Ok(article);
        }


        [HttpGet]
        public async Task<ActionResult<List<ArticleDTO>>> GetArticles()
        {
            var articles = await _mediator.Send(new GetArticlesRequest { });
            return Ok(articles);
        }


        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<List<ArticleDTO>>> GetArticlesByCategoryId(int categoryId)
        {
            var articles = await _mediator.Send(new GetArticlesByCategoryIdRequest { CategoryId = categoryId });
            return Ok(articles);
        }


        [HttpGet("category/slug/{slug}")]
        public async Task<ActionResult<List<ArticleDTO>>> GetArticlesByCategorySlug(string slug)
        {
            var articles = await _mediator.Send(new GetArticlesByCategorySlugRequest { Slug = slug });
            return Ok(articles);
        }


        [HttpGet("{articleId}/categories")]
        public async Task<ActionResult<List<int>>> GetArticleCategories(int articleId)
        {
            var categories = await _mediator.Send(new GetArticleCategoriesRequest { ArticleId = articleId });
            return Ok(categories);
        }


        [HttpGet("owner/{ownerId}")]
        public async Task<ActionResult<List<ArticleDTO>>> GetOwnerArticles(int ownerId, [FromQuery] int count = 0)
        {
            var articles = await _mediator.Send(new GetOwnerArticlesRequest { OwnerId = ownerId, Count = count });
            return Ok(articles);
        }


        [HttpGet("filter")]
        public async Task<ActionResult<List<ArticleDTO>>> GetArticlesByFilter([FromQuery] string filter = "", [FromQuery] int? categoryId = null, [FromQuery] int pageId = 1, [FromQuery] int take = 5)
        {
            var articles = await _mediator.Send(new GetArticlesByFilterRequest
            {
                CategoryId = categoryId,
                Filter = filter,
                Page = pageId,
                Take = take
            });

            return Ok(articles);
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpPost]
        public async Task<ActionResult<int>> Post([FromBody] CreateArticleDTO articleDTO)
        {
            var response = await _mediator.Send(new CreateArticleCommand { CreateArticleDTO = articleDTO });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] EditArticleDTO articleDTO)
        {
            await _mediator.Send(new EditArticleCommand { EditArticleDTO = articleDTO });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpPost("{articleId}/categories/{categoryId}")]
        public async Task<ActionResult> AddCategoryToArticle(int articleId, int categoryId)
        {
            var response = await _mediator.Send(new AddCategoryToArticleCommand { ArticleId = articleId, CategoryId = categoryId });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpPost("{articleId}/categories")]
        public async Task<ActionResult> AddCategoriesToArticle(int articleId, [FromBody] List<int> categoryIds)
        {
            var response = await _mediator.Send(new AddCategoriesToArticleCommand { ArticleId = articleId, CategoryIds = categoryIds });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteArticleByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpDelete("permanent/{id}")]
        public async Task<ActionResult> DeletePermanent(int id)
        {
            await _mediator.Send(new DeleteArticlePermanentByIdCommand { Id = id });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpDelete("multiple")]
        public async Task<ActionResult> DeleteMultipleArticles([FromBody] List<int> articleIds)
        {
            await _mediator.Send(new DeleteManyArticlesCommand { ArticlesId = articleIds });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpDelete("{articleId}/categories")]
        public async Task<ActionResult> DeleteArticleCategories(int articleId)
        {
            await _mediator.Send(new DeleteArticleCategoriesCommand { ArticleId = articleId });
            return NoContent();
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> ExistsById(int id)
        {
            var response = await _mediator.Send(new ArticleExistsByIdRequest { Id = id });
            return Ok(response);
        }


        [HttpGet("exists/url/{url}")]
        public async Task<ActionResult<bool>> ExistsByUrl(string url)
        {
            var response = await _mediator.Send(new ArticleExistsByUrlRequest { Url = url });
            return Ok(response);
        }


        [Authorize]
        [CheckPermission(4)]
        [HttpGet("{id}/match-url/{url}")]
        public async Task<ActionResult<bool>> MatchIdWithUrl(int id, string url)
        {
            var response = await _mediator.Send(new MatchIdWithUrlRequest { Id = id, Url = url });
            return Ok(response);
        }


        [HttpGet("{articleId}/has-category")]
        public async Task<ActionResult<bool>> HasCategory(int articleId)
        {
            var response = await _mediator.Send(new HasCategoryRequest { ArticleId = articleId });
            return Ok(response);
        }


        [HttpGet("{articleId}/owner/{ownerId}/check")]
        public async Task<ActionResult<bool>> CheckArticleOwner(int articleId, int ownerId)
        {
            var response = await _mediator.Send(new CheckArticleOwnerRequest { OwnerId = ownerId, ArticleId = articleId });
            return Ok(response);
        }
    }
}
