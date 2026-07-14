using Contraseñas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Contraseñas.Controllers
{
    public class PasswordController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new PasswordGeneratorViewModel());
        }

        [HttpPost]
        public IActionResult Index(PasswordGeneratorViewModel model)
        {
            if (!model.IncludeUppercase &&
                !model.IncludeLowercase &&
                !model.IncludeNumbers &&
                !model.IncludeSymbols)
            {
                ModelState.AddModelError("", "Debes seleccionar al menos un tipo de carácter.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.GeneratedPassword = GeneratePassword(model);

            return View(model);
        }

        private string GeneratePassword(PasswordGeneratorViewModel model)
        {
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string numbers = "0123456789";
            const string symbols = "!@#$%^&*()_-+=<>?";

            StringBuilder characterPool = new StringBuilder();

            if (model.IncludeUppercase)
                characterPool.Append(uppercase);

            if (model.IncludeLowercase)
                characterPool.Append(lowercase);

            if (model.IncludeNumbers)
                characterPool.Append(numbers);

            if (model.IncludeSymbols)
                characterPool.Append(symbols);

            StringBuilder password = new StringBuilder();

            for (int i = 0; i < model.Length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(characterPool.Length);
                password.Append(characterPool[index]);
            }

            return password.ToString();
        }
    }
}
