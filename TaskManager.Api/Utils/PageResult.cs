namespace TaskManager.Api.Utils
{
    public class PageResult<T>
    {
        public List<T> list { get; set; } = new();
        public int countFilter { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }

        public PageResult(List<T> items, int totalCount, int pageNumber, int pageSize)
        {
            list = items;
            countFilter = totalCount;
            pageIndex = pageNumber;
            pageSize = pageSize;
        }
    }
}
