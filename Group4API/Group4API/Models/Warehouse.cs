// Made by Nabeel

using System.ComponentModel.DataAnnotations;

namespace Group4API.Models
{
    public class Warehouse
    {
        [Key]
        public int ShelfID { get; set; }

        public bool Reserved { get; set; }

        public bool Empty { get; set; }

        public bool Filled { get; set; }

        public string? StoredItem { get; set; }
    }
}
