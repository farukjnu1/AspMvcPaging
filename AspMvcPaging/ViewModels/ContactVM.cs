using AspMvcPaging.Db;
using AspMvcPaging.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AspMvcPaging.ViewModels
{
    public class ContactVM
    {
        public List<Contact> Contacts { get; set; }
        public Pager Pager { get; set; }

        public ContactVM GetWithPage(int? page, int pageSize, string sort, bool isSort, string sortColumn, string searchname)
        {
            var _ctx = new TestDBEntities();
            var rowCount = 0;
            if (string.IsNullOrEmpty(searchname))
            {
                rowCount = _ctx.Contacts.Count();
            }
            else
            {
                rowCount = _ctx.Contacts.Where(w => w.Name.Contains(searchname) || w.Phone.Contains(searchname)).Count();
            }
            
            var pager = new Pager(rowCount, page, pageSize, sort, isSort);
            var contactVm = new ContactVM();
            contactVm.Pager = pager;
            sortColumn = string.IsNullOrEmpty(sortColumn) ? "Id" : sortColumn;
            string whereClause = string.Empty;
            if (searchname != null)
            {
                whereClause = @"WHERE [Name] LIKE '%" + searchname + @"%' OR [Phone] LIKE '%" + searchname + @"%'";
            }
            var sql = @"SELECT [Id]
                      ,[Name]
                      ,[Phone] FROM [dbo].[Contact] 
                        "+whereClause+@"
                        ORDER BY " + sortColumn + @" "+sort+@"
                        OFFSET "+ (pager.CurrentPage - 1) * pager.PageSize + @" ROWS 
                        FETCH NEXT "+ pager.PageSize + @" ROWS ONLY;";
            var listContacts = _ctx.Contacts.SqlQuery(sql).ToList();
            contactVm.Contacts = listContacts;
            return contactVm;
        }
    }
}