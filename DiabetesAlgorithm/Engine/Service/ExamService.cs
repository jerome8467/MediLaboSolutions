using DiabetesAlgorithm.Engine.Dto;
using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Engine.Models;
using DiabetesAlgorithm.Engine.Service.Interface;
using DiabetesAlgorithm.Engine.Service.Result;
using DiabetesAlgorithm.Ressource;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace DiabetesAlgorithm.Engine.Service
{
    public class ExamService : IExamService
    {

        private readonly string cultureInfo = "fr-FR";

        public ServiceResult<ExamResultDto> RiskCalculation(ExamRequestModel model)
        {
            ServiceResult<ExamResultDto> result = new ServiceResult<ExamResultDto>();

            ValidationContext context = new ValidationContext(model);
            if (!Validator.TryValidateObject(model, context, result.Errors, true))
                return result;

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly birthday = model.Birthday!.Value;

            int age = today.Year - birthday.Year;
            if (birthday > today.AddYears(-age))
            {
                age--;
            }

            int countTrigger = CountTrigger(model.CommentaryList.ToList());
            DangerLevel level = CalculateDanger(countTrigger, age, model.Gender!.Value);

            result.Data = MappingResultForDto(level);

            return result;
        }

        ///////////////////// PRIVATE LIST & FUNCTION /////////////////////
        private readonly List<string> triggersList = new List<string>
        {
            TriggerRessource.Hemoglobin,
            TriggerRessource.Microalbumin,
            TriggerRessource.Height,
            TriggerRessource.Weight,
            TriggerRessource.SmokerMale,
            TriggerRessource.SmokerFemale,
            TriggerRessource.Abnormal,
            TriggerRessource.Cholesterol,
            TriggerRessource.Dizziness,
            TriggerRessource.Relapse,
            TriggerRessource.Reaction,
            TriggerRessource.Antibodies
        };

        private int CountTrigger (List<string> commentaryList)
        {
            char[] ponctuations = new char[] { '.', ',', ';', ':', '!', '?', '\'', '(', ')', '\r', '\n' };
            List<string> redefinedNotes = new List<string>();

            foreach (string commentary in commentaryList)
            {
                string note = commentary;

                foreach (char signe in ponctuations)
                {
                    note = note.Replace(signe, ' ');
                }

                redefinedNotes.Add(" " + note + " ");
            }

            CompareInfo comparateur = new CultureInfo(cultureInfo).CompareInfo;
            int triggerCount = 0;

            foreach (string trigger in triggersList)
            {
                string motRecherche = " " + trigger + " ";

                foreach (string note in redefinedNotes)
                {
                    if (comparateur.IndexOf(note, motRecherche, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
                    {
                        triggerCount++;
                        break;
                    }
                }
            }

            return triggerCount;

        }

        private DangerLevel CalculateDanger (int trigger, int age, Genders gender)
        {
            //Male under 30 years of age
            if (gender == Genders.Male && age < 30 && trigger <= 2)
                return DangerLevel.None;
            else if (gender == Genders.Male && age < 30 && (trigger == 3 || trigger == 4))
                return DangerLevel.InDanger;
            else if (gender == Genders.Male && age < 30 && trigger >= 5)
                return DangerLevel.EarlyOnset;

            //Female under 30 years of age
            else if (gender == Genders.Female && age < 30 && trigger <= 3)
                return DangerLevel.None;
            else if (gender == Genders.Female && age < 30 && (trigger >=4 && trigger <= 6))
                return DangerLevel.InDanger;
            else if (gender == Genders.Female && age < 30 && trigger >= 7)
                return DangerLevel.EarlyOnset;

            //Female or Male aged 30 or older
            else if (age >= 30 && trigger <= 1)
                return DangerLevel.None;
            else if (age >= 30 && (trigger >= 2 && trigger <= 5))
                return DangerLevel.Borderline;
            else if (age >= 30 && (trigger == 6 || trigger == 7))
                return DangerLevel.InDanger;
            else if (age >= 30 && trigger >= 8)
                return DangerLevel.EarlyOnset;

            else return DangerLevel.None;
        }

        private ExamResultDto MappingResultForDto(DangerLevel dangerLevel)
        {
            ExamResultDto examResultDto = new ExamResultDto {DangerLevelValue = dangerLevel };

            switch (dangerLevel)
            {
                case DangerLevel.EarlyOnset:
                    examResultDto.DangerLevelTitle = DiabeteRessource.EarlyOnset;
                    break;
                case DangerLevel.InDanger:
                    examResultDto.DangerLevelTitle = DiabeteRessource.InDanger;
                    break;
                case DangerLevel.Borderline:
                    examResultDto.DangerLevelTitle = DiabeteRessource.Borderline;
                    break;
                default:
                    examResultDto.DangerLevelTitle = DiabeteRessource.None;
                    break;
            }

            return examResultDto;
        }

    }
}
