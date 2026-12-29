using Factory.Engine.Enums;

namespace Factory.Engine.Models
{

    /// <summary>
    /// OUT: information built by Factory and sent to DiabetesAlgorithm to calculate the risk.
    /// </summary>
    public class ExamRequestModel
    {
        public DateOnly Birthday { get; set; }
        public Genders Gender { get; set; }
        public IEnumerable<string> CommentaryList { get; set; } = new List<string>();
        
    }
}
