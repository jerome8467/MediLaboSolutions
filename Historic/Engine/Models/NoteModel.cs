using Historic.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Historic.Engine.Models
{

    /// <summary>
    /// Note information received to create a note.
    /// </summary>
    public class NoteModel
    {
        [Required(ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "PatientIdRequired")]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "PatientIdRange")]
        public int? PatientId { get; set; }

        [Required(ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "CommentaryRequired")]
        [MaxLength(5000, ErrorMessageResourceType = typeof(NoteRessource),ErrorMessageResourceName = "CommentaryMaxLength")] 
        public string Commentary { get; set; } = string.Empty;
    }
}
