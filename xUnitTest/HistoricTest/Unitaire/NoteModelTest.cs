using Historic.Engine.Models;
using System.ComponentModel.DataAnnotations;

namespace HistoricTest.Unitaire
{
    public class NoteModelTest
    {
        private int PatientIdOk = 4;
        private string CommentaryOk = "Le patient signale des vertiges en se levant le matin.";

        private List<string> TryValidateNote(NoteModel model)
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
        public void Note_with_AllEmpty()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = null,
                Commentary = ""
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.Contains("PatientId", result);
            Assert.Contains("Commentary", result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void Note_with_AllValid()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = PatientIdOk,
                Commentary = CommentaryOk
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.DoesNotContain("PatientId", result);
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void Note_with_PatientIdEmpty()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = null,
                Commentary = CommentaryOk
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.Contains("PatientId", result);
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Note_with_PatientIdZero()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = 0,
                Commentary = CommentaryOk
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.Contains("PatientId", result);
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Note_with_CommentaryEmpty()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = PatientIdOk,
                Commentary = ""
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.DoesNotContain("PatientId", result);
            Assert.Contains("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Note_with_CommentaryTooLong()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = PatientIdOk,
                Commentary = new string('a', 5001)
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.DoesNotContain("PatientId", result);
            Assert.Contains("Commentary", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void Note_with_CommentaryAtMaxLength()
        {
            // ARRANGE
            NoteModel model = new NoteModel
            {
                PatientId = PatientIdOk,
                Commentary = new string('a', 5000)
            };

            // ACT
            List<string> result = TryValidateNote(model);

            // ASSERT
            Assert.DoesNotContain("Commentary", result);
            Assert.Equal(0, result?.Count);
        }
    }
}