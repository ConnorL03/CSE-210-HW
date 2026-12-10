public class Address
{
    private string _street;
    private string _city;
    private string _stateOrProvince;
    private string _county;
    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = state;
        _county = country;
    }

    public bool IfUSA()
    {
        if (_county == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public string GetPrintedInfo()
    {
        return $"{_street}\n{_city}, {_stateOrProvince}\n{_county}";
    }

}