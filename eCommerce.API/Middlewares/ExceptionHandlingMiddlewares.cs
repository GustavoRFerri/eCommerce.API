namespace eCommerce.API.Middlewares;

public class ExceptionHandlingMiddlewares
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddlewares> _logger;
    public ExceptionHandlingMiddlewares(RequestDelegate next, ILogger<ExceptionHandlingMiddlewares> logger)
    {
        _next = next;
        _logger = logger;
    }


    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            httpContext.Response.StatusCode = 500;
            _logger.LogError(ex, "An unexpected error occurred.");
            _logger.LogError($"{ex.GetType().ToString()}: {ex.Message}");

            if  (ex.InnerException is not null)
            {
                _logger.LogError($"{ex.InnerException.GetType().ToString()}: {ex.InnerException.Message}");             
            }
            await httpContext.Response.WriteAsync($"An unexpected fault happened. Try again later. Error: {ex.Message}");
            httpContext.Response.StatusCode = 500; // internal Srever Error
            await httpContext.Response.WriteAsJsonAsync(new {Message = ex.Message, Type = ex.GetType().ToString()});
        }
    }   
    
}

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddlewares>();
        }
    }