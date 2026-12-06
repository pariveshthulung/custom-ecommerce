using Ecommerce.Application.Features.CategoryFeature.Commands;
using Ecommerce.Application.Features.CategoryFeature.Queries;
using Ecommerce.Shared.Wrappers;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController(IMapper mapper, ISender sender, ILogger<ProductController> logger)
    : EcommerceControllerBase(mapper, sender)
{
    private const string _swaggerOperationTag = "Category";

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("category")]
    [SwaggerOperation(
        Summary = "Add new category",
        Description = "Add new category",
        OperationId = "Catgory.add",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Add new cagtegory", typeof(Guid))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddCategory(
        [FromBody] CategoryDto categoryDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(categoryDto.ToCommand(), cancellationToken);

            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding category");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("subCategory")]
    [SwaggerOperation(
        Summary = "Add subcategory",
        Description = "Add subcategory",
        OperationId = "Subcatgory.add",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Add sub category", typeof(Guid))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddSubcategory(
        [FromBody] SubcategoryDto subcategoryDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(subcategoryDto.ToCommand(), cancellationToken);

            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding subcategory");
            throw;
        }
    }

    [HttpGet("tree")]
    [SwaggerOperation(
        Summary = "Get the category tree with attributes and options",
        Description = "Get the category tree with attributes and options",
        OperationId = "Category.tree",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Category tree", typeof(BaseResult<IReadOnlyList<GetCategoryTreeQuery.Response>>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> GetCategoryTree(
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(new GetCategoryTreeQuery.Query(), cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting category tree");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPut("{categoryGuid:guid}")]
    [SwaggerOperation(
        Summary = "Rename category",
        Description = "Rename category",
        OperationId = "Category.update",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Category renamed", typeof(BaseResult<UpdateCategoryCommand.Response>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> UpdateCategory(
        [FromRoute] Guid categoryGuid,
        [FromBody] CategoryUpdateDto categoryUpdateDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = categoryUpdateDto.ToCommand(categoryGuid);
            var response = await Sender.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating category");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpDelete("{categoryGuid:guid}")]
    [SwaggerOperation(
        Summary = "Delete category (soft delete)",
        Description = "Delete category (soft delete)",
        OperationId = "Category.delete",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Category deleted")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> DeleteCategory(
        [FromRoute] Guid categoryGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = new DeleteCategoryCommand.Command(categoryGuid);
            await Sender.Send(command, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting category");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("{categoryGuid:guid}/invarients")]
    [SwaggerOperation(
        Summary = "Add attribute to category",
        Description = "Add attribute to category",
        OperationId = "Category-invarient.add",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Attribute added", typeof(BaseResult<AddInvarientCommand.Response>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddInvarient(
        [FromRoute] Guid categoryGuid,
        [FromBody] InvarientDto invarientDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = invarientDto.ToAddCommand(categoryGuid);
            var response = await Sender.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding attribute");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPut("{categoryGuid:guid}/invarients/{invarientGuid:guid}")]
    [SwaggerOperation(
        Summary = "Rename attribute",
        Description = "Rename attribute",
        OperationId = "Category-invarient.update",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Attribute renamed", typeof(BaseResult<UpdateInvarientCommand.Response>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> UpdateInvarient(
        [FromRoute] Guid categoryGuid,
        [FromRoute] Guid invarientGuid,
        [FromBody] InvarientDto invarientDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = invarientDto.ToUpdateCommand(categoryGuid, invarientGuid);
            var response = await Sender.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating attribute");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpDelete("{categoryGuid:guid}/invarients/{invarientGuid:guid}")]
    [SwaggerOperation(
        Summary = "Delete attribute and its options",
        Description = "Delete attribute and its options",
        OperationId = "Category-invarient.delete",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Attribute deleted")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> DeleteInvarient(
        [FromRoute] Guid categoryGuid,
        [FromRoute] Guid invarientGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = new DeleteInvarientCommand.Command(categoryGuid, invarientGuid);
            await Sender.Send(command, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting attribute");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("{categoryGuid:guid}/invarients/{invarientGuid:guid}/options")]
    [SwaggerOperation(
        Summary = "Add option to attribute",
        Description = "Add option to attribute",
        OperationId = "Category-invarient-option.add",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Option added", typeof(BaseResult<AddInvarientOptionCommand.Response>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddInvarientOption(
        [FromRoute] Guid categoryGuid,
        [FromRoute] Guid invarientGuid,
        [FromBody] InvarientOptionDto invarientOptionDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = invarientOptionDto.ToAddCommand(categoryGuid, invarientGuid);
            var response = await Sender.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding option");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPut("{categoryGuid:guid}/invarients/{invarientGuid:guid}/options/{invarientOptionGuid:guid}")]
    [SwaggerOperation(
        Summary = "Rename option",
        Description = "Rename option",
        OperationId = "Category-invarient-option.update",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Option renamed", typeof(BaseResult<UpdateInvarientOptionCommand.Response>))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> UpdateInvarientOption(
        [FromRoute] Guid categoryGuid,
        [FromRoute] Guid invarientGuid,
        [FromRoute] Guid invarientOptionGuid,
        [FromBody] InvarientOptionDto invarientOptionDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = invarientOptionDto.ToUpdateCommand(
                categoryGuid,
                invarientGuid,
                invarientOptionGuid
            );
            var response = await Sender.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating option");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpDelete("{categoryGuid:guid}/invarients/{invarientGuid:guid}/options/{invarientOptionGuid:guid}")]
    [SwaggerOperation(
        Summary = "Delete option",
        Description = "Delete option",
        OperationId = "Category-invarient-option.delete",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "Option deleted")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> DeleteInvarientOption(
        [FromRoute] Guid categoryGuid,
        [FromRoute] Guid invarientGuid,
        [FromRoute] Guid invarientOptionGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var command = new DeleteInvarientOptionCommand.Command(
                categoryGuid,
                invarientGuid,
                invarientOptionGuid
            );
            await Sender.Send(command, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting option");
            throw;
        }
    }
}
