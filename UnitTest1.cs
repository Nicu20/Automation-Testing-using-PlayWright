using System.Formats.Tar;

namespace QA_Quest;
using Microsoft.Playwright;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class Tests : PageTest
{
    [SetUp]
    public async Task BlockAds()
    {
        await Page.RouteAsync("**/*", async route =>
        {
            var url = route.Request.Url;
            if (url.Contains("doubleclick", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("googlesyndication", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("googleadservices", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("/ads", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("adservice", StringComparison.OrdinalIgnoreCase))
            {
                await route.AbortAsync();
                return;
            }
            await route.ContinueAsync();
        });
    }

    [Test]
    public async Task Register_User()
    {
        await Page.GotoAsync("https://automationexercise.com");

        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("New User Signup!")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Name").FillAsync("Ana Maria");
        
        var signUpSection = Page.Locator("form").Filter(new() { HasText = "Signup" });
        await signUpSection.GetByPlaceholder("Email Address").FillAsync("anamaria12@gmail.com");

        var signupBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Signup" });
        if(await signupBtn.IsVisibleAsync())
            await signupBtn.ClickAsync();
        
        await Expect(Page.Locator("b").GetByText("Enter Account Information")).ToBeVisibleAsync();

        await Page.GetByLabel("Mr.").CheckAsync();
        await Page.GetByLabel("password").FillAsync("Anamaria1234567");
        await Page.Locator("#days").SelectOptionAsync("15");
        await Page.Locator("#months").SelectOptionAsync("July");
        await Page.Locator("#years").SelectOptionAsync("2002");
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Sign up for our newsletter!" }).CheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Receive special offers from our partners!" }).CheckAsync();
        
        var singupPage = new SignUpHelper(Page);
        var user = new RegistrationData
        {
            FirstName = "Ana",
            LastName = "Maria",
            Company = "Test Srl",
            Address = "123 Main Street",
            Address2 = "124 Main Street",
            Country = "Canada",
            State = "Washington",
            City = "Washington",
            ZipCode = "12345",
            MobileNumber = "123456789"
        };
        await singupPage.FillRegistrationForm(user);
        await singupPage.Submit();
        
        await Expect(Page.Locator("b").GetByText("Account Created!")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Continue" }).ClickAsync();

        var closeBtn = Page.Locator("iframe[name=\"aswift_2\"]").ContentFrame
            .GetByRole(AriaRole.Button, new() { Name = "Close ad" });
        if(await closeBtn.IsVisibleAsync())
            await closeBtn.ClickAsync();

        await Expect(Page.Locator("a").GetByText("Logged in as")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Delete Account" }).ClickAsync();

        await Expect(Page.Locator("b").GetByText("Account Deleted!")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Continue" }).ClickAsync();
    }

    [Test]
    public async Task CreateUser()
    {
        await Page.GotoAsync("https://automationexercise.com");

        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("New User Signup!")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Name").FillAsync("Ana Maria");
        
        var signUpSection = Page.Locator("form").Filter(new() { HasText = "Signup" });
        await signUpSection.GetByPlaceholder("Email Address").FillAsync("anamaria12@gmail.com");

        var signupBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Signup" });
        if(await signupBtn.IsVisibleAsync())
            await signupBtn.ClickAsync();
        
        await Expect(Page.Locator("b").GetByText("Enter Account Information")).ToBeVisibleAsync();

        await Page.GetByLabel("Mr.").CheckAsync();
        await Page.GetByLabel("password").FillAsync("Anamaria1234567");
        await Page.Locator("#days").SelectOptionAsync("15");
        await Page.Locator("#months").SelectOptionAsync("July");
        await Page.Locator("#years").SelectOptionAsync("2002");
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Sign up for our newsletter!" }).CheckAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "Receive special offers from our partners!" }).CheckAsync();
        
        var singupPage = new SignUpHelper(Page);
        var user = new RegistrationData
        {
            FirstName = "Ana",
            LastName = "Maria",
            Company = "Test Srl",
            Address = "123 Main Street",
            Address2 = "124 Main Street",
            Country = "Canada",
            State = "Washington",
            City = "Washington",
            ZipCode = "12345",
            MobileNumber = "123456789"
        };
        await singupPage.FillRegistrationForm(user);
        await singupPage.Submit();
        
        await Expect(Page.Locator("b").GetByText("Account Created!")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Continue" }).ClickAsync();

        var closeBtn = Page.Locator("iframe[name=\"aswift_2\"]").ContentFrame
            .GetByRole(AriaRole.Button, new() { Name = "Close ad" });
        if(await closeBtn.IsVisibleAsync())
            await closeBtn.ClickAsync();
    }
    
    [Test]
    public async Task Login_User_Correctly()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("Login to your account")).ToBeVisibleAsync();
        
        var logInSection = Page.Locator("form").Filter(new() { HasText = "Login" });
        await logInSection.GetByPlaceholder("Email Address").FillAsync("anamaria12@gmail.com");
        
        await Page.Locator($"[data-qa='login-password']").FillAsync("Anamaria1234567");
        
        await Page.GetByRole(AriaRole.Button, new() {Name = "Login"}).ClickAsync();
        
        await Expect(Page.Locator("a").GetByText("Logged in as")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Delete Account" }).ClickAsync();

        await Expect(Page.Locator("b").GetByText("Account Deleted!")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Login_User_Incorrectly()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("Login to your account")).ToBeVisibleAsync();
        
        var logInSection = Page.Locator("form").Filter(new() { HasText = "Login" });
        await logInSection.GetByPlaceholder("Email Address").FillAsync("anamaria13@gmail.com");
        
        await Page.Locator($"[data-qa='login-password']").FillAsync("Anamaria12345");
        
        await Page.GetByRole(AriaRole.Button, new() {Name = "Login"}).ClickAsync();
        
        await Expect(Page.Locator("p").GetByText("Your email or password is incorrect!")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Logout_User()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();

        await Expect(Page.Locator("h2").GetByText("Login to your account")).ToBeVisibleAsync();
        
        var logInSection = Page.Locator("form").Filter(new() { HasText = "Login" });
        await logInSection.GetByPlaceholder("Email Address").FillAsync("anamaria12@gmail.com");
        
        await Page.Locator($"[data-qa='login-password']").FillAsync("Anamaria1234567");
        
        await Page.GetByRole(AriaRole.Button, new() {Name = "Login"}).ClickAsync();
        
        await Expect(Page.Locator("a").GetByText("Logged in as")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() {Name = "Logout" }).ClickAsync();

        await Assertions.Expect(Page).ToHaveURLAsync("https://automationexercise.com/login");
        
        await Expect(Page.Locator("h2").GetByText("Login to your account")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Register_User_That_Exists()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" }).ClickAsync();

        await Expect(Page.Locator("h2").GetByText("New User Signup!")).ToBeVisibleAsync();
        
        await Page.GetByPlaceholder("Name").FillAsync("Ana Maria");
        
        var signUpSection = Page.Locator("form").Filter(new() { HasText = "Signup" });
        await signUpSection.GetByPlaceholder("Email Address").FillAsync("anamaria12@gmail.com");
        
        var signupBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Signup" });
        if(await signupBtn.IsVisibleAsync())
            await signupBtn.ClickAsync();
        
        await Expect(Page.Locator("p").GetByText("Email Address already exist!")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Contact_Us_Form()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        var acceptBtn = Page.GetByRole(AriaRole.Button, new() { Name = "Consent" });
        if(await acceptBtn.IsVisibleAsync())
            await acceptBtn.ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Contact us" }).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("Get In Touch")).ToBeVisibleAsync();
        
        var contactInfo = new ContactUsHelper(Page);
        var form = new ContactData
        {
            Name = "Maria",
            Email = "anamaria12@gmail.com",
            Subject = "Test",
            Message = "This is a test message, do not respond!",
            FilePath = "C:\\Users\\nicua\\Downloads\\QA Manual and Automation.docx"
        };

        await contactInfo.FillContactData(form);
        IDialog? capturedDialog = null;
        Page.Dialog += async (_, dialog) =>
        {
            capturedDialog = dialog;
            await dialog.AcceptAsync();
        };
        await contactInfo.SubmitContactUs();

        var successMessage = Page.Locator(".status.alert.alert-success");
        await Expect(successMessage).ToContainTextAsync("Success! Your details have been submitted successfully.");

        await Page.GetByRole(AriaRole.Link, new() { Name = " Home" }).ClickAsync();

        foreach (var frame in Page.Frames)
        {
            var btn = frame.GetByRole(AriaRole.Button, new() { Name = "Close ad" });
            if (await btn.IsVisibleAsync(new() { Timeout = 1000 }))
            {
                await btn.ClickAsync();
                break;
            }
        }

        await Assertions.Expect(Page).ToHaveURLAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Test_Case_Page()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = "Test Cases" }).ClickAsync();
        
        await Expect(Page.Locator("b").GetByText("Test Cases")).ToBeVisibleAsync();
    }

    [Test]
    public async Task All_Products_Detail_Page()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "Products"}).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("All Products")).ToBeVisibleAsync();
        
        await Expect(Page.Locator(".features_items")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "View Product"}).First.ClickAsync();

        var productPage = new ProductHelper(Page);
        var productDetails = await productPage.GetProductInfo();
        
        Assert.That(productDetails.Name, Is.EqualTo("Blue Top"));
        Assert.That(productDetails.Price, Does.Contain("500"));
        Assert.That(productDetails.Availability, Does.Contain("In Stock"));
        Assert.That(productDetails.Condition, Does.Contain("New"));
        Assert.That(productDetails.Brand, Does.Contain("Polo"));
        Assert.That(productDetails.Category, Does.Contain("Women > Tops"));
    }

    [Test]
    public async Task Search_Product()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Products" }).ClickAsync();

        await Expect(Page.Locator("h2").GetByText("All Products")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Search Product").FillAsync("dress");
        await Page.Locator("#submit_search").ClickAsync();

        await Expect(Page.Locator("h2").GetByText("Searched Products")).ToBeVisibleAsync();

        await Assertions.Expect(Page.Locator(".features_items")).ToBeVisibleAsync();

        var products = Page.Locator(".features_items .col-sm-4");
        var count = await products.CountAsync();

        Assert.That(count, Is.GreaterThan(0));

        for (int i = 0; i < count; i++)
        {
            await Assertions.Expect(products.Nth(i)).ToBeVisibleAsync();
        }

    }

    [Test]
    public async Task Subscription_Home_Page()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("p").GetByText("Get the most recent updates from ")).ToBeVisibleAsync();
        await Assertions.Expect(Page).ToHaveURLAsync("https://automationexercise.com");

        await Page.Locator("#footer").ScrollIntoViewIfNeededAsync();
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Your email address").FillAsync("anamaria12@gmail.com");
        await Page.Locator("#subscribe").ClickAsync();
        
        await Expect(Page.GetByText("You have been successfully")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Subscription_Cart_Page()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("p").GetByText("Get the most recent updates from ")).ToBeVisibleAsync();
        await Assertions.Expect(Page).ToHaveURLAsync("https://automationexercise.com");

        await Page.GetByRole(AriaRole.Link, new() { Name = " Cart" }).ClickAsync();
        
        await Page.Locator("#footer").ScrollIntoViewIfNeededAsync();
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Your email address").FillAsync("anamaria12@gmail.com");
        await Page.Locator("#subscribe").ClickAsync();
        
        await Expect(Page.GetByText("You have been successfully")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Add_Products()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Products" }).ClickAsync();
        
        await Page.GetByText("Add to cart").First.ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Continue Shopping" }).ClickAsync();

        await Page.GetByText("Add to cart").Nth(2).ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }).ClickAsync();

        var products = Page.Locator("tr[id^='product-']");
        var count = await products.CountAsync();

        Assert.That(count, Is.EqualTo(2));

        for (int i = 0; i < count; i++)
        {
            await Assertions.Expect(products.Nth(i)).ToBeVisibleAsync();
        }

        var cart = new CartProductHelper(Page);

        var product1 = await cart.GetProductInfo("1");
        var product2 = await cart.GetProductInfo("2");
        
        Assert.That(product1.Price, Is.EqualTo("Rs. 500"));
        Assert.That(product1.Quantity, Is.EqualTo("1"));
        Assert.That(product1.TotalPrice, Is.EqualTo("Rs. 500"));
        
        Assert.That(product2.Price, Is.EqualTo("Rs. 400"));
        Assert.That(product2.Quantity, Is.EqualTo("1"));
        Assert.That(product2.TotalPrice, Is.EqualTo("Rs. 400"));
    }

    [Test]
    public async Task Product_Quantity()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "Products"}).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("All Products")).ToBeVisibleAsync();
        
        await Expect(Page.Locator(".features_items")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "View Product"}).First.ClickAsync();

        var productPage = new ProductHelper(Page);
        var productDetails = await productPage.GetProductInfo();
        
        Assert.That(productDetails.Name, Is.EqualTo("Blue Top"));
        Assert.That(productDetails.Price, Does.Contain("500"));
        Assert.That(productDetails.Availability, Does.Contain("In Stock"));
        Assert.That(productDetails.Condition, Does.Contain("New"));
        Assert.That(productDetails.Brand, Does.Contain("Polo"));
        Assert.That(productDetails.Category, Does.Contain("Women > Tops"));

        await Page.Locator("#quantity").FillAsync("4");

        await Page.Locator("button.cart").ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }).ClickAsync();
        
        var cart = new CartProductHelper(Page);

        var product1 = await cart.GetProductInfo("1");
        Assert.That(product1.Quantity, Is.EqualTo("4"));
    }

    [Test]
    public async Task Remove_Product_From_Cart()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "Products" }).ClickAsync();
        
        await Page.GetByText("Add to cart").First.ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Continue Shopping" }).ClickAsync();

        await Page.GetByText("Add to cart").Nth(2).ClickAsync();
        
        await Page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }).ClickAsync();

        var products = Page.Locator("tr[id^='product-']");
        var count = await products.CountAsync();

        Assert.That(count, Is.EqualTo(2));

        for (int i = 0; i < count; i++)
        {
            await Assertions.Expect(products.Nth(i)).ToBeVisibleAsync();
        }

        await Page.Locator(".cart_quantity_delete").First.ClickAsync();
        
        count = await products.CountAsync();

        Assert.That(count, Is.EqualTo(1));
    }

    [Test]
    public async Task Add_Review()
    {
        await Page.GotoAsync("https://automationexercise.com");
        
        await Expect(Page.Locator("h2").GetByText("Subscription")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "Products"}).ClickAsync();
        
        await Expect(Page.Locator("h2").GetByText("All Products")).ToBeVisibleAsync();
        
        await Expect(Page.Locator(".features_items")).ToBeVisibleAsync();
        
        await Page.GetByRole(AriaRole.Link, new(){Name = "View Product"}).First.ClickAsync();

        await Page.Locator("a").GetByText("Write your Review").IsVisibleAsync();

        await Page.GetByPlaceholder("Your Name").FillAsync("Ana Maria");
        await Page.Locator("#email").FillAsync("anamaria12@gmail.com");
        await Page.GetByPlaceholder("Add Review Here!").FillAsync("Test text will be provided!");
        
        await Page.Locator("#button-review").ClickAsync();
        
        await Assertions.Expect(Page.GetByText("Thank you for your review.")).ToBeVisibleAsync();
    }
}