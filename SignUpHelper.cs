namespace QA_Quest;

using Microsoft.Playwright;
public class RegistrationData
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Company { get; set; } = "";
    public string Address { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string Country { get; set; } = "";
    public string State { get; set; } = "";
    public string City { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public string MobileNumber { get; set; } = "";
}

public class SignUpHelper
{
    private readonly IPage _page;

    public SignUpHelper(IPage page)
    {
        _page = page;
    }

    private async Task FillInput(string fieldname, string value)
    {
        await _page.Locator($"[data-qa='{fieldname}']").FillAsync(value);
    }

    private async Task SelectDropdown(string fieldname, string value)
    {
        await _page.Locator($"[data-qa='{fieldname}']").SelectOptionAsync(value);
    }

    public async Task FillRegistrationForm(RegistrationData data)
    {
        await FillInput("first_name", data.FirstName);
        await FillInput("last_name", data.LastName);
        await FillInput("company", data.Company);
        await FillInput("address", data.Address);
        await FillInput("address2", data.Address2);
        await SelectDropdown("country", data.Country);
        await FillInput("state", data.State);
        await FillInput("city", data.City);
        await FillInput("zipcode", data.ZipCode);
        await FillInput("mobile_number", data.MobileNumber);
    }

    public async Task Submit()
    {
        await _page.GetByRole(AriaRole.Button, new() { Name = "Create Account" }).ClickAsync();
    }
    
}