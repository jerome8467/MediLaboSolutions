using System.Globalization;
using System.Resources;

namespace Patients.Ressource
{
    public class PatientRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(PatientRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");


        //////////// FirstName //////////// 
        public static string FirstNameRequired
        {
            get { return resourceManager.GetString("FirstNameRequired", cultureInfo) ?? string.Empty; }
        }
        public static string FirstNameMaxLength
        {
            get { return resourceManager.GetString("FirstNameMaxLength", cultureInfo) ?? string.Empty; }
        }

        ////////////  LastName //////////// 
        public static string LastNameRequired
        {
            get { return resourceManager.GetString("LastNameRequired", cultureInfo) ?? string.Empty; }
        }
        public static string LastNameMaxLength
        {
            get { return resourceManager.GetString("LastNameMaxLength", cultureInfo) ?? string.Empty; }
        }

        ////////////  Birthday //////////// 
        public static string BirthdayRequired
        {
            get { return resourceManager.GetString("BirthdayRequired", cultureInfo) ?? string.Empty; }
        }

        ////////////  Gender //////////// 
        public static string GenderRequired
        {
            get { return resourceManager.GetString("GenderRequired", cultureInfo) ?? string.Empty; }
        }
        public static string GenderTypeInvalid
        {
            get { return resourceManager.GetString("GenderTypeInvalid", cultureInfo) ?? string.Empty; }
        }

        ////////////  Address //////////// 
        public static string AddressMaxLength
        {
            get { return resourceManager.GetString("AddressMaxLength", cultureInfo) ?? string.Empty; }
        }

        ////////////  PhoneNumber //////////// 
        public static string PhoneNumberMaxLength
        {
            get { return resourceManager.GetString("PhoneNumberMaxLength", cultureInfo) ?? string.Empty; }
        }

        //////////// NotFound //////////// 
        public static string PatientNotFound
        {
            get { return resourceManager.GetString("PatientNotFound", cultureInfo) ?? string.Empty; }
        }

        //////////// Pagination //////////// 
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
