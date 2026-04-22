namespace ApplicationCore.Models
{
    public class PaginatedResultSet<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public int TotalCount { get; set; }

        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber * PageSize < TotalCount;
    }
}