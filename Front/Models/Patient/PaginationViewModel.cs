namespace Front.Models.Patient
{

    /// <summary>
    /// Data used by the view to draw the pagination footer of the patients list.
    /// </summary>
    public class PaginationViewModel
    {
        // Current page and page size (10 or 20)
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }

        // Sent by Factory
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        // "Patients From à To sur TotalCount"
        public int From { get; set; }
        public int To { get; set; }

        // Previous / next buttons (disabled on first / last page)
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }

        // Page number buttons
        public List<int> Pages { get; set; } = new List<int>();
    }
}