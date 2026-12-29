using Historic.Database.Entity;
using Historic.Database.Repository.Interface;
using Historic.Engine.Dto;
using Historic.Engine.Models;
using Historic.Engine.Service.Interface;
using Historic.Engine.Service.Result;
using Historic.Ressource;
using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;

namespace Historic.Engine.Service
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepository;

        public NoteService(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }

        /// <summary>
        /// Gets all the notes of a patient.
        /// </summary>
        /// <param name="patientId">The id of the patient.</param>
        /// <returns>The notes of the patient (empty list if none).</returns>
        public async Task<ServiceResult<IEnumerable<NoteDto>>> GetAllNotesByPatientId(int patientId)
        {
            ServiceResult<IEnumerable<NoteDto>> result = new ServiceResult<IEnumerable<NoteDto>>();

            IEnumerable<Note> noteListe = await _noteRepository.GetAllNotesByPatientId(patientId);

            List<NoteDto> notesDtos = new List<NoteDto>();
            foreach (Note note in noteListe)
            {
                notesDtos.Add(MappingDatabaseForDto(note));
            }

            result.Data = notesDtos;
            return result;
        }

        /// <summary>
        /// Validates the note model, then creates the note with the current date as creation date.
        /// </summary>
        /// <param name="model">The patient id and the commentary.</param>
        /// <returns>The created note, or the validation errors.</returns>
        public async Task<ServiceResult<NoteDto>> AddNote(NoteModel model)
        {
            ServiceResult<NoteDto> result = new ServiceResult<NoteDto>();
            ValidationContext context = new ValidationContext(model);
            if (!Validator.TryValidateObject(model, context, result.Errors, true))
                return result;

            Note note = MappingModelForDatabase(model, new Note());
            note.CreationDate = DateTime.UtcNow;

            await _noteRepository.AddNote(note);

            result.Data = MappingDatabaseForDto(note);
            return result;
        }

        /// <summary>
        /// Validates the model, converts the id into an ObjectId, checks that the note exists,
        /// then updates its commentary and its modification date.
        /// </summary>
        /// <param name="model">The new commentary.</param>
        /// <param name="id">The id of the note, as a string.</param>
        /// <returns>The updated note, or the errors (validation, NoteIdInvalid or NoteNotFound).</returns>
        public async Task<ServiceResult<NoteDto>> UpdateNote(NoteModelForUpdate model, string id)
        {
            ServiceResult<NoteDto> result = new ServiceResult<NoteDto>();
            ValidationContext context = new ValidationContext(model);
            if (!Validator.TryValidateObject(model, context, result.Errors, true))
                return result;

            ObjectId? noteId = ConvertStringToObjectId(id);
            if (noteId == null)
            {
                result.Errors.Add(new ValidationResult(NoteRessource.NoteIdInvalid));
                return result;
            }

            Note? findNote = await _noteRepository.GetNoteById(noteId.Value);
            if (findNote == null)
            {
                result.Errors.Add(new ValidationResult(NoteRessource.NoteNotFound));
                return result;
            }

            findNote = MappingModelUpdateForDatabase(model, findNote);
            findNote.ModificationDate = DateTime.UtcNow;
            await _noteRepository.UpdateNote(findNote);

            result.Data = MappingDatabaseForDto(findNote);
            return result;
        }


        ///////////////////// PRIVATE FUNCTION /////////////////////

        private Note MappingModelForDatabase(NoteModel noteModel, Note note)
        {
            note.PatientId = noteModel.PatientId!.Value;
            note.Commentary = noteModel.Commentary;
            return note;
        }

        private Note MappingModelUpdateForDatabase(NoteModelForUpdate noteModel, Note note)
        {
            note.Commentary = noteModel.Commentary;
            return note;
        }

        private NoteDto MappingDatabaseForDto(Note note)
        {
            return new NoteDto
            {
                Id = note.Id.ToString(),
                PatientId = note.PatientId,
                CreationDate = note.CreationDate,
                ModificationDate = note.ModificationDate,
                Commentary = note.Commentary
            };
        }

        private ObjectId? ConvertStringToObjectId (string id)
        {
            if (ObjectId.TryParse(id, out ObjectId noteId))
            {
                return noteId;
            }
            return null;
        }

    }
}
