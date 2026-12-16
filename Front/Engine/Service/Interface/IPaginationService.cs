using Front.Models.Patient;

namespace Front.Engine.Service.Interface
{
    public interface IPaginationService
    {
        PaginationViewModel BuildPagination(int currentPage, int pageSize, int totalPages, int totalCount);
    }
}