using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.Models.Fine
{
    public class FineResponseModel
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsSuccessful { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int MemberId { get; set; }
    }
}
