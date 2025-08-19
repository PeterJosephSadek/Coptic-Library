using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.DTOs
{
    public class AuthorDetailsDto : AuthorDto
    {
        public string? AddedBy { get; set; }
        public DateTime AddedOn { get; set; }

    }
}
