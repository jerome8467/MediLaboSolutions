using Factory.Engine.Dto.Error;
using Factory.Ressource;

namespace Factory.Logger
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate requestDelegate, ILogger<ExceptionMiddleware> logger)
        {
            _requestDelegate = requestDelegate;
            _logger = logger;
        }

        /// <summary>
        /// Passes the request to the next middleware and catches any unexpected exception of Factory.
        /// Logs the details, then returns a 500 with the UnexpectedError message in the single ErrorDto format.
        /// If the response has already started, the exception is thrown again.
        /// </summary>
        /// <param name="context">The HTTP context of the current request.</param>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (Exception exception)
            {
                // Unexpected error in Factory : details in the log, simple message for the Front
                _logger.LogError(exception, FactoryRessource.UnexpectedError);

                if (context.Response.HasStarted)
                    throw;

                context.Response.StatusCode = 500;
                List<ErrorDto> errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                await context.Response.WriteAsJsonAsync(errors);
            }
        }
    }
}