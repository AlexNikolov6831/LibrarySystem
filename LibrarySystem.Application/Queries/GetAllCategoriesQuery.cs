using LibrarySystem.Application.Models.Category;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetAllCategoriesQuery : IRequest<IEnumerable<CategoryResponseModel>>
    {
    }
}
