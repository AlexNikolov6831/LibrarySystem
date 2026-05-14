using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Api.DTO.Request
{
    public class UpdateFineDto
    {
        public decimal Amount { get; set; }
        public bool IsSuccessful { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int MemberId { get; set; }
    }
}
