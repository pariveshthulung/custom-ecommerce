namespace Ecommerce.Application.Features.CategoryFeature.Queries;

public static class GetCategoryTreeQuery
{
    #region Query
    public record Query : IQuery<BaseResult<IReadOnlyList<Response>>>;
    #endregion

    #region Handler
    public class Handler(IReadonlyCategoryRepository readonlyCategoryRepository)
        : IQueryHandler<Query, BaseResult<IReadOnlyList<Response>>>
    {
        public async Task<BaseResult<IReadOnlyList<Response>>> Handle(
            Query request,
            CancellationToken cancellationToken
        )
        {
            // The whole tree is small, so it is loaded once and assembled in memory.
            var categories = await readonlyCategoryRepository.GetAllWithInvarientsAsync(
                cancellationToken
            );
            var childrenByParentId = categories
                .Where(x => x.ParentCategoryId is not null)
                .ToLookup(x => x.ParentCategoryId!.Value);

            var roots = categories
                .Where(x => x.ParentCategoryId is null)
                .OrderBy(x => x.Name)
                .Select(x => ToResponse(x, childrenByParentId))
                .ToList();
            return BaseResult<IReadOnlyList<Response>>.Ok(roots);
        }

        private static Response ToResponse(
            Category category,
            ILookup<long, Category> childrenByParentId
        ) =>
            new(
                category.Guid,
                category.Name,
                category
                    .Invarients.OrderBy(x => x.Id)
                    .Select(invarient => new InvarientResponse(
                        invarient.Guid,
                        invarient.Name,
                        invarient
                            .InvarientOptions.OrderBy(x => x.Id)
                            .Select(option => new InvarientOptionResponse(option.Guid, option.Value))
                            .ToList()
                    ))
                    .ToList(),
                childrenByParentId[category.Id]
                    .OrderBy(x => x.Name)
                    .Select(x => ToResponse(x, childrenByParentId))
                    .ToList()
            );
    }
    #endregion

    #region Response
    public record Response(
        Guid CategoryGuid,
        string Name,
        IReadOnlyList<InvarientResponse> Invarients,
        IReadOnlyList<Response> SubCategories
    );

    public record InvarientResponse(
        Guid InvarientGuid,
        string Name,
        IReadOnlyList<InvarientOptionResponse> Options
    );

    public record InvarientOptionResponse(Guid InvarientOptionGuid, string Value);
    #endregion
}
