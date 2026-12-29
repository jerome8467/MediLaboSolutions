using System.Security.Claims;

namespace Factory.Logger
{

    /// <summary>
    /// Logger of the outgoing calls of Factory. The connected user is read through IHttpContextAccessor,
    /// because this class is not a middleware and does not receive the HttpContext.
    /// </summary>
    public class OutgoingCallLogger: IOutgoingCallLogger
    {
        private readonly ILogger<OutgoingCallLogger> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OutgoingCallLogger(ILogger<OutgoingCallLogger> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Logs a call from Factory to a microservice: an information on success,
        /// a warning with the content of the answer on failure.
        /// </summary>
        /// <param name="microservice">The name of the called microservice.</param>
        /// <param name="url">The called url.</param>
        /// <param name="reponse">The answer of the microservice.</param>
        public async Task LogCall(string microservice, string url, HttpResponseMessage reponse)
        {
            string username = _httpContextAccessor.HttpContext?.User.Identity?.Name ?? "Anonyme";
            string role = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value ?? "Aucun";
            int statusCode = (int)reponse.StatusCode;
            string method = reponse.RequestMessage?.Method.ToString() ?? "Inconnu";

            if (reponse.IsSuccessStatusCode)
            {
                _logger.LogInformation(
                    "\nMICROSERVICE: {microservice} \nURL: {url} \nMETHOD: {method} \nUSER: {username} \nROLE: {role} \nSTATUS: Success \nCODE: {statusCode} ",
                    microservice, url, method, username, role, statusCode);
            }
            else
            {
                string messageErreur = await reponse.Content.ReadAsStringAsync();
                _logger.LogWarning(
                    "\nMICROSERVICE: {microservice} \nURL: {url} \nMETHOD: {method} \nUSER: {username} \nROLE: {role} \nSTATUS: Failure \nCODE: {statusCode} \nERROR: {messageErreur} ",
                    microservice, url, method, username, role, statusCode, messageErreur);
            }
        }

    }
}
