using Microsoft.Playwright;
namespace QA_Quest;


public class ContactData
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public string FilePath { get; set; } = "";
}

public class ContactUsHelper
{
    private readonly IPage _page;

    public ContactUsHelper(IPage page)
    {
        _page = page;
    }
    
    private async Task FillInput(string fieldname, string value)
    {
        await _page.Locator($"[data-qa='{fieldname}']").FillAsync(value);
    }

    private async Task UploadFile(string selector, string filepath)
    {
        await _page.Locator(selector).SetInputFilesAsync(filepath);
    }

    public async Task FillContactData(ContactData data)
    {
        await FillInput("name", data.Name);
        await FillInput("email", data.Email);
        await FillInput("subject", data.Subject);
        await FillInput("message", data.Message);
        await UploadFile("input[type='file']", data.FilePath);
    }

    public async Task SubmitContactUs()
    {
        var submit = _page.Locator("[data-qa='submit-button']");
        await _page.WaitForSelectorAsync("[data-qa='submit-button']");
        await submit.ClickAsync(new() { Force = true });
    }
}