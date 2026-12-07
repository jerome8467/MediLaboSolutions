using MongoDB.Bson;

namespace Historic.Database.Entity
{
    public class Note
    {
        public ObjectId Id { get; set; }
        public int PatientId {  get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string Commentary {  get; set; } = string.Empty;
    }
}
