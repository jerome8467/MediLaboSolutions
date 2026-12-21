using System.Security.Claims;

namespace Users.Logger
{
    public class IncomingRequestMiddleware
    {

        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<IncomingRequestMiddleware> _logger;

        public IncomingRequestMiddleware (RequestDelegate requestDelegate, ILogger<IncomingRequestMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        /// <summary>
        /// Executes the middleware to capture the HTTP request.
        /// Logs the URL, method, username, status and status code.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            PathString path = context.Request.Path;
            string method = context.Request.Method;
            string username = context.User.Identity?.Name ?? "Anonyme";

            await _requestDelegate(context);

            int statusCode = context.Response.StatusCode;
            string status = (statusCode >= 200 && statusCode < 300) ? "Success" : "Failure";

            _logger.LogInformation(
                "\nURL: {path} \nMETHOD: {method} \nUSER: {username} \nSTATUS: {status} \nCODE: {statusCode} ",
                path, method, username, status, statusCode);

        }
    }
}
