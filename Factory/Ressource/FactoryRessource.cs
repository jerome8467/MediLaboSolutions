using System.Globalization;
using System.Resources;

namespace Factory.Ressource
{
    public class FactoryRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(FactoryRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");

        public static string InvalidResponsePatient
        {
            get { return resourceManager.GetString("InvalidResponsePatient", cultureInfo) ?? string.Empty; }
        }
        public static string PatientIdRequired
        {
            get { return resourceManager.GetString("PatientIdRequired", cultureInfo) ?? string.Empty; }
        }
        public static string InvalidResponseDiabete
        {
            get { return resourceManager.GetString("InvalidResponseDiabete", cultureInfo) ?? string.Empty; }
        }
        public static string UnexpectedError
        {
            get { return resourceManager.GetString("UnexpectedError", cultureInfo) ?? string.Empty; }
        }
        public static string InvalidResponseHistoric
        {
            get { return resourceManager.GetString("InvalidResponseHistoric", cultureInfo) ?? string.Empty; }
        }
        public static string PatientsUnavailable
        {
            get { return resourceManager.GetString("PatientsUnavailable", cultureInfo) ?? string.Empty; }
        }
        public static string HistoricUnavailable
        {
            get { return resourceManager.GetString("HistoricUnavailable", cultureInfo) ?? string.Empty; }
        }
        public static string DiabeteUnavailable
        {
            get { return resourceManager.GetString("DiabeteUnavailable", cultureInfo) ?? string.Empty; }
        }
        public static string RiskNotCalculated
        {
            get { return resourceManager.GetString("RiskNotCalculated", cultureInfo) ?? string.Empty; }
        }
        public static string InvalidValue
        {
            get { return resourceManager.GetString("InvalidValue", cultureInfo) ?? string.Empty; }
        }

    }
}