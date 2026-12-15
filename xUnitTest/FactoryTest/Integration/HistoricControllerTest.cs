using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using FactoryTest.Integration.Outils;
using System.Net;
using System.Net.Http.Json;

namespace FactoryTest.Integration
{
    public class HistoricControllerTest : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly ITestOutputHelper _output;

        public HistoricControllerTest(ITestOutputHelper output)
        {
            _output = output;

            _factory = new CustomWebApplicationFactory();
        }

        public void Dispose()
        {
            _factory.Dispose();
        }

        [Fact]
        public async Task Controller_AddNote_WithoutToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClient();
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", model, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Controller_AddNote_WrongRole()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Organisateur");
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", model, TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Controller_AddNote_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModel model = new NoteModel
            {
                PatientId = 3,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", model, TestContext.Current.CancellationToken);
            NoteDto? note = await response.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(note);
            Assert.Equal(3, note!.PatientId);
        }

        [Fact]
        public async Task Controller_AddNote_PatientNotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModel model = new NoteModel
            {
                PatientId = 99,
                Commentary = "Prise de poids de six kilos en un an."
            };

            // ACT
            HttpResponseMessage response = await client.PostAsJsonAsync("/Historic/Create", model, TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("Patient introuvable.", errors![0].Message);
        }

        [Fact]
        public async Task Controller_UpdateNote_WithToken()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Historic/Update/6759a1f2c3d4e5f601234567", model, TestContext.Current.CancellationToken);
            NoteDto? note = await response.Content.ReadFromJsonAsync<NoteDto>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {note?.Id} - {note?.PatientId} - {note?.CreationDate} - {note?.ModificationDate} - {note?.Commentary}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(note);
            Assert.NotNull(note!.ModificationDate);
        }

        [Fact]
        public async Task Controller_UpdateNote_InvalidId()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Historic/Update/abc", model, TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("L'identifiant de la note est invalide.", errors![0].Message);
        }

        [Fact]
        public async Task Controller_UpdateNote_NotFound()
        {
            // ARRANGE
            HttpClient client = _factory.CreateClientWithToken("Praticien");
            NoteModelForUpdate model = new NoteModelForUpdate
            {
                Commentary = "Cholestérol élevé confirmé, régime alimentaire prescrit."
            };

            // ACT
            HttpResponseMessage response = await client.PutAsJsonAsync("/Historic/Update/6759a1f2c3d4e5f6012345ff", model, TestContext.Current.CancellationToken);
            List<ErrorDto>? errors = await response.Content.ReadFromJsonAsync<List<ErrorDto>>(TestContext.Current.CancellationToken);

            // ASSERT
            _output.WriteLine($"{(int)response.StatusCode} - {errors?[0].Field} - {errors?[0].Message}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(errors);
            Assert.Equal("Note introuvable.", errors![0].Message);
        }
    }
}
