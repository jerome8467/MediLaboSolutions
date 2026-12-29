using MongoDB.Bson;

namespace Historic.Database.Entity
{

    /// <summary>
    /// Note of a doctor stored in MongoDB. The id is a MongoDB ObjectId, and PatientId links the note to a patient.
    /// </summary>
    public class Note
    {
        public ObjectId Id { get; set; }
        public int PatientId {  get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string Commentary {  get; set; } = string.Empty;
    }
}
