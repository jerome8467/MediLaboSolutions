using DiabetesAlgorithm.Engine.Enums;
using DiabetesAlgorithm.Engine.Models;

namespace DiabetesAlgorithmTest.FalseData
{
    public static class ExamRequestFalseData
    {
        public static List<ExamRequestModel> CreateExamRequestList()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            List<ExamRequestModel> examRequestList = new List<ExamRequestModel>
            {
                // [0] Male, 25 years old, 3 triggers (Fumeur, Poids, Cholestérol) -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-25),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur depuis dix ans.",
                        "Prise de poids importante cette année.",
                        "Cholestérol élevé au dernier bilan."
                    }
                },

                // [1] Female, 45 years old, 2 triggers (Vertiges, Anormal) -> Borderline
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-45),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente signale des vertiges le matin.",
                        "Résultat anormal du bilan sanguin."
                    }
                },

                // [2] Male, 22 years old, 1 trigger (Fumeur written twice, counted once) -> None
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-22),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur occasionnel.",
                        "Toujours fumeur, il souhaite arrêter."
                    }
                },

                // [3] Male, 28 years old, 5 triggers (Fumeur, Poids, Taille, Cholestérol, Anticorps) -> EarlyOnset
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-28),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur.",
                        "Prise de poids et tour de taille en hausse.",
                        "Cholestérol élevé.",
                        "Présence d'anticorps détectée."
                    }
                },

                // [4] Female, 24 years old, 3 triggers (Fumeuse, Vertiges, Poids) -> None
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-24),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente est fumeuse.",
                        "Elle signale des vertiges.",
                        "Légère prise de poids."
                    }
                },

                // [5] Female, 27 years old, 5 triggers (Fumeuse, Poids, Cholestérol, Microalbumine, Anormal) -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-27),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente est fumeuse.",
                        "Poids en hausse et cholestérol élevé.",
                        "Microalbumine au dessus des valeurs de référence.",
                        "Résultat anormal."
                    }
                },

                // [6] Female, 19 years old, 7 triggers (Fumeuse, Poids, Taille, Cholestérol, Vertiges, Rechute, Anticorps) -> EarlyOnset
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-19),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente est fumeuse.",
                        "Poids et taille hors des normes.",
                        "Cholestérol élevé, vertiges fréquents.",
                        "Rechute après le dernier traitement.",
                        "Présence d'anticorps."
                    }
                },

                // [7] Male, exactly 30 years old today, 3 triggers (Fumeur, Poids, Cholestérol) -> Borderline
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-30),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur.",
                        "Prise de poids.",
                        "Cholestérol légèrement élevé."
                    }
                },

                // [8] Female, 52 years old, 6 triggers, written without accents and in capitals -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-52),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "Analyse de l'hemoglobine a1c demandée.",
                        "MICROALBUMINE ET CHOLESTEROL EN HAUSSE.",
                        "Prise de poids.",
                        "Réaction cutanée au traitement.",
                        "Résultat anormal."
                    }
                },

                // [9] Male, 67 years old, 8 triggers (Fumeur, Hémoglobine A1C, Microalbumine, Taille, Poids, Cholestérol, Vertiges, Anticorps) -> EarlyOnset
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-67),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur.",
                        "Hémoglobine A1C et microalbumine élevées.",
                        "Tour de taille et poids en hausse.",
                        "Cholestérol élevé, vertiges fréquents.",
                        "Présence d'anticorps."
                    }
                },

                // [10] Female, 40 years old, no commentary, 0 trigger -> None
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-40),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>()
                },

                // [11] Male, 26 years old, 2 triggers (Fumeur, Vertiges) -> None
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-26),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur.",
                        "Il signale des vertiges passagers."
                    }
                },

                // [12] Male, 23 years old, 4 triggers (Fumeur, Poids, Taille, Anormal) -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-23),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Le patient est fumeur.",
                        "Poids et tour de taille en hausse.",
                        "Résultat anormal du bilan."
                    }
                },

                // [13] Female, 21 years old, 4 triggers (Fumeuse, Poids, Cholestérol, Vertiges) -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-21),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente est fumeuse.",
                        "Prise de poids récente.",
                        "Cholestérol élevé et vertiges."
                    }
                },

                // [14] Female, 29 years old, 6 triggers (Fumeuse, Poids, Taille, Cholestérol, Microalbumine, Rechute) -> InDanger
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-29),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "La patiente est fumeuse.",
                        "Poids et taille hors des normes.",
                        "Cholestérol élevé.",
                        "Microalbumine détectée.",
                        "Rechute après le traitement."
                    }
                },

                // [15] Male, 35 years old, 1 trigger (Cholestérol) -> None
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-35),
                    Gender = Genders.Male,
                    CommentaryList = new List<string>
                    {
                        "Cholestérol légèrement élevé.",
                        "Consultation de routine sans autre remarque."
                    }
                },

                // [16] Female, 60 years old, 5 triggers (Hémoglobine A1C, Poids, Cholestérol, Vertiges, Anormal) -> Borderline
                new ExamRequestModel
                {
                    Birthday = today.AddYears(-60),
                    Gender = Genders.Female,
                    CommentaryList = new List<string>
                    {
                        "Hémoglobine A1C au dessus des valeurs.",
                        "Prise de poids.",
                        "Cholestérol élevé.",
                        "Vertiges le matin.",
                        "Résultat anormal."
                    }
                }
            };

            return examRequestList;
        }
    }
}