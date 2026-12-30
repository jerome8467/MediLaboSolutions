using Microsoft.EntityFrameworkCore;
using Patients.Database.Context;
using Patients.Database.Entity;
using Patients.Database.Repository;
using Patients.Database.Repository.Interface;
using Patients.Engine.Dto;
using Patients.Engine.Models;
using Patients.Engine.Service;
using Patients.Engine.Service.Interface;
using Patients.Engine.Service.Result;
using Patients.Ressource;


namespace PatientsTest.Unitaire
{
    public class PatientServiceTest : IDisposable
    {
        private readonly IPatientService _patientService;
        private readonly IPatientRepository _repository;
        private readonly DatabaseContext _dbContext;
        private readonly ITestOutputHelper _output;

        public PatientServiceTest(ITestOutputHelper output)
        {

            _output = output;

            DbContextOptions<DatabaseContext> options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

            _dbContext = new DatabaseContext(options);
            _dbContext.Database.OpenConnection();
            _dbContext.Database.EnsureCreated();

            /*
            ///// COPY SEED DATA PATIENT /////
            { Id = 1, FirstName = "Camille", LastName = "Laurent", Birthday = new DateOnly(1992, 4, 15), Gender = Genders.Female, Street = "12 Rue des Lilas", PostalCode = "75011", City = "Paris", PhoneNumber = "+33 6 12 34 56 78" },
            { Id = 2, FirstName = "Lucas", LastName = "Moreau", Birthday = new DateOnly(1985, 11, 3), Gender = Genders.Male, Street = "48 Avenue Victor Hugo", PostalCode = "69003", City = "Lyon", PhoneNumber = "+33 6 23 45 67 89" },
            { Id = 3, FirstName = "Inès", LastName = "Benali", Birthday = new DateOnly(2001, 7, 22), Gender = Genders.Female, Street = "5 Impasse du Moulin", PostalCode = "31000", City = "Toulouse", PhoneNumber = "+33 7 34 56 78 90" },
            { Id = 4, FirstName = "Thomas", LastName = "Bernard", Birthday = new DateOnly(1954, 2, 9), Gender = Genders.Male, Street = "91 Boulevard de la Mer", PostalCode = "06000", City = "Nice", PhoneNumber = "+33 4 93 11 22 33" },
            { Id = 5, FirstName = "Chloé", LastName = "Rousseau", Birthday = new DateOnly(2018, 9, 30), Gender = Genders.Female, Street = "24 Rue Gambetta", PostalCode = "33000", City = "Bordeaux", PhoneNumber = null },
            { Id = 6, FirstName = "Nathan", LastName = "Petit", Birthday = new DateOnly(1997, 1, 18), Gender = Genders.Male, Street = null, PostalCode = null, City = null, PhoneNumber = "+33 6 45 67 89 01" },
            { Id = 7, FirstName = "Sofia", LastName = "Martinez", Birthday = new DateOnly(1978, 6, 12), Gender = Genders.Female, Street = "17 Rue du Port", PostalCode = "44000", City = "Nantes", PhoneNumber = "+33 6 56 78 90 12" },
            { Id = 8, FirstName = "Hugo", LastName = "Lefèvre", Birthday = new DateOnly(2023, 12, 5), Gender = Genders.Male, Street = "8 Allée des Cerisiers", PostalCode = "67000", City = "Strasbourg", PhoneNumber = null },
            { Id = 9, FirstName = "Élodie", LastName = "Simon", Birthday = new DateOnly(1966, 8, 27), Gender = Genders.Female, Street = "63 Rue Nationale", PostalCode = "59000", City = "Lille", PhoneNumber = "+33 3 20 44 55 66" },
            { Id = 10, FirstName = "Arthur", LastName = "Michel", Birthday = new DateOnly(1990, 3, 14), Gender = Genders.Male, Street = "102 Rue de la République", PostalCode = "13001", City = "Marseille", PhoneNumber = "+33 7 67 89 01 23" },
            { Id = 11, FirstName = "Manon", LastName = "Garcia", Birthday = new DateOnly(2005, 10, 8), Gender = Genders.Female, Street = null, PostalCode = null, City = null, PhoneNumber = null },
            { Id = 12, FirstName = "Maxime", LastName = "David", Birthday = new DateOnly(1948, 5, 21), Gender = Genders.Male, Street = "3 Place Bellecour", PostalCode = "69002", City = "Lyon", PhoneNumber = "+33 6 78 90 12 34" },
            { Id = 13, FirstName = "Léa", LastName = "Bertrand", Birthday = new DateOnly(1995, 12, 19), Gender = Genders.Female, Street = "76 Rue Sainte-Catherine", PostalCode = "33000", City = "Bordeaux", PhoneNumber = "+33 6 89 01 23 45" },
            { Id = 14, FirstName = "Gabriel", LastName = "Robert", Birthday = new DateOnly(1981, 7, 2), Gender = Genders.Male, Street = "19 Chemin des Vignes", PostalCode = "21000", City = "Dijon", PhoneNumber = "+33 6 90 12 34 56" },
            { Id = 15, FirstName = "Amélie", LastName = "Richard", Birthday = new DateOnly(2012, 3, 25), Gender = Genders.Female, Street = "41 Rue de la Gare", PostalCode = "35000", City = "Rennes", PhoneNumber = "+33 2 99 77 88 99" },
            { Id = 16, FirstName = "Enzo", LastName = "Durand", Birthday = new DateOnly(1999, 9, 11), Gender = Genders.Male, Street = "55 Rue Voltaire", PostalCode = "34000", City = "Montpellier", PhoneNumber = "+33 7 11 22 33 44" },
            { Id = 17, FirstName = "Claire", LastName = "Dubois", Birthday = new DateOnly(1960, 1, 29), Gender = Genders.Female, Street = "14 Boulevard Jean Jaurès", PostalCode = "37000", City = "Tours", PhoneNumber = "+33 6 22 33 44 55" },
            { Id = 18, FirstName = "Noah", LastName = "Lambert", Birthday = new DateOnly(2008, 6, 16), Gender = Genders.Male, Street = "29 Rue de l'Horloge", PostalCode = "76000", City = "Rouen", PhoneNumber = "+33 6 33 44 55 66" },
            { Id = 19, FirstName = "Sarah", LastName = "Fontaine", Birthday = new DateOnly(1988, 10, 4), Gender = Genders.Female, Street = "84 Avenue de la Paix", PostalCode = "57000", City = "Metz", PhoneNumber = "+33 6 44 55 66 77" },
            { Id = 20, FirstName = "Louis", LastName = "Chevalier", Birthday = new DateOnly(1973, 4, 26), Gender = Genders.Male, Street = "11 Rue des Martyrs", PostalCode = "75009", City = "Paris", PhoneNumber = "+33 6 55 66 77 88" });*/

            _repository = new PatientRepository(_dbContext);
            _patientService = new PatientService(_repository);
        }

