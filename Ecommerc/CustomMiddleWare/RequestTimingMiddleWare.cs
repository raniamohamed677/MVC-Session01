using System.Diagnostics;

namespace Ecommerc.CustomMiddleWare
{
    public class RequestTimingMiddleWare
    {
        public RequestDelegate _next;
        public RequestTimingMiddleWare(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            
            await _next(context);
            watch.Stop();

            Console.WriteLine($" {context.Request.Path} -- {watch.ElapsedMilliseconds} ms");

        }
    }
}
