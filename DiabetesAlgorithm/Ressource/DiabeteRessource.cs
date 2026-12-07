using System.Globalization;
using System.Resources;

namespace DiabetesAlgorithm.Ressource
{
    public class DiabeteRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(DiabeteRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");

        //////////// DANGER LEVEL //////////// 
        public static string None
        {
            get { return resourceManager.GetString("None", cultureInfo) ?? string.Empty; }
        }
        public static string Borderline
        {
            get { return resourceManager.GetString("Borderline", cultureInfo) ?? string.Empty; }
        }
        public static string InDanger
        {
            get { return resourceManager.GetString("InDanger", cultureInfo) ?? string.Empty; }
        }
        public static string EarlyOnset
        {
            get { return resourceManager.GetString("EarlyOnset", cultureInfo) ?? string.Empty; }
        }

        ////////////  GENDER  //////////// 
        public static string GenderRequired
        {
            get { return resourceManager.GetString("GenderRequired", cultureInfo) ?? string.Empty; }
        }
        public static string GenderTypeInvalid
        {
            get { return resourceManager.GetString("GenderTypeInvalid", cultureInfo) ?? string.Empty; }
        }
        public static string Female
        {
            get { return resourceManager.GetString("Female", cultureInfo) ?? string.Empty; }
        }
        public static string Male
        {
            get { return resourceManager.GetString("Male", cultureInfo) ?? string.Empty; }
        }

        ////////////  BIRTHDAY //////////// 
        public static string BirthdayRequired
        {
            get { return resourceManager.GetString("BirthdayRequired", cultureInfo) ?? string.Empty; }
        }
        public static string BirthdayInFuture
        {
            get { return resourceManager.GetString("BirthdayInFuture", cultureInfo) ?? string.Empty; }
        }
    }
}
