using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Domain.Entities
{
    public class Fine
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public bool IsSuccessful { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
    }
}
