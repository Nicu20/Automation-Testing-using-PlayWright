using Microsoft.Playwright;
namespace QA_Quest;

public class ProductInfo
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Price { get; set; } = "";
    public string Availability { get; set; } = "";
    public string Condition { get; set; } = "";
    public string Brand { get; set; } = "";
}

public class ProductHelper
{
    private readonly IPage _page;

    public ProductHelper(IPage page)
    {
        _page = page;
    }

    public async Task<ProductInfo> GetProductInfo()
    {
        var productInfo = _page.Locator(".product-information");
        var paragraphs = productInfo.Locator("p");

        return new ProductInfo
        {
            Name = await productInfo.Locator("h2").InnerTextAsync(),
            Category = await paragraphs.Nth(0).InnerTextAsync(),
            Availability = await paragraphs.Nth(1).InnerTextAsync(),
            Condition = await paragraphs.Nth(2).InnerTextAsync(),
            Brand = await paragraphs.Nth(3).InnerTextAsync(),
            Price = await productInfo.Locator("span span").InnerTextAsync()
        };
    }
    
}