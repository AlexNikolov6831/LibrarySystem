using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Api.DTO.Request
{
    public class CreateFineDto
    {
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int MemberId { get; set; }
    }
}
