using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wherer_house_managment_system.Exceptions;
using wherer_house_managment_system.Models;

namespace wherer_house_managment_system.Services
{
    public class InventoryService
    {
        private readonly FileService _fileService;
        private List<Product> _products;
        private const string FileName = "products.json";

        public InventoryService()
        {
            _fileService = new FileService();
            _products = _fileService.Load<Product>(FileName);
        }

        // Add or Update Product
        public void SaveProduct(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.ID == product.ID);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Quantity = product.Quantity;
                existing.CategoryID = product.CategoryID;
            }
            else
            {
                product.ID = _products.Count > 0 ? _products.Max(p => p.ID) + 1 : 1;
                _products.Add(product);
            }
            _fileService.Save(_products, FileName);
        }

        public void DeleteProduct(int id)
        {
            _products.RemoveAll(p => p.ID == id);
            _fileService.Save(_products, FileName);
        }

        public List<Product> GetAllProducts() => _products;

        // Business Logic: Check and Deduct Stock
        public void DeductStock(int productId, int quantity)
        {
            var product = _products.FirstOrDefault(p => p.ID == productId);
            if (product == null) throw new Exception("Product not found.");

            if (product.Quantity < quantity)
                throw new InsufficientQuantityException(product.Name);

            product.Quantity -= quantity;
            _fileService.Save(_products, FileName);
        }

        // Business Logic: Return Stock (for ReturnOrderForm)
        public void AddStock(int productId, int quantity)
        {
            var product = _products.FirstOrDefault(p => p.ID == productId);
            if (product != null)
            {
                product.Quantity += quantity;
                _fileService.Save(_products, FileName);
            }
        }
    }
}
