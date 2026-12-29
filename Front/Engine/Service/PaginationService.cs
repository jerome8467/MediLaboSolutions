using Front.Engine.Service.Interface;
using Front.Models.Patient;

namespace Front.Engine.Service
{
    public class PaginationService : IPaginationService
    {

        /// <summary>
        /// Builds the data of the pagination footer: "Patients X to Y of Z", previous / next buttons and page numbers.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <param name="pageSize">The number of patients per page.</param>
        /// <param name="totalPages">The total number of pages.</param>
        /// <param name="totalCount">The total number of patients.</param>
        /// <returns>The pagination data for the view.</returns>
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