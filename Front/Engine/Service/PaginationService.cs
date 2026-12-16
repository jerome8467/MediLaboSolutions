using Front.Engine.Service.Interface;
using Front.Models.Patient;

namespace Front.Engine.Service
{
    public class PaginationService : IPaginationService
    {
        public PaginationViewModel BuildPagination(int currentPage, int pageSize, int totalPages, int totalCount)
        {
            PaginationViewModel pagination = new PaginationViewModel();
            pagination.CurrentPage = currentPage;
            pagination.PageSize = pageSize;
            pagination.TotalPages = totalPages;
            pagination.TotalCount = totalCount;

            // "Patients From à To sur TotalCount"
            if (totalCount > 0)
            {
                pagination.From = (currentPage - 1) * pageSize + 1;
                pagination.To = currentPage * pageSize;

                if (pagination.To > totalCount)
                    pagination.To = totalCount;
            }

            // Previous / next buttons
            pagination.HasPrevious = currentPage > 1;
            pagination.HasNext = currentPage < totalPages;

            // Page number buttons
            for (int page = 1; page <= totalPages; page++)
            {
                pagination.Pages.Add(page);
            }

            return pagination;
        }
    }
}