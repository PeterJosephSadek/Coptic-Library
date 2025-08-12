namespace CopticLibrary.Core.Entities
{
    public class Author : BaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Biography { get; set; }
        public string? ProfileImageURL { get; set; }

        public ICollection<Book>? Books { get; set; }


    }
}