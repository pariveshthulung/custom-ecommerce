using Ecommerce.Application.Features.CategoryFeature.Commands;
using static Ecommerce.Application.Features.CategoryFeature.Commands.AddSubcategoryCommand;

namespace Ecommerce.Api.Models;

public class CategoryDto
{
    public string Name { get; set; } = default!;
}

public class SubcategoryDto
{
    public Guid CategoryGuid { get; set; }
    public List<CategoryDto> SubCategories { get; set; } = [];
}

public class CategoryUpdateDto
{
    public string Name { get; set; } = default!;
}

public class InvarientDto
{
    public string Name { get; set; } = default!;
}

public class InvarientOptionDto
{
    public string Value { get; set; } = default!;
}

public static class CategoryExtension
{
    public static AddCategoryCommand.Command ToCommand(this CategoryDto dto) =>
        new AddCategoryCommand.Command { Name = dto.Name };

    public static AddSubcategoryCommand.Command ToCommand(this SubcategoryDto dto) =>
        new AddSubcategoryCommand.Command
        {
            CategoryGuid = dto.CategoryGuid,
            SubCategories = dto.SubCategories.Select(x => new SubCategoryModel(x.Name)).ToList()
        };

    public static UpdateCategoryCommand.Command ToCommand(
        this CategoryUpdateDto dto,
        Guid categoryGuid
    ) => new() { CategoryGuid = categoryGuid, Name = dto.Name };

    public static AddInvarientCommand.Command ToAddCommand(
        this InvarientDto dto,
        Guid categoryGuid
    ) => new() { CategoryGuid = categoryGuid, Name = dto.Name };

    public static UpdateInvarientCommand.Command ToUpdateCommand(
        this InvarientDto dto,
        Guid categoryGuid,
        Guid invarientGuid
    ) =>
        new()
        {
            CategoryGuid = categoryGuid,
            InvarientGuid = invarientGuid,
            Name = dto.Name
        };

    public static AddInvarientOptionCommand.Command ToAddCommand(
        this InvarientOptionDto dto,
        Guid categoryGuid,
        Guid invarientGuid
    ) =>
        new()
        {
            CategoryGuid = categoryGuid,
            InvarientGuid = invarientGuid,
            Value = dto.Value
        };

    public static UpdateInvarientOptionCommand.Command ToUpdateCommand(
        this InvarientOptionDto dto,
        Guid categoryGuid,
        Guid invarientGuid,
        Guid invarientOptionGuid
    ) =>
        new()
        {
            CategoryGuid = categoryGuid,
            InvarientGuid = invarientGuid,
            InvarientOptionGuid = invarientOptionGuid,
            Value = dto.Value
        };
}
