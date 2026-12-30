using System.Globalization;
using System.Resources;

namespace Patients.Ressource
{
    public class PatientRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(PatientRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");


        //////////// FIRST NAME //////////// 
        public static string FirstNameRequired
        {
            get { return resourceManager.GetString("FirstNameRequired", cultureInfo) ?? string.Empty; }
        }
        public static string FirstNameMaxLength
        {
            get { return resourceManager.GetString("FirstNameMaxLength", cultureInfo) ?? string.Empty; }
        }

        ////////////  LAST NAME //////////// 
        public static string LastNameRequired
        {
            get { return resourceManager.GetString("LastNameRequired", cultureInfo) ?? string.Empty; }
        }
        public static string LastNameMaxLength
        {
            get { return resourceManager.GetString("LastNameMaxLength", cultureInfo) ?? string.Empty; }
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

        ////////////  ADDRESS //////////// 
        public static string StreetMaxLength
        {
            get { return resourceManager.GetString("StreetMaxLength", cultureInfo) ?? string.Empty; }
        }
        public static string PostalCodeMaxLength
        {
            get { return resourceManager.GetString("PostalCodeMaxLength", cultureInfo) ?? string.Empty; }
        }
        public static string CityMaxLength
        {
            get { return resourceManager.GetString("CityMaxLength", cultureInfo) ?? string.Empty; }
        }

        ////////////  PHONE NUMBER //////////// 
        public static string PhoneNumberMaxLength
        {
            get { return resourceManager.GetString("PhoneNumberMaxLength", cultureInfo) ?? string.Empty; }
        }

        //////////// GLOBAL ERRORS //////////// 
        public static string PatientNotFound
        {
            get { return resourceManager.GetString("PatientNotFound", cultureInfo) ?? string.Empty; }
        }

        //////////// PAGINATION //////////// 
        public static string PageRange
        {
            get { return resourceManager.GetString("PageRange", cultureInfo) ?? string.Empty; }
        }
        public static string PageSizeRange
        {
            get { return resourceManager.GetString("PageSizeRange", cultureInfo) ?? string.Empty; }
        }
        public static string PaginationTooHigh
        {
            get { return resourceManager.GetString("PaginationTooHigh", cultureInfo) ?? string.Empty; }
        }

    }
}
