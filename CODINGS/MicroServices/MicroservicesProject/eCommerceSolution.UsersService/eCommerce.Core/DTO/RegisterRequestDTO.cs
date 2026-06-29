using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO
{
    public record class RegisterRequestDTO(
        string? Email,string? password,string? PersonName,GenderOptions Gender
        );
}
