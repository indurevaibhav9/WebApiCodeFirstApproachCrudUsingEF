using WebApiCodeFirstApproachCrudUsingEF.Models;
using WebApiCodeFirstApproachCrudUsingEF.Repositories;

namespace WebApiCodeFirstApproachCrudUsingEF.RepsitoryForCollection
{
    public class ProductRepositoryForCollection : IProductRepository
    {
        private static readonly List<Product> _products = new List<Product>();

        public ProductRepositoryForCollection()
        {
            if (!_products.Any())
            {
                _products.AddRange(new List<Product>
                {
                    new Product { Id = 1, Name = "Pen", Price = 10 },
                    new Product { Id = 2, Name = "Notebook", Price = 25 }
                });
            }
        }

        public Task<IEnumerable<Product>> GetAllAsync()
        {
            return Task.FromResult(_products.AsEnumerable());
        }

        public Task<Product> GetByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<Product> AddAsync(Product product)
        {
            // Generate next Id (basic simulation)
            product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
            return Task.FromResult(product);
        }

        public Task UpdateAsync(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(int id)
        {
            return Task.FromResult(_products.Any(p => p.Id == id));
        }
    }
}
