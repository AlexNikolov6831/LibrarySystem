using LibrarySystem.Application.Models.Fine;
using MediatR;

namespace LibrarySystem.Application.Queries
{
    public class GetFineByIdQuery(int id) : IRequest<FineResponseModel>
    {
        public int Id { get; set; } = id;
    }
}
