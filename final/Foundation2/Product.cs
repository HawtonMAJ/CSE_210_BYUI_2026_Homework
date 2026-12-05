using System;
public class Product
{
    private string _name;
    private int _id;
    private double _price;
    private int _quantity;
    public Product(string Name, int Id, double Price, int Quantity)
    {
        _name = Name;
        _id = Id;
        _price = Price;
        _quantity = Quantity;
    }
    public double GetTotalPrice()
    {
        double Total = _price * _quantity;
        return Total;
    }
    public string GetProductInfo()
    {
        return($"{_quantity}:{_name} Id:{_id} Price:{_price}");
    }
}