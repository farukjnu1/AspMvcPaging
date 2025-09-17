using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspMvcPaging.Models
{
    public class Item
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public static List<Item> Get()
        {
            var listItem = new List<Item>();
            for (int i = 1; i < 150; i++)
            {
                var objItem = new Item();
                objItem.ID = i;
                objItem.Name = "item-"+i;
                listItem.Add(objItem);
            }
            return listItem;
        }
    }

    

}
