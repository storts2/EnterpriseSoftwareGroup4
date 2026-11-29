// Made By Nabeel

using Group4API.DataAccessLayer;
using Group4API.Models;

namespace Group4API.Repositories
{
    public class MaterialRepo : IMaterialRepo
    {
        private readonly JobManagementDbContext _context;

        public MaterialRepo(JobManagementDbContext context)
        {
            _context = context;
        }

        public Material CreateMaterial(Material material)
        {
            _context.Materials.Add(material);
            _context.SaveChanges();

            return material;
        }

        public void DeleteMaterial(Material material)
        {
            var oldMaterial = GetMaterialById(material.MaterialID);

            if (oldMaterial != null) 
            { 
                _context.Materials.Remove(oldMaterial);
                _context.SaveChanges();
            }
        }

        public void EditMaterial(Material material)
        {
            var oldMaterial = GetMaterialById(material.MaterialID);

            if (oldMaterial != null) 
            { 
                oldMaterial.Name = material.Name;
                oldMaterial.Category = material.Category;
                oldMaterial.Price = material.Price;
                oldMaterial.Quantity = material.Quantity;
                oldMaterial.StorageLocation = material.StorageLocation;
                _context.SaveChanges();
            }
        }

        public Material GetMaterialById(int id)
        {
            return _context.Materials.FirstOrDefault(m => m.MaterialID == id);
        }

        public IEnumerable<Material> GetMaterials()
        {
            return _context.Materials;
        }
    }
}
