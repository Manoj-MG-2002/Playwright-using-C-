using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Reports.Screenshots;
using OrangeHRM.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OrangeHRM.TestPages
{
    public class FeatureContextPages:PageTest
    {
        public readonly IPage page;

        public IBrowserContext context => Hooks.context;
        private readonly FeatureContext featureContext;

        public FeatureContextPages(FeatureContext featureContext)
        {
            page = Hooks.Page;
            this.featureContext = featureContext;
        }


        public async Task GotoURL()
        {
            await page.GotoAsync("http://192.168.1.194/hesk370beta1/admin/index.php?a=logout&token=7bd7cffc694b55e11b40c6246a2d7cc80588e50c");
        }

        public async Task EnterValidCredentials()
        { 
                await page.Locator("input[name ='user']").FillAsync("admin");

                await page.Locator("input[name ='pass']").FillAsync("12345678");

        }

        public async Task ClickLoginButton()
        {
            
                await page.Locator("button:has-text('Click here to login')").ClickAsync();
                await page.WaitForTimeoutAsync(5000);

        }

        public async Task DashBoard()
        {
            await page.WaitForURLAsync("http://192.168.1.194/hesk370beta1/admin/admin_main.php");
            await Expect(page.Locator("a:has-text('Create New Ticket')")).ToBeVisibleAsync();
        }
        public async Task GotoTicketForm()
        {
            await page.GotoAsync("http://192.168.1.194/hesk370beta1/index.php?category=1&a=add");
        }

        public async Task SubmitSupportTicket(string name, string email, string subject, string message)
        {
            featureContext.Add("nameInTable", name); 
            featureContext["subjectInHeader"] = subject;
            
            await page.Locator("//input[@name='name']").PressSequentiallyAsync(name, new() { Delay = 100 });
            await page.Locator("//input[@name ='email']").PressSequentiallyAsync(email, new() { Delay = 100 });

            await page.Locator(".select-priority .label").ClickAsync();
            await page.Locator(".select-priority .dropdown-list li", new() { HasText = "Medium" }).ClickAsync();

            await page.Locator("//input[@name='subject']").PressSequentiallyAsync(subject, new() { Delay = 100 });
            await page.Locator("//textarea[@name='message']").PressSequentiallyAsync(message, new() { Delay = 100 });

            await page.Locator("button:has-text('Submit Ticket')").ClickAsync();


        }

        public async Task StoreTrackingID()
        {
            await Expect(page.Locator("b:has-text('Ticket submitted')")).ToBeVisibleAsync();

            var trackingID = await page.Locator(".notification.green .font-weight-bold").InnerTextAsync();
            featureContext["TrackingId"] = trackingID;
            TestContext.WriteLine($"Tracking ID stored: {trackingID}");
        }

        //Using a TrackID search for supportTicket
        public async Task GotoTickets()
        {
            await page.Locator("[data-value='trackid']").ClickAsync();
            await page.Locator(".option.selected", new() { HasText = "Tracking ID" }).ClickAsync();

            
        }

        public async Task EnterTrackID()
        {
            
            string trackingId = featureContext.Get<string>("TrackingId");
            await page.Locator("//input[@name ='q']").FillAsync(trackingId);

            await page.Locator("//button[@id='findticket']").ClickAsync();

            await page.WaitForTimeoutAsync(5000);
            
        }

        public async Task NameDisplayCorrectly()
        {
            string trackingId = featureContext.Get<string>("TrackingId");
            string nameInTable = featureContext.Get<string>("nameInTable");
            string subjectInHeader = featureContext.Get<string>("subjectInHeader");
            await Expect(page.Locator("//table[@id='default-table']")).ToBeVisibleAsync();
            //var ticketTable = page.Locator("#default-table td", new() { HasText = nameInTable });
            var ticketRow = page.Locator("#default-table tr").Filter(new() { HasText = nameInTable }).Filter(new() { HasText = trackingId });
            TestContext.WriteLine("Ticket is in the list: "+nameInTable+" , "+trackingId);
            await ticketRow.IsVisibleAsync();
            await ticketRow.Locator("a.link", new() { HasText = trackingId }).ClickAsync();
            await Expect(page.Locator(".ticket__body h3", new() { HasText = subjectInHeader })).ToBeVisibleAsync();
            TestContext.WriteLine("Entered into ticket :" + subjectInHeader);

            featureContext.Remove("TrackingId");
            TestContext.WriteLine("Tracking ID removed");
            featureContext.Remove("nameInTable");
            TestContext.WriteLine("Name removed");
            featureContext.Remove("subjectInHeader");
            TestContext.WriteLine("Subject removed");





        }
    }
}
