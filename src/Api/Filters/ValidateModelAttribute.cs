using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class ValidateModelAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var erros = context.ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => new
                {
                    campo = x.Key,
                    mensagem = x.Value.Errors.First().ErrorMessage
                })
                .ToList();

            context.Result = new BadRequestObjectResult(new
            {
                mensagem = "Existem campos inválidos",
                erros
            });
        }
    }
}
