using IT_Identity.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace IT_Identity.Configuration
{
    public class LoginViewModelConfiguration
    {
        public static void Configure(ModelStateDictionary modelState, LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
                modelState.AddModelError(nameof(model.Email), "Email is required.");
            else if (!System.Text.RegularExpressions.Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                modelState.AddModelError(nameof(model.Email), "Invalid email format.");

            if (string.IsNullOrWhiteSpace(model.Password))
                modelState.AddModelError(nameof(model.Password), "Password is required.");
            else if (model.Password.Length < 4)
                modelState.AddModelError(nameof(model.Password), "Password must be at least 4 characters.");
        }
    }
}
