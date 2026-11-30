namespace MVC01.Models
{
    public class ProductStore
    {
        private readonly object _lock = new();

        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "P1", Price = 100 },
            new Product { Id = 2, Name = "P2", Price = 130 },
            new Product { Id = 3, Name = "P3", Price = 110 }
        };

        public List<Product> GetAll()
        {
            lock (_lock)
            {
                return _products.ToList();
            }
        }

        public Product? GetById(int id)
        {
            lock (_lock)
            {
                return _products.FirstOrDefault(p => p.Id == id);
            }
        }

        public void Add(Product product)
        {
            lock (_lock)
            {
                product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
                _products.Add(product);
            }
        }
    }
}
