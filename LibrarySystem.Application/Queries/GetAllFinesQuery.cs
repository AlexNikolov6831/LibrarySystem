using LibrarySystem.Application.Models.Fine;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetAllFinesQuery : IRequest<IEnumerable<FineResponseModel>>
    {
    }
}
