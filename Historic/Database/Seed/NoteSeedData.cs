using Historic.Database.Context;
using Historic.Database.Entity;

namespace Historic.Database.Seed
{

    public class NoteSeedData
    {

        /// <summary>
        /// Adds the demonstration notes of the 20 patients if the collection is empty. Called at startup in Program.cs.
        /// IMPORTANT! Demonstration data only: to remove or disable in production.
        /// </summary>
        /// <param name="serviceProvider">The services of the application, used to create a scope and get the DatabaseContext.</param>
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using IServiceScope scope = serviceProvider.CreateScope();
            using DatabaseContext context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            if (context.Notes.Any())
                return;

            // PATIENT 1 - Camille Laurent (F, 34 ans) - Borderline
            context.Notes.Add(new Note { PatientId = 1, CreationDate = new DateTime(2023, 2, 10, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente déclare se sentir en forme. Elle souhaite perdre du poids avant l'été." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 1, CreationDate = new DateTime(2024, 6, 18, 0, 0, 0, DateTimeKind.Utc), Commentary = "Bilan sanguin : cholestérol légèrement élevé. Conseils alimentaires donnés." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 1, CreationDate = new DateTime(2025, 11, 5, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente signale des vertiges en se levant le matin." });
            await context.SaveChangesAsync();

            // PATIENT 2 - Lucas Moreau (M, 41 ans) - None
            context.Notes.Add(new Note { PatientId = 2, CreationDate = new DateTime(2022, 3, 14, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur depuis quinze ans et envisage d'arrêter." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 2, CreationDate = new DateTime(2024, 9, 2, 0, 0, 0, DateTimeKind.Utc), Commentary = "Consultation de routine. Tension normale, aucun symptôme particulier." });
            await context.SaveChangesAsync();

            // PATIENT 3 - Inès Benali (F, 25 ans) - InDanger
            context.Notes.Add(new Note { PatientId = 3, CreationDate = new DateTime(2023, 1, 20, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente est fumeuse occasionnelle. Elle se plaint de vertiges fréquents." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 3, CreationDate = new DateTime(2024, 4, 11, 0, 0, 0, DateTimeKind.Utc), Commentary = "Prise de poids de six kilos en un an. Analyse demandée pour l'hémoglobine A1C." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 3, CreationDate = new DateTime(2025, 7, 8, 0, 0, 0, DateTimeKind.Utc), Commentary = "Résultat de la microalbumine au dessus des valeurs de référence." });
            await context.SaveChangesAsync();

            // PATIENT 4 - Thomas Bernard (M, 72 ans) - EarlyOnset
            context.Notes.Add(new Note { PatientId = 4, CreationDate = new DateTime(2019, 5, 6, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur. Son poids a augmenté et son tour de taille dépasse les recommandations." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 4, CreationDate = new DateTime(2021, 10, 14, 0, 0, 0, DateTimeKind.Utc), Commentary = "Taux d'hémoglobine A1C élevé. Cholestérol au dessus de la normale." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 4, CreationDate = new DateTime(2023, 3, 27, 0, 0, 0, DateTimeKind.Utc), Commentary = "Microalbumine détectée dans les urines. Résultat anormal confirmé par un second test." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 4, CreationDate = new DateTime(2025, 8, 19, 0, 0, 0, DateTimeKind.Utc), Commentary = "Rechute du tabagisme après six mois d'arrêt." });
            await context.SaveChangesAsync();

            // PATIENT 5 - Chloé Rousseau (F, 8 ans) - None
            context.Notes.Add(new Note { PatientId = 5, CreationDate = new DateTime(2024, 10, 3, 0, 0, 0, DateTimeKind.Utc), Commentary = "Visite de contrôle pédiatrique. Croissance conforme à l'âge, vaccins à jour." });
            await context.SaveChangesAsync();

            // PATIENT 6 - Nathan Petit (M, 29 ans) - None
            context.Notes.Add(new Note { PatientId = 6, CreationDate = new DateTime(2023, 6, 12, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient décrit une réaction cutanée après un traitement antibiotique." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 6, CreationDate = new DateTime(2025, 2, 25, 0, 0, 0, DateTimeKind.Utc), Commentary = "Aucune plainte. Pratique sportive régulière." });
            await context.SaveChangesAsync();

            // PATIENT 7 - Sofia Martinez (F, 48 ans) - InDanger
            context.Notes.Add(new Note { PatientId = 7, CreationDate = new DateTime(2020, 9, 15, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente est fumeuse et signale une prise de poids." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 7, CreationDate = new DateTime(2022, 12, 1, 0, 0, 0, DateTimeKind.Utc), Commentary = "Cholestérol élevé. Électrocardiogramme anormal, à surveiller." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 7, CreationDate = new DateTime(2024, 5, 22, 0, 0, 0, DateTimeKind.Utc), Commentary = "Épisodes de vertiges en fin de journée." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 7, CreationDate = new DateTime(2025, 10, 30, 0, 0, 0, DateTimeKind.Utc), Commentary = "Présence d'anticorps détectée lors du bilan." });
            await context.SaveChangesAsync();

            // PATIENT 8 - Hugo Lefèvre (M, 3 ans) - None
            context.Notes.Add(new Note { PatientId = 8, CreationDate = new DateTime(2025, 12, 10, 0, 0, 0, DateTimeKind.Utc), Commentary = "Visite des deux ans. Bon développement moteur et langage adapté." });
            await context.SaveChangesAsync();

            // PATIENT 9 - Élodie Simon (F, 60 ans) - Borderline
            context.Notes.Add(new Note { PatientId = 9, CreationDate = new DateTime(2021, 2, 8, 0, 0, 0, DateTimeKind.Utc), Commentary = "Mesures du jour : taille stable, poids en légère hausse." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 9, CreationDate = new DateTime(2023, 7, 17, 0, 0, 0, DateTimeKind.Utc), Commentary = "Hémoglobine A1C à la limite haute. Contrôle prévu dans six mois." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 9, CreationDate = new DateTime(2025, 3, 4, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente a eu une réaction au nouveau traitement, remplacé par un autre." });
            await context.SaveChangesAsync();

            // PATIENT 10 - Arthur Michel (M, 36 ans) - InDanger
            context.Notes.Add(new Note { PatientId = 10, CreationDate = new DateTime(2020, 11, 23, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur. Cholestérol supérieur aux valeurs normales." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 10, CreationDate = new DateTime(2022, 8, 9, 0, 0, 0, DateTimeKind.Utc), Commentary = "Hémoglobine A1C en hausse et prise de poids importante." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 10, CreationDate = new DateTime(2024, 1, 30, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient se plaint de vertiges. Microalbumine à contrôler." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 10, CreationDate = new DateTime(2025, 9, 16, 0, 0, 0, DateTimeKind.Utc), Commentary = "Rechute après une période de régime réussie." });
            await context.SaveChangesAsync();

            // PATIENT 11 - Manon Garcia (F, 21 ans) - EarlyOnset
            context.Notes.Add(new Note { PatientId = 11, CreationDate = new DateTime(2023, 3, 13, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente est fumeuse. Bilan sanguin anormal, cholestérol trop élevé." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 11, CreationDate = new DateTime(2024, 6, 27, 0, 0, 0, DateTimeKind.Utc), Commentary = "Taux d'hémoglobine A1C élevé pour son âge. Microalbumine présente." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 11, CreationDate = new DateTime(2025, 11, 18, 0, 0, 0, DateTimeKind.Utc), Commentary = "Prise de poids rapide. Anticorps recherchés dans le cadre du bilan." });
            await context.SaveChangesAsync();

            // PATIENT 12 - Maxime David (M, 78 ans) - EarlyOnset
            context.Notes.Add(new Note { PatientId = 12, CreationDate = new DateTime(2018, 4, 10, 0, 0, 0, DateTimeKind.Utc), Commentary = "Ancien fumeur. Tour de taille et poids au dessus des normes." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 12, CreationDate = new DateTime(2020, 6, 22, 0, 0, 0, DateTimeKind.Utc), Commentary = "Hémoglobine A1C élevée, cholestérol mal contrôlé." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 12, CreationDate = new DateTime(2022, 10, 5, 0, 0, 0, DateTimeKind.Utc), Commentary = "Microalbumine en hausse. Fond d'œil anormal." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 12, CreationDate = new DateTime(2024, 12, 12, 0, 0, 0, DateTimeKind.Utc), Commentary = "Vertiges en position debout. Réaction indésirable au traitement antihypertenseur." });
            await context.SaveChangesAsync();

            // PATIENT 13 - Léa Bertrand (F, 30 ans) - None
            context.Notes.Add(new Note { PatientId = 13, CreationDate = new DateTime(2024, 3, 19, 0, 0, 0, DateTimeKind.Utc), Commentary = "Consultation pour une angine. Traitement prescrit, aucun antécédent notable." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 13, CreationDate = new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc), Commentary = "Guérison complète. Aucune nouvelle plainte." });
            await context.SaveChangesAsync();

            // PATIENT 14 - Gabriel Robert (M, 45 ans) - Borderline
            context.Notes.Add(new Note { PatientId = 14, CreationDate = new DateTime(2022, 5, 24, 0, 0, 0, DateTimeKind.Utc), Commentary = "Cholestérol légèrement élevé lors du dernier bilan." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 14, CreationDate = new DateTime(2024, 11, 7, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient souhaite perdre du poids. Programme d'activité physique proposé." });
            await context.SaveChangesAsync();

            // PATIENT 15 - Amélie Richard (F, 14 ans) - None
            context.Notes.Add(new Note { PatientId = 15, CreationDate = new DateTime(2023, 9, 5, 0, 0, 0, DateTimeKind.Utc), Commentary = "Suivi de croissance : taille et poids dans la moyenne." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 15, CreationDate = new DateTime(2025, 4, 14, 0, 0, 0, DateTimeKind.Utc), Commentary = "Légère réaction allergique au pollen ce printemps." });
            await context.SaveChangesAsync();

            // PATIENT 16 - Enzo Durand (M, 27 ans) - InDanger
            context.Notes.Add(new Note { PatientId = 16, CreationDate = new DateTime(2023, 10, 16, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur depuis l'adolescence." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 16, CreationDate = new DateTime(2025, 6, 3, 0, 0, 0, DateTimeKind.Utc), Commentary = "Vertiges à l'effort. Électrocardiogramme anormal, examens complémentaires prévus." });
            await context.SaveChangesAsync();

            // PATIENT 17 - Claire Dubois (F, 66 ans) - Borderline
            context.Notes.Add(new Note { PatientId = 17, CreationDate = new DateTime(2019, 1, 21, 0, 0, 0, DateTimeKind.Utc), Commentary = "Cholestérol élevé, régime alimentaire conseillé." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 17, CreationDate = new DateTime(2021, 5, 11, 0, 0, 0, DateTimeKind.Utc), Commentary = "Perte de poids encourageante. Hémoglobine A1C en baisse." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 17, CreationDate = new DateTime(2023, 8, 29, 0, 0, 0, DateTimeKind.Utc), Commentary = "Rechute alimentaire après les vacances." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 17, CreationDate = new DateTime(2025, 10, 14, 0, 0, 0, DateTimeKind.Utc), Commentary = "Microalbumine dans les valeurs hautes." });
            await context.SaveChangesAsync();

            // PATIENT 18 - Noah Lambert (M, 18 ans) - EarlyOnset
            context.Notes.Add(new Note { PatientId = 18, CreationDate = new DateTime(2024, 2, 26, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur malgré son jeune âge. Prise de poids notable." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 18, CreationDate = new DateTime(2025, 5, 20, 0, 0, 0, DateTimeKind.Utc), Commentary = "Résultat anormal de l'hémoglobine A1C." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 18, CreationDate = new DateTime(2025, 11, 25, 0, 0, 0, DateTimeKind.Utc), Commentary = "Présence d'anticorps à surveiller." });
            await context.SaveChangesAsync();

            // PATIENT 19 - Sarah Fontaine (F, 38 ans) - None
            context.Notes.Add(new Note { PatientId = 19, CreationDate = new DateTime(2023, 12, 4, 0, 0, 0, DateTimeKind.Utc), Commentary = "La patiente signale des vertiges passagers liés au stress." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 19, CreationDate = new DateTime(2025, 8, 7, 0, 0, 0, DateTimeKind.Utc), Commentary = "Amélioration nette, plus aucun symptôme." });
            await context.SaveChangesAsync();

            // PATIENT 20 - Louis Chevalier (M, 53 ans) - InDanger
            context.Notes.Add(new Note { PatientId = 20, CreationDate = new DateTime(2020, 3, 9, 0, 0, 0, DateTimeKind.Utc), Commentary = "Le patient est fumeur. Tour de taille important." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 20, CreationDate = new DateTime(2022, 7, 26, 0, 0, 0, DateTimeKind.Utc), Commentary = "Prise de poids et cholestérol en hausse." });
            await context.SaveChangesAsync();
            context.Notes.Add(new Note { PatientId = 20, CreationDate = new DateTime(2024, 10, 21, 0, 0, 0, DateTimeKind.Utc), Commentary = "Microalbumine détectée. Réaction cutanée au médicament prescrit." });
            await context.SaveChangesAsync();


        }
    }
}
