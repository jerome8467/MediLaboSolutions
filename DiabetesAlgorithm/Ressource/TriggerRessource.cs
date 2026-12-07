using System.Globalization;
using System.Resources;

namespace DiabetesAlgorithm.Ressource
{
    public class TriggerRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(TriggerRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");

        public static string Hemoglobin
        {
            get { return resourceManager.GetString("Hemoglobin", cultureInfo) ?? string.Empty; }
        }
        public static string Microalbumin
        {
            get { return resourceManager.GetString("Microalbumin", cultureInfo) ?? string.Empty; }
        }
        public static string Height
        {
            get { return resourceManager.GetString("Height", cultureInfo) ?? string.Empty; }
        }
        public static string Weight
        {
            get { return resourceManager.GetString("Weight", cultureInfo) ?? string.Empty; }
        }
        public static string SmokerMale
        {
            get { return resourceManager.GetString("SmokerMale", cultureInfo) ?? string.Empty; }
        }
        public static string SmokerFemale
        {
            get { return resourceManager.GetString("SmokerFemale", cultureInfo) ?? string.Empty; }
        }
        public static string Abnormal
        {
            get { return resourceManager.GetString("Abnormal", cultureInfo) ?? string.Empty; }
        }
        public static string Cholesterol
        {
            get { return resourceManager.GetString("Cholesterol", cultureInfo) ?? string.Empty; }
        }
        public static string Dizziness
        {
            get { return resourceManager.GetString("Dizziness", cultureInfo) ?? string.Empty; }
        }
        public static string Relapse
        {
            get { return resourceManager.GetString("Relapse", cultureInfo) ?? string.Empty; }
        }
        public static string Reaction
        {
            get { return resourceManager.GetString("Reaction", cultureInfo) ?? string.Empty; }
        }
        public static string Antibodies
        {
            get { return resourceManager.GetString("Antibodies", cultureInfo) ?? string.Empty; }
        }
    }
}