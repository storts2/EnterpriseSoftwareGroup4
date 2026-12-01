// Made By Nabeel

using Group4API.Models;
using Group4API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Group4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {
        private readonly IMaterialRepo _repo;

        public MaterialController(IMaterialRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IEnumerable<Material> GetAll()
        {
            return _repo.GetMaterials();
        }

        [HttpGet("{id}")]
        public ActionResult<Material> GetById(int id)
        {
            var material = _repo.GetMaterialById(id);

            if (material != null)
            {
                return Ok(material);
            }
            return NotFound();
        }

        [HttpPost]
        public ActionResult<Material> Post([FromBody] Material material)
        {
            var newMaterial = _repo.CreateMaterial(material);

            return CreatedAtAction(nameof(GetById), new { id = newMaterial.MaterialID }, newMaterial);
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] Material material)
        {
            if (id != material.MaterialID)
                return BadRequest();

            if (_repo.GetMaterialById(id) == null)
                return NotFound();

            _repo.EditMaterial(material);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var material = _repo.GetMaterialById(id);

            if (material == null)
                return NotFound();

            _repo.DeleteMaterial(material);
            return NoContent();
        }
    }
}
