using Historic.Engine.Models;
using System.ComponentModel.DataAnnotations;

namespace HistoricTest.Unitaire
{
    public class NoteModelForUpdateTest
    {
        private string CommentaryOk = "Cholestérol légèrement élevé lors du dernier bilan.";

        private List<string> TryValidateNoteForUpdate(NoteModelForUpdate model)
        {
            ValidationContext context = new ValidationContext(model);
            List<ValidationResult> result = new List<ValidationResult>();
            Validator.TryValidateObject(model, context, result, true);

            List<string> memberNames = new List<string>();
            foreach (ValidationResult error in result)
            {
                foreach (string memberName in error.MemberNames)
                {
                    memberNames.Add(memberName);
                }
            }
            return memberNames;
        }

        [Fact]
        public void NoteForUpdate_with_Valid()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = CommentaryOk
            };

            // ACT
            List<string> result = TryValidateNoteForUpdate(model);

            // ASSERT
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void NoteForUpdate_with_CommentaryEmpty()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = ""
            };

            // ACT
            List<string> result = TryValidateNoteForUpdate(model);

            // ASSERT
            Assert.Contains("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void NoteForUpdate_with_CommentaryTooLong()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = new string('a', 5001)
            };

            // ACT
            List<string> result = TryValidateNoteForUpdate(model);

            // ASSERT
            Assert.Contains("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void NoteForUpdate_with_CommentaryAtMaxLength()
        {
            // ARRANGE
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = new string('a', 5000)
            };

            // ACT
            List<string> result = TryValidateNoteForUpdate(model);

            // ASSERT
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(0, result?.Count);
        }
    }
}