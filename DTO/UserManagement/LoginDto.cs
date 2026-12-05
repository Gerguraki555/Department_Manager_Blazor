using System;
using System.Collections.Generic;
using System.Text;

namespace DTO.UserManagement
{
    public record LoginDto
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
