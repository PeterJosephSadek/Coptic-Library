
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateOnly PublishedDate { get; set; }
        public string? CoverImageURL { get; set; }
        public string? ContentText { get; set; }

        //Author
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;


    }
}
