using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Application.Dto
{
    public record UserDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public record UserLoginDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
