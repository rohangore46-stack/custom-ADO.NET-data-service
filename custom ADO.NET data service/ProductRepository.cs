using System.Data;
using CustomADODataService.Models;
using Microsoft.Data.SqlClient;

namespace CustomADODataService.Data;

public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Database connection string is missing.");
    }

    // Connected model: SqlConnection, SqlCommand and SqlDataReader.
    public List<Product> GetAllProducts()
    {
        var products = new List<Product>();
        const string sql = """
            SELECT ProductId, ProductName, Price, Quantity
            FROM Products
            ORDER BY ProductId;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(MapProduct(reader));
        }

        return products;
    }

    public Product? GetProductById(int id)
    {
        const string sql = """
            SELECT ProductId, ProductName, Price, Quantity
            FROM Products
            WHERE ProductId = @Id;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        connection.Open();
        using var reader = command.ExecuteReader();

        return reader.Read() ? MapProduct(reader) : null;
    }

    public int AddProduct(Product product)
    {
        const string sql = """
            INSERT INTO Products (ProductName, Price, Quantity)
            VALUES (@Name, @Price, @Quantity);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        AddProductParameters(command, product);

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool UpdateProduct(Product product)
    {
        const string sql = """
            UPDATE Products
            SET ProductName = @Name, Price = @Price, Quantity = @Quantity
            WHERE ProductId = @Id;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = product.ProductId;
        AddProductParameters(command, product);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteProduct(int id)
    {
        const string sql = "DELETE FROM Products WHERE ProductId = @Id;";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    // Disconnected model: SqlDataAdapter fills a DataSet.
    public DataSet GetProductsDataSet()
    {
        var dataSet = new DataSet();

        using var connection = new SqlConnection(_connectionString);
        using var adapter = new SqlDataAdapter(
            "SELECT ProductId, ProductName, Price, Quantity FROM Products ORDER BY ProductId;",
            connection);

        adapter.Fill(dataSet, "Products");
        return dataSet;
    }

    // All order, order-item and stock changes succeed or fail as one unit.
    public int CreateOrder(Order order)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            const string orderSql = """
                INSERT INTO Orders (CustomerName)
                VALUES (@CustomerName);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
                """;

            int orderId;
            using (var command = new SqlCommand(orderSql, connection, transaction))
            {
                command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100)
                    .Value = order.CustomerName;
                orderId = Convert.ToInt32(command.ExecuteScalar());
            }

            foreach (var item in order.Items)
            {
                const string itemSql = """
                    UPDATE Products
                    SET Quantity = Quantity - @Quantity
                    WHERE ProductId = @ProductId AND Quantity >= @Quantity;

                    IF @@ROWCOUNT = 0
                        THROW 50001, 'Product not found or insufficient stock.', 1;

                    INSERT INTO OrderItems (OrderId, ProductId, Quantity)
                    VALUES (@OrderId, @ProductId, @Quantity);
                    """;

                using var command = new SqlCommand(itemSql, connection, transaction);
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                command.ExecuteNonQuery();
            }

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static Product MapProduct(SqlDataReader reader) => new()
    {
        ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
        Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
    };

    private static void AddProductParameters(SqlCommand command, Product product)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value =
            product.ProductName;

        var priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParameter.Precision = 10;
        priceParameter.Scale = 2;
        priceParameter.Value = product.Price;

        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = product.Quantity;
    }
}
