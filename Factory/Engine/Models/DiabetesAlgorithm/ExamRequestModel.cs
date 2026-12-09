using Factory.Engine.Enums;

namespace Factory.Engine.Models
{
    public class ExamRequestModel
    {
        public DateOnly Birthday { get; set; }
        public Genders Gender { get; set; }
        public IEnumerable<string> CommentaryList { get; set; } = new List<string>();
        
    }
}
