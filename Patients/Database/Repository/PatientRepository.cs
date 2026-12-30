using Microsoft.EntityFrameworkCore;
using Patients.Database.Context;
using Patients.Database.Entity;
using Patients.Database.Repository.Interface;

namespace Patients.Database.Repository
{
    public class PatientRepository : IPatientRepository
    {

        private readonly DatabaseContext _DbContext;

        public PatientRepository(DatabaseContext dbContext)
        {
            _DbContext = dbContext;
        }

        /// <summary>
        /// Counts the patients that match the filter. A null criterion is not applied.
        /// </summary>
        /// <param name="filtre">The search criteria.</param>
        /// <returns>The number of matching patients.</returns>
        public async Task<int> CountAllPatients(PatientsFiltre filtre)
        {
            IQueryable<Patient> query = _DbContext.Patients;

            if (filtre.FirstName != null)
                query = query.Where(p => p.FirstName.Contains(filtre.FirstName));
            if (filtre.LastName != null)
                query = query.Where(p => p.LastName.Contains(filtre.LastName));
            if (filtre.Birthday != null)
                query = query.Where(p => p.Birthday >= filtre.Birthday);
            if (filtre.Gender != null)
                query = query.Where(p => p.Gender == filtre.Gender);
            if (filtre.Street != null)
                query = query.Where(p => p.Street!.Contains(filtre.Street));
            if (filtre.PostalCode != null)
                query = query.Where(p => p.PostalCode!.Contains(filtre.PostalCode));
            if (filtre.City != null)
                query = query.Where(p => p.City!.Contains(filtre.City));
            if (filtre.PhoneNumber != null)
                query = query.Where(p => p.PhoneNumber!.Contains(filtre.PhoneNumber));

            return await query.CountAsync();
        }

        /// <summary>
        /// Gets one page of the patients that match the filter, sorted by last name then by id.
        /// </summary>
        /// <param name="filtre">The search criteria.</param>
        /// <param name="PageSize">The number of patients per page.</param>
        /// <param name="Page">The page index, starting at 0.</param>
        /// <returns>The patients of the page.</returns>
        public async Task<IEnumerable<Patient>> GetAllPatients(PatientsFiltre filtre, int PageSize, int Page)
        {
            IQueryable<Patient> query = _DbContext.Patients
                .AsNoTracking ();

            if(filtre.FirstName != null)
                query = query.Where(p => p.FirstName.Contains(filtre.FirstName));
            if (filtre.LastName != null)
                query = query.Where(p => p.LastName.Contains(filtre.LastName));
            if(filtre.Birthday != null)
                query = query.Where(p => p.Birthday >= filtre.Birthday);
            if(filtre.Gender != null)
                query = query.Where(p => p.Gender == filtre.Gender);
            if (filtre.Street != null)
                query = query.Where(p => p.Street!.Contains(filtre.Street));
            if (filtre.PostalCode != null)
                query = query.Where(p => p.PostalCode!.Contains(filtre.PostalCode));
            if (filtre.City != null)
                query = query.Where(p => p.City!.Contains(filtre.City));
            if (filtre.PhoneNumber != null)
                query = query.Where(p => p.PhoneNumber!.Contains(filtre.PhoneNumber));

            return await query
            .OrderBy (p => p.LastName)
            .ThenBy(p => p.Id)
            .Skip((Page) * PageSize)
            .Take(PageSize)
            .ToListAsync ();
        }

        public async Task<Patient?> GetPatientById(int id)
        {
            return await _DbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddPatient(Patient patient)
        {
            _DbContext.Patients.Add(patient);
            await _DbContext.SaveChangesAsync();
        }

        public async Task UpdatePatient(Patient patient)
        {
            _DbContext.Patients.Update(patient);
            await _DbContext.SaveChangesAsync();
        }


    }
}
