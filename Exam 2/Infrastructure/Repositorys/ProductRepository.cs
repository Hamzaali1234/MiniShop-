using Npgsql;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    public List<Product> GetAll()
    {
        List<Product> products = new List<Product>();

        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "SELECT * FROM products";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            quantity = reader.GetInt32(3),
                            CategoryId = reader.GetInt32(4)
                        };

                        products.Add(product);
                    }
                }
            }
        }

        return products;
    }

    public Product? GetById(int id)
    {
        Product? product = null;

        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "SELECT * FROM products WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            quantity = reader.GetInt32(3),
                            CategoryId = reader.GetInt32(4)
                        };
                    }
                }
            }
        }

        return product;
    }

    public void Add(Product product)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = @"INSERT INTO products
            (name, price, quantity, category_id)
            VALUES (@name, @price, @quantity, @categoryId)";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@price", product.Price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@categoryId", product.CategoryId);

                command.ExecuteNonQuery();
            }
        }
    }

    public void Update(Product product)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = @"UPDATE products
            SET name = @name,
                price = @price,
                quantity = @quantity,
                category_id = @categoryId
            WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", product.Id);
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@price", product.Price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@categoryId", product.CategoryId);

                command.ExecuteNonQuery();
            }
        }
    }

    public void Delete(int id)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "DELETE FROM products WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
            }
        }
    }

    public IEnumerable<object> GetAllProducts()
    {
        throw new NotImplementedException();
    }

    public object GetProductById(int id)
    {
        throw new NotImplementedException();
    }

    public void Add(Domain.Models.Product product)
    {
        throw new NotImplementedException();
    }

}
