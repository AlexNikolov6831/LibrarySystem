using LibrarySystem.Application.Models.Category;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetCategoryByIdQuery(int id) : IRequest<CategoryResponseModel>
    {
        public int Id { get; set; } = id;
    }
}
