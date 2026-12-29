namespace Factory.Engine.Models.Historic
{

    /// <summary>
    /// New commentary received from the Front, sent as is to Historic, which validates it.
    /// </summary>
    public class NoteModelForUpdate
    {
        public string Commentary { get; set; } = string.Empty;
    }
}
