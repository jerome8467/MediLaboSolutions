using System.Globalization;
using System.Resources;

namespace Front.Ressource
{
    public class LoginRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(LoginRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");

        public static string ServiceUnavailable
        {
            get { return resourceManager.GetString("ServiceUnavailable", cultureInfo) ?? string.Empty; }
        }

    }
}
