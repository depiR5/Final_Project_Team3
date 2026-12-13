using Demo_BLL.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace OnlineDemo_PL.ViewModels
{
    public static class ModelStateExtensions
    {
        public static void AddErrors(this ModelStateDictionary modelState, OperationResult result)
        {
            foreach (var (key, message) in result.Errors)
                modelState.AddModelError(key, message);
        }

        /// <summary>First validation message for a field, or null. Use "" for the form-level message.</summary>
        public static string? FirstError(this ViewDataDictionary viewData, string key)
            => viewData.ModelState.TryGetValue(key, out var entry)
                ? entry.Errors.FirstOrDefault()?.ErrorMessage
                : null;
    }
}
