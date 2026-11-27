namespace Infrastructure;

public interface ICategoryRepository
{
    List<Category> GetAll();

    Category? GetById(int id);

    void Add(Category category);

    void Update(Category category);

    void Delete(int id);
}

public class Category
{
    public string? Name { get; internal set; }
    public int Id { get; internal set; }
}