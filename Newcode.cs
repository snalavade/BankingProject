// BEGIN GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMEN ON 8/26/2025, 3:34:55 PM

using System;
using System.Threading.Tasks;

// Interface definition
public interface IProductService
{
    Task<Product> AddProduct(Product product);
    Task<Product> GetProductById(int id);
    Task<Product> UpdateProduct(Product product);
    Task<bool> DeleteProduct(int id);
}

// Product model (assuming it exists)
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    // Add other properties as needed
}

// Repository interface (assuming it exists)
public interface IProductRepository
{
    Task<Product> Add(Product product);
    Task<Product> GetById(int id);
    Task<Product> Update(Product product);
    Task<bool> Delete(int id);
}

// ProductService implementation
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    // Constructor with dependency injection
    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Product> AddProduct(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return await _repository.Add(product);
    }

    public async Task<Product> GetProductById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID", nameof(id));
        }

        return await _repository.GetById(id);
    }

    public async Task<Product> UpdateProduct(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return await _repository.Update(product);
    }

    public async Task<bool> DeleteProduct(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID", nameof(id));
        }

        return await _repository.Delete(id);
    }
}


// END GENERATED CODE BY ATOS POLARIS AI FOR DEVELOPMENT