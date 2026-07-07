namespace IT_Middleware.Middlewares
{
    public class RequestLoggingMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context) 
        {
            Console.WriteLine("Handling request: " + context.Request.Path);
            await next(context);
            Console.WriteLine($"Finished handling request: {context.Response.StatusCode}");
        }
    }
}
