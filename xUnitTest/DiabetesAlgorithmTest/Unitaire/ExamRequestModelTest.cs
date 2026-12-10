using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Engine.Models;
using System.ComponentModel.DataAnnotations;

namespace DiabetesAlgorithmTest.Unitaire
{
    public class ExamRequestModelTest
    {

        private DateOnly BirthdayOk = new DateOnly(1992, 4, 15);
        private Genders GenderOk = Genders.Male;
        private IEnumerable<string> CommentaryListOk { get; set; } = new List<string>();

        private List<string> TryValidateExamRequest(ExamRequestModel model)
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
        public void ExamRequest_with_AllEmpty()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = null,
                Gender = null,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.Contains("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void ExamRequest_with_AllValid()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = BirthdayOk,
                Gender = GenderOk,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void ExamRequest_with_BirthdayEmpty()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = null,
                Gender = GenderOk,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.Contains("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void ExamRequest_with_BirthdayInFuture()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = DateOnly.FromDateTime(DateTime.Today).AddDays(1),
                Gender = GenderOk,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.Contains("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void ExamRequest_with_BirthdayIsNow()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = DateOnly.FromDateTime(DateTime.Today),
                Gender = GenderOk,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.DoesNotContain("Birthday", result);
            Assert.DoesNotContain("Gender", result);
            Assert.Equal(0, result?.Count);
        }

        [Fact]
        public void ExamRequest_with_GenderEmpty()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = BirthdayOk,
                Gender = null,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.DoesNotContain("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.Equal(1, result?.Count);
        }

        [Fact]
        public void ExamRequest_with_GenderNotValid()
        {
            // ARRANGE
            ExamRequestModel model = new ExamRequestModel
            {
                Birthday = BirthdayOk,
                Gender = (Genders)5,
                CommentaryList = CommentaryListOk,
            };

            // ACT
            List<string> result = TryValidateExamRequest(model);

            // ASSERT
            Assert.DoesNotContain("Birthday", result);
            Assert.Contains("Gender", result);
            Assert.Equal(1, result?.Count);
        }
    }
}
