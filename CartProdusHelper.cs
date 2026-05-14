using Microsoft.Playwright;

namespace QA_Quest;

public class CartProduct
{
    public string Name { get; set; } = "";
    public string Price { get; set; } = "";
    public string Quantity { get; set; } = "";
    public string TotalPrice { get; set; } = "";
    
}

public class CartProductHelper
{
    private readonly IPage _page;

    public CartProductHelper(IPage page)
    {
        _page = page;
    }

    public async Task<CartProduct> GetProductInfo(string productId)
    {
        var product = _page.Locator($"#product-{productId}");

        return new CartProduct
        {
            Name = productId,
            Price = await product.Locator(".cart_price p").InnerTextAsync(),
            Quantity = await product.Locator(".cart_quantity button").InnerTextAsync(),
            TotalPrice = await product.Locator(".cart_total_price").InnerTextAsync()
        };
    }
}