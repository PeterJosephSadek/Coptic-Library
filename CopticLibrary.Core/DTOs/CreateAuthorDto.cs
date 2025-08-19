using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.DTOs
{
    public class CreateAuthorDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Biography { get; set; }
        public string? ProfileImageURL { get; set; }

        public string AddedBy { get; set; } = null!;
        public DateTime AddedOn { get; set; }

    }
}
