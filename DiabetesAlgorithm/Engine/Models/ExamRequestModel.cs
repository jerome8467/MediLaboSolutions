using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Ressource;
using DiabetesAlgorithm.Attribute;
using System.ComponentModel.DataAnnotations;

namespace DiabetesAlgorithm.Engine.Models
{

    /// <summary>
    /// Information received to calculate the risk: birthday, gender and commentaries of the patient.
    /// </summary>
    public class ExamRequestModel
    {
        [Required(ErrorMessageResourceType = typeof(DiabeteRessource),
            ErrorMessageResourceName = "BirthdayRequired")]
        [BirthdayValid]
        public DateOnly? Birthday { get; set; }

        [Required(ErrorMessageResourceType = typeof(DiabeteRessource),
        ErrorMessageResourceName = "GenderRequired")]
        [EnumDataType(typeof(Genders), ErrorMessageResourceType = typeof(DiabeteRessource),
        ErrorMessageResourceName = "GenderTypeInvalid")]
        public Genders? Gender { get; set; }

        public IEnumerable<string> CommentaryList { get; set; } = new List<string>();
        
    }
}
