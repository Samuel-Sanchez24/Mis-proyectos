using System.ComponentModel.DataAnnotations;

namespace Contraseñas.Models
{
    public class PasswordGeneratorViewModel
    {
        [Range(4, 64, ErrorMessage = "La longitud debe estar entre 4 y 64 caracteres.")]
        public int Length { get; set; } = 12;

            public bool IncludeUppercase { get; set; } = true;

            public bool IncludeLowercase { get; set; } = true;

            public bool IncludeNumbers { get; set; } = true;

            public bool IncludeSymbols { get; set; } = true;

            public string? GeneratedPassword { get; set; }
 
    }
}
