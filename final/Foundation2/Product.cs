using System.Security;

public class Product
{
    private string _name;
    private int _productID;
    private double _pricePerUnit;
    private int _quantity;
    public Product (string name, int ID, double price, int quantity)
    {
        _name = name;
        _productID = ID;
        _pricePerUnit = price;
        _quantity = quantity;

    }

    public double ProductTotal()
    {
        return _pricePerUnit * _quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetID()
    {
        return _productID; 
    }

    public int GetQuantity()
    {
        return _quantity; 
    }
    
}