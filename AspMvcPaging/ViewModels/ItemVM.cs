using AspMvcPaging.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AspMvcPaging.ViewModels
{
    public class ItemVM
    {
        public List<Item> Items { get; set; }
        public Pager Pager { get; set; }

        public ItemVM GetWithPage(int? page, int pageSize, string sort, bool isSort, string sortColumn, string searchname)
        {
            var dummyItems = Item.Get();
            var pager = new Pager(dummyItems.Count(), page, pageSize, sort, isSort);
            var itemVm = new ItemVM();
            itemVm.Pager = pager;

            if (sortColumn == "Name")
            {
                if (sort == "desc" && isSort)
                {
                    if (!string.IsNullOrEmpty(searchname))
                    {
                        itemVm.Items = dummyItems
                            .Where(w => w.Name == searchname)
                            .OrderByDescending(od => od.Name)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                    else
                    {
                        itemVm.Items = dummyItems
                        .OrderByDescending(od => od.Name)
                        .Skip((pager.CurrentPage - 1) * pager.PageSize)
                        .Take(pager.PageSize)
                        .ToList();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(searchname))
                    {
                        itemVm.Items = dummyItems
                            .Where(w => w.Name == searchname)
                            .OrderBy(od => od.Name)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                    else
                    {
                        itemVm.Items = dummyItems
                        .OrderBy(od => od.Name)
                        .Skip((pager.CurrentPage - 1) * pager.PageSize)
                        .Take(pager.PageSize)
                        .ToList();
                    }
                }
            }
            else // columnName ID
            {
                if (sort == "desc" && isSort)
                {
                    if (!string.IsNullOrEmpty(searchname))
                    {
                        itemVm.Items = dummyItems
                            .Where(w => w.Name == searchname)
                            .OrderByDescending(od => od.ID)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                    else
                    {
                        itemVm.Items = dummyItems
                            .OrderByDescending(od => od.ID)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(searchname))
                    {
                        itemVm.Items = dummyItems
                            .Where(w => w.Name == searchname)
                            .OrderBy(od => od.ID)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                    else
                    {
                        itemVm.Items = dummyItems
                            .OrderBy(od => od.ID)
                            .Skip((pager.CurrentPage - 1) * pager.PageSize)
                            .Take(pager.PageSize)
                            .ToList();
                    }
                }

            }

            return itemVm;
        }
    }
}