namespace LibrarySystem.Api.DTO.Request
{
    public class UpdateMemberDto
    {
        public int MaxBooksAllowed { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
    }
}
