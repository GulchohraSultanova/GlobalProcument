using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.User
{
    public class ForgotPasswordRequestDto
    {
  
        public string Email { get; set; } = default!;

        // İstəyə görə override etmək üçün
 
    }
}
