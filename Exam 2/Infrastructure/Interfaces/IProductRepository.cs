namespace Infrastructure;

public interface IProductRepository
{
    List<Product> GetAll();

    Product? GetById(int id);

    void Add(Product product);

    void Update(Product product);

    void Delete(int id);
}

public class Product
{
    internal int quantity;


    public int CategoryId { get; internal set; }
    public decimal Price { get; internal set; }
    public string? Name { get; internal set; }
    public int Id { get; internal set; }
    public int Quantity { get; set; }

}