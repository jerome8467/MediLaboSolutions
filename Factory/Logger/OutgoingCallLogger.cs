using System.Security.Claims;

namespace Factory.Logger
{
    public class OutgoingCallLogger: IOutgoingCallLogger
    {
        private readonly ILogger<OutgoingCallLogger> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OutgoingCallLogger(ILogger<OutgoingCallLogger> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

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
