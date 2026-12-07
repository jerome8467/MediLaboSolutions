using Historic.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Historic.Engine.Models
{
    public class NoteModelForUpdate
    {
        [Required(ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "CommentaryRequired")]
        [MaxLength(5000, ErrorMessageResourceType = typeof(NoteRessource), ErrorMessageResourceName = "CommentaryMaxLength")]
        public string Commentary { get; set; } = string.Empty;
    }
}
