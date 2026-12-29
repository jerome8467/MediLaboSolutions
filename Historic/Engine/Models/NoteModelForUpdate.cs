using Historic.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Historic.Engine.Models
{

    /// <summary>
    /// Note information received to update a note: only the commentary can change.
    /// </summary>
    public class NoteModelForUpdate
    {
        [Required(ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "CommentaryRequired")]
        [MaxLength(5000, ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "CommentaryMaxLength")]
        public string Commentary { get; set; } = string.Empty;
    }
}
