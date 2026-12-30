using Patients.Database.Entity;
using Patients.Database.Repository;
using Patients.Database.Repository.Interface;
using Patients.Engine.Dto;
using Patients.Engine.Models;
using Patients.Engine.Service.Interface;
using Patients.Engine.Service.Result;
using Patients.Ressource;
using System.ComponentModel.DataAnnotations;

namespace Patients.Engine.Service
{
    public class PatientService:IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        /// <summary>
        /// Validates the filter, counts the matching patients and calculates the total number of pages.
        /// If the requested page exists, returns the patients of this page, sorted by last name.
        /// </summary>
        /// <param name="filtre">The search criteria, the page number (starts at 1) and the page size.</param>
        /// <returns>The patients of the page and the totals, or the errors.</returns>
        public async Task<ServiceListResult<IEnumerable<PatientDto>>> GetAllPatients(PatientsFiltreModel filtre)
        {
            ServiceListResult<IEnumerable<PatientDto>> result = new ServiceListResult<IEnumerable<PatientDto>>();
            ValidationContext context = new ValidationContext(filtre);
            if (!Validator.TryValidateObject(filtre, context, result.Errors, true))
                return result;

            PatientsFiltre patientsFiltre = MappingFiltreModelForFiltreDatabase(filtre);

            int countPatient = await _patientRepository.CountAllPatients(patientsFiltre);

            int pageSize = filtre.PageSize;
            int totalPages = (int)Math.Ceiling((double)countPatient / pageSize);

            if(totalPages < filtre.Page)
            {
                if (countPatient == 0)
                {
                    result.Errors.Add(new ValidationResult(PatientRessource.PatientNotFound));
                }
                else
                {
                    result.Errors.Add(new ValidationResult(PatientRessource.PaginationTooHigh));
                }

                return result;
            }    

            IEnumerable<Patient> patients = await _patientRepository.GetAllPatients(patientsFiltre, pageSize, filtre.Page-1);
            List<PatientDto> patientsDtos = new List<PatientDto>();
            foreach (Patient patient in patients)
            {
                patientsDtos.Add(MappingDatabaseForDto(patient));
            }
            result.Data = patientsDtos;
            result.TotalPages = totalPages;
            result.TotalCount = countPatient;
            return result;
        }

        /// <summary>
        /// Gets one patient by its id.
        /// </summary>
        /// <param name="id">The id of the patient.</param>
        /// <returns>The patient, or the PatientNotFound error.</returns>
        public async Task<ServiceResult<PatientDto>> GetPatientById(int id)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();

            Patient? findPatient = await _patientRepository.GetPatientById(id);
            if (findPatient == null)
            {
                result.Errors.Add(new ValidationResult(PatientRessource.PatientNotFound));
                return result;
            }
            result.Data = MappingDatabaseForDto(findPatient);
            return result;
            
        }

        /// <summary>
        /// Validates the patient model, then creates the patient in the database.
        /// </summary>
        /// <param name="patientModel">The patient information to create.</param>
        /// <returns>The created patient with its new id, or the validation errors.</returns>
        public async Task<ServiceResult<PatientDto>> AddPatient(PatientModel patientModel)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();
            ValidationContext context = new ValidationContext(patientModel);
            if (!Validator.TryValidateObject(patientModel, context, result.Errors, true))
                return result;

            Patient patient = MappingModelForDatabase(patientModel, new Patient());

            await _patientRepository.AddPatient(patient);

            result.Data = MappingDatabaseForDto(patient);
            return result;
        }

        /// <summary>
        /// Validates the patient model, checks that the patient exists, then updates it in the database.
        /// </summary>
        /// <param name="patientModel">The new patient information.</param>
        /// <param name="id">The id of the patient to update.</param>
        /// <returns>The updated patient, or the errors (validation or PatientNotFound).</returns>
        public async Task<ServiceResult<PatientDto>> UpdatePatient(PatientModel patientModel, int id)
        {
            ServiceResult<PatientDto> result = new ServiceResult<PatientDto>();
            ValidationContext context = new ValidationContext(patientModel);
            if (!Validator.TryValidateObject(patientModel, context, result.Errors, true))
                return result;

            Patient? findPatient = await _patientRepository.GetPatientById(id);
            if(findPatient == null)
            {
                result.Errors.Add(new ValidationResult(PatientRessource.PatientNotFound));
                return result;
            }

            findPatient = MappingModelForDatabase(patientModel, findPatient);
            await _patientRepository.UpdatePatient(findPatient);

            result.Data = MappingDatabaseForDto(findPatient);
            return result;
        }


        ///////////////////// PRIVATE FUNCTION /////////////////////

        private Patient MappingModelForDatabase(PatientModel patientModel, Patient patient)
        {
            patient.FirstName = patientModel.FirstName;
            patient.LastName = patientModel.LastName;
            patient.Birthday = patientModel.Birthday!.Value;
            patient.Gender = patientModel.Gender!.Value;
            patient.Street = patientModel.Street;
            patient.PostalCode = patientModel.PostalCode;
            patient.City = patientModel.City;
            patient.PhoneNumber = patientModel.PhoneNumber;

            return patient;
        }

        private PatientDto MappingDatabaseForDto(Patient patient)
        {
            return new PatientDto
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Birthday = patient.Birthday,
                Gender = new PatientDto.GenderDetails
                {
                    GenderValue = patient.Gender,
                    GenderTitle = MakeTitleGender(patient.Gender)
                },
                Street = patient.Street,
                PostalCode = patient.PostalCode,
                City = patient.City,
                PhoneNumber = patient.PhoneNumber
            };
        }

        private PatientsFiltre MappingFiltreModelForFiltreDatabase(PatientsFiltreModel filtre)
        {
            PatientsFiltre patientsFiltre = new PatientsFiltre();
            patientsFiltre.FirstName = filtre.FirstName;
            patientsFiltre.LastName = filtre.LastName;
            patientsFiltre.Birthday = filtre.Birthday;
            patientsFiltre.Gender = filtre.Gender;
            patientsFiltre.Street = filtre.Street;
            patientsFiltre.PostalCode = filtre.PostalCode;
            patientsFiltre.City = filtre.City;
            patientsFiltre.PhoneNumber = filtre.PhoneNumber;
            return patientsFiltre;
        }

        private string MakeTitleGender(Genders genders)
        {
            string result;
            switch (genders)
            {
                case Genders.Female:
                    result = PatientRessource.Female;
                    break;
                case Genders.Male:
                    result = PatientRessource.Male;
                    break;

                default:
                    result = PatientRessource.Male;
                    break;
            }

            return result;
        }

    }
}
