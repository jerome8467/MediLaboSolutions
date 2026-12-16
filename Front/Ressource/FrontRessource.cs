using System.Globalization;
using System.Resources;

namespace Front.Ressource
{
    public class FrontRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(FrontRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");

        public static string ServerUnavailable
        {
            get { return resourceManager.GetString("ServerUnavailable", cultureInfo) ?? string.Empty; }
        }

        public static string PatientCreated
        {
            get { return resourceManager.GetString("PatientCreated", cultureInfo) ?? string.Empty; }
        }

        public static string PatientUpdated
        {
            get { return resourceManager.GetString("PatientUpdated", cultureInfo) ?? string.Empty; }
        }

        public static string PatientCreateFailed
        {
            get { return resourceManager.GetString("PatientCreateFailed", cultureInfo) ?? string.Empty; }
        }

        public static string PatientUpdateFailed
        {
            get { return resourceManager.GetString("PatientUpdateFailed", cultureInfo) ?? string.Empty; }
        }

        public static string NoteCreated
        {
            get { return resourceManager.GetString("NoteCreated", cultureInfo) ?? string.Empty; }
        }

        public static string NoteUpdated
        {
            get { return resourceManager.GetString("NoteUpdated", cultureInfo) ?? string.Empty; }
        }

        public static string NoteCreateFailed
        {
            get { return resourceManager.GetString("NoteCreateFailed", cultureInfo) ?? string.Empty; }
        }

        public static string NoteUpdateFailed
        {
            get { return resourceManager.GetString("NoteUpdateFailed", cultureInfo) ?? string.Empty; }
        }

    }
}