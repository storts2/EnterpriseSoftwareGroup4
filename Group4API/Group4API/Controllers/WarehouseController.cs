// Made By Nabeel

using Group4API.Models;
using Group4API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Group4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly WarehouseRepo _repo;

        public WarehouseController(WarehouseRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IEnumerable<Warehouse> GetAll()
        {
            return _repo.ShowShelves();
        }

        [HttpGet("{id}")]
        public ActionResult<Warehouse> GetById(int id)
        {
            var warehouse = _repo.GetShelfByID(id);

            if (warehouse != null)
            {
                return Ok(warehouse);
            }
            return NotFound();
        }

        [HttpGet]
        public IEnumerable<Warehouse> GetEmptyShelves()
        {
            return _repo.GetEmptyShelves();
        }

        [HttpPut]
        public ActionResult<Warehouse> Put(Warehouse warehouse)
        {
            var newWarehouse = _repo.GetShelfByID(warehouse.ShelfID);

            if (newWarehouse != null)
            {
                _repo.UpdateShelf(warehouse);
                return Ok(warehouse);
            }
            return NotFound();
        }

        [HttpPut]
        public ActionResult<Warehouse> Reserve(Warehouse warehouse)
        {
            var newWarehouse = _repo.GetShelfByID(warehouse.ShelfID);

            if (newWarehouse != null)
            {
                _repo.ReserveShelf(warehouse);
                return Ok(warehouse);
            }
            return NotFound();
        }
    }
}