        public void Dispose()
        {
            _dbContext.Database.CloseConnection();
            _dbContext.Dispose();
        }

        [Fact]
        public async Task Service_GetAllPatients()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel();

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            Assert.Equal(20, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetPatientById()
        {
            // ACT 
            ServiceResult<PatientDto> patientDto = await _patientService.GetPatientById(3);

            // ASSERT
            _output.WriteLine($"{patientDto.Data?.Id} - {patientDto.Data?.FirstName} - {patientDto.Data?.LastName} - {patientDto.Data?.Birthday} - {patientDto.Data?.Gender.GenderTitle}");
            Assert.Equal(3, patientDto.Data?.Id);
            Assert.Equal("Inès", patientDto.Data?.FirstName);
            Assert.Equal("Benali", patientDto.Data?.LastName);
            Assert.Equal(new DateOnly(2001, 7, 22), patientDto.Data?.Birthday);
            Assert.Equal(Genders.Female, patientDto.Data?.Gender.GenderValue);
        }

        [Fact]
        public async Task Service_AddPatient()
        {
            // ARRANGE
            PatientModel patientModel = new PatientModel { FirstName = "Élodie", LastName = "Marchand", Birthday = new DateOnly(1992, 6, 18), Gender = Genders.Female };
            PatientsFiltreModel filtreModel = new PatientsFiltreModel();

            // ACT
            ServiceResult<PatientDto> newPatient = await _patientService.AddPatient(patientModel);
            int newId = newPatient.Data!.Id;
            ServiceResult<PatientDto> findPatient = await _patientService.GetPatientById(newId);
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(filtreModel);

            // ASSERT
            _output.WriteLine($"{findPatient.Data?.Id} - {findPatient.Data?.FirstName} - {findPatient.Data?.LastName} - {findPatient.Data?.Birthday} - {findPatient.Data?.Gender.GenderTitle}");
            Assert.Equal(21, patientDtos.Data?.Count());
            Assert.Equal(21, findPatient.Data?.Id);
            Assert.Equal("Élodie", findPatient.Data?.FirstName);
            Assert.Equal("Marchand", findPatient.Data?.LastName);
            Assert.Equal(new DateOnly(1992, 6, 18), findPatient.Data?.Birthday);
            Assert.Equal(Genders.Female, findPatient.Data?.Gender.GenderValue);

        }

        [Fact]
        public async Task Service_UpdatePatient()
        {
            // ARRANGE
            PatientModel patientModel = new PatientModel { FirstName = "CamilleTest", LastName = "LaurentTest", Birthday = new DateOnly(1995, 8, 20), Gender = Genders.Male };
            PatientsFiltreModel filtreModel = new PatientsFiltreModel();

            // ACT
            await _patientService.UpdatePatient(patientModel, 1);
            ServiceResult<PatientDto> patientDto = await _patientService.GetPatientById(1);
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(filtreModel);

            // ASSERT
            _output.WriteLine($"{patientDto.Data?.Id} - {patientDto.Data?.FirstName} - {patientDto.Data?.LastName} - {patientDto.Data?.Birthday} - {patientDto.Data?.Gender.GenderTitle}");
            Assert.Equal(20, patientDtos.Data?.Count());
            Assert.Equal(1, patientDto.Data?.Id);
            Assert.Equal("CamilleTest", patientDto.Data?.FirstName);
            Assert.Equal("LaurentTest", patientDto.Data?.LastName);
            Assert.Equal(new DateOnly(1995, 8, 20), patientDto.Data?.Birthday);
            Assert.Equal(Genders.Male, patientDto.Data?.Gender.GenderValue);
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByFirstName()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { FirstName = "Ma" };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
                Assert.Contains("Ma", patient.FirstName);
            }
            Assert.Equal(2, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByLastName()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { LastName = "Ber" };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
                Assert.Contains("Ber", patient.LastName);
            }
            Assert.Equal(2, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByGender()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { Gender = Genders.Female };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
                Assert.Equal(Genders.Female, patient.Gender.GenderValue);
            }
            Assert.Equal(10, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByCity()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { City = "Lyon" };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
                Assert.Equal("Lyon", patient.City);
            }
            Assert.Equal(2, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByPhoneNumber()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { PhoneNumber = "+33 7" };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.PhoneNumber}");
                Assert.Contains("+33 7", patient.PhoneNumber);
            }
            Assert.Equal(3, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByBirthday()
        {
            // ARRANGE
            DateOnly birthdayMin = new DateOnly(2000, 1, 1);
            PatientsFiltreModel model = new PatientsFiltreModel { Birthday = birthdayMin };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday}");
                Assert.True(patient.Birthday >= birthdayMin);
            }
            Assert.Equal(6, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_FilterByGenderAndBirthday()
        {
            // ARRANGE
            DateOnly birthdayMin = new DateOnly(2000, 1, 1);
            PatientsFiltreModel model = new PatientsFiltreModel { Gender = Genders.Female, Birthday = birthdayMin };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName} - {patient.Birthday} - {patient.Gender.GenderTitle}");
                Assert.Equal(Genders.Female, patient.Gender.GenderValue);
                Assert.True(patient.Birthday >= birthdayMin);
            }
            Assert.Equal(4, patientDtos.Data?.Count());
        }

