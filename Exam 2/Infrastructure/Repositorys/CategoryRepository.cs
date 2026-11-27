using Domain.Models;
using Npgsql;

namespace Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    public List<Category> GetAll()
    {
        List<Category> categories = new List<Category>();

        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "SELECT * FROM categories";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Category category = new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        };

                        categories.Add(category);
                    }
                }
            }
        }

        return categories;
    }

    public Category? GetById(int id)
    {
        Category? category = null;

        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "SELECT * FROM categories WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        category = new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        };
                    }
                }
            }
        }

        return category;
    }

    public void Add(Category category)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "INSERT INTO categories (name) VALUES (@name)";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", category.Name);

                command.ExecuteNonQuery();
            }
        }
    }

    public void Update(Category category)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "UPDATE categories SET name = @name WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", category.Id);
                command.Parameters.AddWithValue("@name", category.Name);

                command.ExecuteNonQuery();
            }
        }
    }

    public void Delete(int id)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();

            string sql = "DELETE FROM categories WHERE id = @id";

            using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
            }
        }
    }

    public IEnumerable<object> GetAllCategories()
    {
        throw new NotImplementedException();
    }

    public void Add(Categorys category)
    {
        throw new NotImplementedException();
    }

    public object GetCategoryById(int categoryId)
    {
        throw new NotImplementedException();
    }

    public void Add(Domain.Models.Category category)
    {
        throw new NotImplementedException();
    }
}
