using LibrarySystem.Domain.Enums;
using MediatR;

namespace LibrarySystem.Application.Commands
{
    public class UpdateFineCommand : IRequest<int>
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsSuccessful { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int MemberId { get; set; }
    }
}
