using System;
public class Order
{
    private Customer _customer;
    private List<Product> _prodList;
    public Order(Customer NewCustomer, List<Product> NewProdList)
    {
        _customer = NewCustomer;
        _prodList = NewProdList;
    }
    public double CalcCost()
    {
        double TotalCost = 0;
        foreach (Product NewProduct in _prodList)
        {
            TotalCost = TotalCost + NewProduct.GetTotalPrice();
        }
        return TotalCost;
    }
    public string MakePackLabel()
    {
        string PackLabel = "Product List:";
        int Counter = 0;
        foreach(Product NewProduct in _prodList)
        {
            PackLabel += ($"\n{_prodList[Counter].GetProductInfo()}");
            Counter += 1;
        }
        PackLabel += $"\nTotal Cost:{CalcCost()}";
        return PackLabel;
    }
    public string MakeShipLabel()
    {
        string ShipLabel = $"{_customer.GetName()}\n{_customer.GetAddress()}";
        return ShipLabel;
    }
}