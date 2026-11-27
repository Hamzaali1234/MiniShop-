namespace Domain.Models;

public class StockMovements
{
    public int Id {get;set;}
    public int ProductsId {get;set;}
    public int ChangeQty {get;set;}
    public DateTime MovementDate {get;set;}

}
