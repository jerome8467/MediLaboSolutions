using System.Globalization;
using System.Resources;

namespace Historic.Ressource
{
    public class NoteRessource
    {
        private static readonly ResourceManager resourceManager = new ResourceManager(typeof(NoteRessource));
        private static readonly CultureInfo cultureInfo = new CultureInfo("fr-FR");


        //////////// PATIENT ID //////////// 
        public static string PatientIdRequired
        {
            get { return resourceManager.GetString("PatientIdRequired", cultureInfo) ?? string.Empty; }
        }
        public static string PatientIdRange
        {
            get { return resourceManager.GetString("PatientIdRange", cultureInfo) ?? string.Empty; }
        }

        //////////// COMMENTARY //////////// 
        public static string CommentaryRequired
        {
            get { return resourceManager.GetString("CommentaryRequired", cultureInfo) ?? string.Empty; }
        }
        public static string CommentaryMaxLength
        {
            get { return resourceManager.GetString("CommentaryMaxLength", cultureInfo) ?? string.Empty; }
        }

        //////////// GLOBAL ERRORS //////////// 
        public static string NoteNotFound
        {
            get { return resourceManager.GetString("NoteNotFound", cultureInfo) ?? string.Empty; }
        }
        public static string NoteIdInvalid
        {
            get { return resourceManager.GetString("NoteIdInvalid", cultureInfo) ?? string.Empty; }
        }
        public static string NoteIdRequired
        {
            get { return resourceManager.GetString("NoteIdRequired", cultureInfo) ?? string.Empty; }
        }


    }
}
