using LibrarySystem.Domain.Enums;
using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class CreateFineCommand : IRequest<int>
    {
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int MemberId { get; set; }
    }
}
