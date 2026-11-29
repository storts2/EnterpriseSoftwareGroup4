// Made By Nabeel

using Group4API.DataAccessLayer;
using Group4API.Models;

namespace Group4API.Repositories
{
    public class WarehouseRepo : IWarehouseRepo
    {
        private readonly JobManagementDbContext _context;

        public WarehouseRepo(JobManagementDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Warehouse> GetEmptyShelves()
        {
            return _context.Warehouses.Where(s => s.Empty == true);
        }

        public Warehouse GetShelfByID(int Id)
        {
            return _context.Warehouses.FirstOrDefault(w => w.ShelfID == Id);
        }

        public void ReserveShelf(Warehouse shelf)
        {
            var oldShelf = GetShelfByID(shelf.ShelfID);

            if (oldShelf != null)
            {
                oldShelf.Reserved = shelf.Reserved;
                _context.SaveChanges();
            }
        }

        public IEnumerable<Warehouse> ShowShelves()
        {
            return _context.Warehouses;
        }

        public void UpdateShelf(Warehouse shelf)
        {
            var oldShelf = GetShelfByID(shelf.ShelfID);

            if (oldShelf != null)
            {
                oldShelf.Empty = shelf.Empty;
                oldShelf.Filled = shelf.Filled;
                oldShelf.Reserved = shelf.Reserved;
                oldShelf.StoredItem = shelf.StoredItem;
                _context.SaveChanges();
            }
        }
    }
}
