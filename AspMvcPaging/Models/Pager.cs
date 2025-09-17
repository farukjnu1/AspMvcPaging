using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspMvcPaging.Models
{
    public class Pager
    {
        public Pager(int totalRows, int? page, int pageSize, string sort, bool isSort)
        {
            // calculate total, start and end pages
            PageSize = pageSize == 0 ? 10 : pageSize;
            var totalPages = (int)Math.Ceiling((decimal)totalRows / (decimal)PageSize);
            var currentPage = page != null ? (int)page : 1;
            var startPage = currentPage - 5;
            var endPage = currentPage + 4;
            if (startPage <= 0)
            {
                endPage -= (startPage - 1);
                startPage = 1;
            }
            if (endPage > totalPages)
            {
                endPage = totalPages;
                if (endPage > 10)
                {
                    startPage = endPage - 9;
                }
            }

            TotalItems = totalRows;
            CurrentPage = currentPage;
            PageSize = PageSize;
            TotalPages = totalPages;
            StartPage = startPage;
            EndPage = endPage;
            IsSort = isSort;
            Sort = sort == "ASC" ? "DESC" : "ASC";
        }

        public int TotalItems { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPages { get; private set; }
        public int StartPage { get; private set; }
        public int EndPage { get; private set; }
        public bool IsSort { get; private set; }
        public string Sort { get; private set; }
    }
}
