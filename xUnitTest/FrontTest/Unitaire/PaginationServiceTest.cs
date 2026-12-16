using Front.Engine.Service;
using Front.Engine.Service.Interface;
using Front.Models.Patient;

namespace FrontTest.Unitaire
{
    public class PaginationServiceTest
    {
        private readonly IPaginationService _paginationService;
        private readonly ITestOutputHelper _output;

        public PaginationServiceTest(ITestOutputHelper output)
        {
            _output = output;
            _paginationService = new PaginationService();
        }

        [Fact]
        public void Service_BuildPagination()
        {

            // ACT
            PaginationViewModel pagination = _paginationService.BuildPagination(2, 10, 5, 45);

            // ASSERT
            _output.WriteLine($"Patients {pagination.From} à {pagination.To} sur {pagination.TotalCount} - Pages : {string.Join(" ", pagination.Pages)}");

            Assert.Equal(11, pagination.From);
            Assert.Equal(20, pagination.To);
            Assert.True(pagination.HasPrevious);
            Assert.True(pagination.HasNext);
            Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, pagination.Pages);
        }

        [Fact]
        public void Service_BuildPagination_FirstPage()
        {

            // ACT
            PaginationViewModel pagination = _paginationService.BuildPagination(1, 10, 5, 45);

            // ASSERT
            _output.WriteLine($"Patients {pagination.From} à {pagination.To} - HasPrevious : {pagination.HasPrevious}");

            Assert.Equal(1, pagination.From);
            Assert.Equal(10, pagination.To);
            Assert.False(pagination.HasPrevious);
            Assert.True(pagination.HasNext);
        }

        [Fact]
        public void Service_BuildPagination_LastPage()
        {

            // ACT
            PaginationViewModel pagination = _paginationService.BuildPagination(5, 10, 5, 45);

            // ASSERT
            _output.WriteLine($"Patients {pagination.From} à {pagination.To} - HasNext : {pagination.HasNext}");

            Assert.Equal(41, pagination.From);
            Assert.Equal(45, pagination.To);
            Assert.True(pagination.HasPrevious);
            Assert.False(pagination.HasNext);
        }

        [Fact]
        public void Service_BuildPagination_Empty()
        {

            // ACT
            PaginationViewModel pagination = _paginationService.BuildPagination(1, 10, 0, 0);

            // ASSERT
            _output.WriteLine($"Patients {pagination.From} à {pagination.To} sur {pagination.TotalCount} - Pages : {pagination.Pages.Count}");

            Assert.Equal(0, pagination.From);
            Assert.Equal(0, pagination.To);
            Assert.False(pagination.HasPrevious);
            Assert.False(pagination.HasNext);
            Assert.Empty(pagination.Pages);
        }
    }
}