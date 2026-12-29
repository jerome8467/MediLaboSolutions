using System.Security.Claims;

namespace DiabetesAlgorithm.Logger
{
    public class IncomingRequestMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<IncomingRequestMiddleware> _logger;

        public IncomingRequestMiddleware(RequestDelegate requestDelegate, ILogger<IncomingRequestMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        /// <summary>
        /// Captures the path, the method, the username and the role of the incoming request,
        /// passes the request to the next middleware of the pipeline,
        /// then logs the result (success or failure) and the status code of the response.
        /// </summary>
        /// <param name="context">The HTTP context of the current request (request, response and connected user).</param>
        public async Task InvokeAsync(HttpContext context)
        {
            PathString path = context.Request.Path;
            string method = context.Request.Method;
            string username = context.User.Identity?.Name ?? "Anonyme";
            string role = context.User.FindFirst(ClaimTypes.Role)?.Value ?? "Aucun";

            await _requestDelegate(context);

            int statusCode = context.Response.StatusCode;
            string status = (statusCode >= 200 && statusCode < 300) ? "Success" : "Failure";

            _logger.LogInformation(
                "\nURL: {path} \nMETHOD: {method} \nUSER: {username} \nROLE: {role} \nSTATUS: {status} \nCODE: {statusCode} ",
                path, method, username, role, status, statusCode);

        }
    }
}
