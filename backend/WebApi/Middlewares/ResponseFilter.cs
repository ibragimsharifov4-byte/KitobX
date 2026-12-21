using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Middlewares;

public class ResponseFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: IApiResponse response } result) return;
        var action = context.RouteData.Values["action"]?.ToString();
        if (response.StatusCode == 200 && HttpMethods.IsPost(context.HttpContext.Request.Method)
            && action is "Create" or "Register" or "Upload" or "Publish" or "Photo" or "Avatar" or "Start" or "Wish" or "Review")
            response.StatusCode = 201;
        result.StatusCode = response.StatusCode;
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
