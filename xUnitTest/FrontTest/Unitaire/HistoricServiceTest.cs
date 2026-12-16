using Front.Engine.Dto.Error;
using Front.Engine.Dto.Historic;
using Front.Engine.Service;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Historic;
using Front.Ressource;
using FrontTest.FalseService;
using FrontTest.FalseService.Factory;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrontTest.Unitaire
{
    public class HistoricServiceTest
    {
        private readonly IHistoricService _historicService;
        private readonly string _token = "eyJ-faux-jeton-1";
        private readonly ITestOutputHelper _output;

        public HistoricServiceTest(ITestOutputHelper output)
        {
            _output = output;

            HttpClient httpClient = new HttpClient(new FalseFactoryService())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            _historicService = new HistoricService(httpClient, NullLogger<HistoricService>.Instance);
        }

        [Fact]
        public async Task Service_AddNote()
        {
            // ARRANGE
            NoteViewModel note = new NoteViewModel
            {
                PatientId = 3,
                Commentary = "La patiente signale des vertiges en se levant le matin."
            };

            // ACT
            ServiceResult<NoteDto, List<ErrorDto>> result = await _historicService.AddNote(note, _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.PatientId} - {result.Data?.CreationDate} - {result.Data?.Commentary}");

            Assert.Null(result.Error);
            Assert.Equal(3, result.Data!.PatientId);
            Assert.Equal("La patiente signale des vertiges en se levant le matin.", result.Data.Commentary);
        }

        [Fact]
        public async Task Service_UpdateNote()
        {
            // ARRANGE
            NoteViewModel note = new NoteViewModel
            {
                PatientId = 3,
                Commentary = "La patiente signale des vertiges en se levant le matin."
            };

            // ACT
            ServiceResult<NoteDto, List<ErrorDto>> result = await _historicService.UpdateNote(note, "6761b3e4f5a6b7c8d9e0f1a2", _token);

            // ASSERT
            _output.WriteLine($"{result.Data?.Id} - {result.Data?.Commentary}");

            Assert.Null(result.Error);
            Assert.Equal("6761b3e4f5a6b7c8d9e0f1a2", result.Data!.Id);
        }

        [Fact]
        public async Task Service_AddNote_Unavailable()
        {
            // ARRANGE
            HttpClient httpClient = new HttpClient(new FalseUnavailableService())
            {
                BaseAddress = new Uri("http://localhost/")
            };
            IHistoricService historicService = new HistoricService(httpClient, NullLogger<HistoricService>.Instance);

            NoteViewModel note = new NoteViewModel
            {
                PatientId = 3,
                Commentary = "La patiente signale des vertiges en se levant le matin."
            };

            // ACT
            ServiceResult<NoteDto, List<ErrorDto>> result = await historicService.AddNote(note, _token);

            // ASSERT
            _output.WriteLine($"{result.Error?[0].Field} - {result.Error?[0].Message}");

            Assert.Null(result.Data);
            Assert.Equal(FrontRessource.ServerUnavailable, result.Error![0].Message);
        }
    }
}
