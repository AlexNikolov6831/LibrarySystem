namespace LibrarySystem.Api.DTO.Request
{
    public class CreateMemberDto
    {
        public int MaxBooksAllowed { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
    }
}
