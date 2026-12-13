using Historic.Engine.Models;

namespace HistoricTest.Integration.Outils
{
    public static class CreateModel
    {
        public static NoteModel NewValidNoteModel(string commentary)
        {
            return new NoteModel
            {
                PatientId = 1,
                Commentary = commentary
            };
        }

        public static NoteModelForUpdate NewValidNoteModelForUpdate(string commentary)
        {
            return new NoteModelForUpdate
            {
                Commentary = commentary
            };
        }
    }
}