        [Fact]
        public async Task Service_GetAllPatients_Pagination()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { PageSize = 5, Page = 2 };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            foreach (PatientDto patient in patientDtos.Data!)
            {
                _output.WriteLine($"{patient.Id} - {patient.FirstName} - {patient.LastName}");
            }
            Assert.Equal(5, patientDtos.Data?.Count());
            Assert.Equal(4, patientDtos.TotalPages);
            Assert.Equal("Dubois", patientDtos.Data?.First().LastName);
        }

        [Fact]
        public async Task Service_GetAllPatients_PageTooHigh()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { PageSize = 5, Page = 5 };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            Assert.Null(patientDtos.Data);
            Assert.Equal(1, patientDtos?.Errors.Count);
            Assert.Equal(PatientRessource.PaginationTooHigh, patientDtos?.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task Service_GetAllPatients_NoResult()
        {
            // ARRANGE
            PatientsFiltreModel model = new PatientsFiltreModel { LastName = "Zzz" };

            // ACT
            ServiceListResult<IEnumerable<PatientDto>> patientDtos = await _patientService.GetAllPatients(model);

            // ASSERT
            Assert.Null(patientDtos.Data);
            Assert.Equal(1, patientDtos?.Errors.Count);
            Assert.Equal(PatientRessource.PatientNotFound, patientDtos?.Errors[0].ErrorMessage);
        }
    }
}
