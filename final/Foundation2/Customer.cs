using System;
public class Customer
{
    private string _name;
    private Address _address;
    public Customer(string Name, Address Newaddress)
    {
        _name = Name;
        _address = Newaddress;
    }
    public string GetAddress()
    {
        return _address.GetAddressString();
    }
    public string GetName()
    {
        return _name;
    }
    public bool CheckAddress()
    {
        string Country = _address.GetCountry();
        if (Country == "U.S.A.")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}