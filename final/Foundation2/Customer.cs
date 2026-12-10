public class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;

    }
    public void DetermineCountry()
    {
        bool ifUSA = _address.IfUSA();
    }
    public string GetShippingLabel()
    {
        return $"{_name}\n{_address.GetPrintedInfo()}";
    }
}