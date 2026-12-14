using CustomADODataService.Data;
using CustomADODataService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CustomADODataService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private const string AllProductsCacheKey = "AllProducts";
    private readonly ProductRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _cacheDuration;

    public ProductsController(
        ProductRepository repository,
        IMemoryCache cache,
        IConfiguration configuration)
    {
        _repository = repository;
        _cache = cache;

        var minutes = configuration.GetValue<int>("CacheSettings:ExpirationMinutes", 5);
        _cacheDuration = TimeSpan.FromMinutes(Math.Max(1, minutes));
    }

    // GET api/products
    [HttpGet]
    public ActionResult<List<Product>> GetProducts()
    {
        if (!_cache.TryGetValue(AllProductsCacheKey, out List<Product>? products))
        {
            products = _repository.GetAllProducts();
            _cache.Set(AllProductsCacheKey, products, _cacheDuration);
        }

        return Ok(products);
    }

    // GET api/products/5
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetProduct(int id)
    {
        if (id <= 0)
            return BadRequest("Product ID must be greater than zero.");

        var cacheKey = $"Product_{id}";
        if (!_cache.TryGetValue(cacheKey, out Product? product))
        {
            product = _repository.GetProductById(id);
            if (product is not null)
                _cache.Set(cacheKey, product, _cacheDuration);
        }

        return product is null ? NotFound("Product not found.") : Ok(product);
    }

    // POST api/products
    [HttpPost]
    public ActionResult AddProduct([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var id = _repository.AddProduct(product);
        InvalidateProductCaches(id);

        return CreatedAtAction(nameof(GetProduct), new { id },
            new { Message = "Product added successfully.", ProductId = id });
    }

    // PUT api/products/5
    [HttpPut("{id:int}")]
    public ActionResult UpdateProduct(int id, [FromBody] Product product)
    {
        if (id != product.ProductId)
            return BadRequest("Route ID and ProductId must match.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (!_repository.UpdateProduct(product))
            return NotFound("Product not found.");

        InvalidateProductCaches(id);
        return Ok(new { Message = "Product updated successfully." });
    }

    // DELETE api/products/5
    [HttpDelete("{id:int}")]
    public ActionResult DeleteProduct(int id)
    {
        if (id <= 0)
            return BadRequest("Product ID must be greater than zero.");

        if (!_repository.DeleteProduct(id))
            return NotFound("Product not found.");

        InvalidateProductCaches(id);
        return NoContent();
    }

    // GET api/products/disconnected
    [HttpGet("disconnected")]
    public ActionResult GetDisconnectedProducts()
    {
        var dataSet = _repository.GetProductsDataSet();
        return Ok(dataSet.Tables["Products"]);
    }

    // POST api/products/orders
    [HttpPost("orders")]
    public ActionResult CreateOrder([FromBody] Order order)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var orderId = _repository.CreateOrder(order);

            _cache.Remove(AllProductsCacheKey);
            foreach (var item in order.Items)
                _cache.Remove($"Product_{item.ProductId}");

            return Ok(new { Message = "Order created successfully.", OrderId = orderId });
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            return BadRequest(
                "The order could not be created. Check that products exist and enough stock is available.");
        }
    }

    private void InvalidateProductCaches(int productId)
    {
        _cache.Remove(AllProductsCacheKey);
        _cache.Remove($"Product_{productId}");
    }
}
