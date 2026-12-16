using Factory.Engine.Dto.Error;
using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Ressource;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;

namespace FactoryTest.Unitaire
{
    public class ErrorServiceTest
    {
        private readonly IErrorService _errorService;
        private readonly ITestOutputHelper _output;

        public ErrorServiceTest(ITestOutputHelper output)
        {
            _output = output;

            _errorService = new ErrorService();
        }

        [Fact]
        public async Task Service_ConvertErrors_ApiControllerFormat()
        {
            // ARRANGE : 400 sent automatically by [ApiController]
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    "{\"title\":\"One or more validation errors occurred.\",\"status\":400,\"errors\":{\"LastName\":[\"Le nom est obligatoire.\"]}}",
                    Encoding.UTF8, "application/json")
            };

            // ACT
            List<ErrorDto> errors = await _errorService.ConvertErrors(reponse);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Equal("LastName", errors[0].Field);
            Assert.Equal("Le nom est obligatoire.", errors[0].Message);
        }

        [Fact]
        public async Task Service_ConvertErrors_ServiceFormat()
        {
            // ARRANGE : 400 sent by the service of a microservice
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    "[{\"memberNames\":[\"Commentary\"],\"errorMessage\":\"La note est obligatoire.\"}]",
                    Encoding.UTF8, "application/json")
            };

            // ACT
            List<ErrorDto> errors = await _errorService.ConvertErrors(reponse);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Equal("Commentary", errors[0].Field);
            Assert.Equal("La note est obligatoire.", errors[0].Message);
        }

        [Fact]
        public async Task Service_ConvertErrors_NotFoundFormat()
        {
            // ARRANGE : 404 sent by a microservice
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent(
                    "{\"message\":\"Patient introuvable.\"}",
                    Encoding.UTF8, "application/json")
            };

            // ACT
            List<ErrorDto> errors = await _errorService.ConvertErrors(reponse);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Null(errors[0].Field);
            Assert.Equal("Patient introuvable.", errors[0].Message);
        }

        [Fact]
        public async Task Service_ConvertErrors_EmptyBody()
        {
            // ARRANGE : 401 without body
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.Unauthorized);

            // ACT
            List<ErrorDto> errors = await _errorService.ConvertErrors(reponse);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Null(errors[0].Field);
            Assert.Equal(FactoryRessource.UnexpectedError, errors[0].Message);
        }

        [Fact]
        public async Task Service_ConvertErrors_MalformedJson()
        {
            // ARRANGE : the key "errors" is present but the JSON is invalid
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    "{\"errors\": oops",
                    Encoding.UTF8, "application/json")
            };

            // ACT
            List<ErrorDto> errors = await _errorService.ConvertErrors(reponse);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Null(errors[0].Field);
            Assert.Equal(FactoryRessource.UnexpectedError, errors[0].Message);
        }

        [Fact]
        public void Service_ConvertModelState()
        {
            // ARRANGE : invalid value sent to Factory (ex. Page=abc)
            ModelStateDictionary modelState = new ModelStateDictionary();
            modelState.AddModelError("Page", "The value 'abc' is not valid.");

            // ACT
            List<ErrorDto> errors = _errorService.ConvertModelState(modelState, NullLogger.Instance);

            // ASSERT
            foreach (ErrorDto error in errors)
            {
                _output.WriteLine($"{error.Field} - {error.Message}");
            }
            Assert.Single(errors);
            Assert.Equal("Page", errors[0].Field);
            Assert.Equal(FactoryRessource.InvalidValue, errors[0].Message);
        }
    }
}
