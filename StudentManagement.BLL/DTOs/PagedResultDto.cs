using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.BLL.DTOs
{
    public class PagedResultDto<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }

        public IEnumerable<T> Data { get; set; } = new List<T>();

    }
}
