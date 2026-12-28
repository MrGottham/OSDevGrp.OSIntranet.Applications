using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

namespace OSDevGrp.OSIntranet.Bff.WebApi.ModelBinders;

/// <summary>
/// Binds a single query string value exactly as sent, so that empty and whitespace-only values are not converted to null and length validation applies to them.
/// </summary>
internal sealed class RawQueryStringModelBinder : IModelBinder
{
    #region Methods

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        StringValues values = bindingContext.HttpContext.Request.Query[bindingContext.FieldName];
        if (values.Count > 1)
        {
            bindingContext.ModelState.AddModelError(bindingContext.ModelName, $"The field {bindingContext.ModelName} must not be specified more than once.");
            bindingContext.Result = ModelBindingResult.Failed();

            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(values.Count == 1 ? values[0] : null);

        return Task.CompletedTask;
    }

    #endregion
}