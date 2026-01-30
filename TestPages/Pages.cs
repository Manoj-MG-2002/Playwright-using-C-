using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Internal;
using OrangeHRM.Utils;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OrangeHRM.TestPages
{
    public class Pages:PageTest
    {
        public readonly IPage page;
        public IBrowserContext context => Hooks.context;
        public static Task<IDownload> downloadPromise;


        string nameInTable;
        string mailInTable;

        public Pages()
        {
            page = Hooks.Page;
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

        //Adding a new User

        public async Task GotoCustomerTab()
        {
            await page.Locator("a:has-text('Users')").ClickAsync();
            await page.Locator("a:has-text('Customers')").ClickAsync();
        }

        public async Task AddNewUser(string username,string mail)
        {
            mailInTable = mail;
            await page.Locator("button:has-text('New Customer')").ClickAsync();
            await Expect(page.Locator("span:has-text('Add new user')")).ToBeVisibleAsync();

            await page.Locator("input[name ='name']").FillAsync(username);
            await page.Locator("input[name ='email']").FillAsync(mail);
            await page.WaitForTimeoutAsync(10000);

            await page.Locator("button[data-action ='save']").ClickAsync();
        }

        public async Task VerifyItsAdded()
        {
            await Expect(page.Locator("b:has-text('Success')")).ToBeVisibleAsync();
            TestContext.WriteLine("User Successfully added");
            await page.WaitForTimeoutAsync(5000);
            
            var emailCell = page.Locator("#default-table td").GetByText(mailInTable, new() { Exact = true });
            await Expect(emailCell).ToBeVisibleAsync();


        }

        //Edit UserDetails
        public async Task EditButton(string username , string mail)
        {
            var emailCell = page.Locator("#default-table tr" ,new() {HasText = mailInTable });
            TestContext.WriteLine("Located");
            //var emailRow =  emailCell.Locator("#default-table tr");
            //TestContext.WriteLine(emailRow);
            await emailCell.Locator("a[title = 'Edit']").ClickAsync();
            await page.WaitForTimeoutAsync(10000);

        }

        public async Task EditPageVisible()
        {
            await Expect(page.Locator("span:has-text('Editing')")).ToBeVisibleAsync();
        }

        public async Task EditUser(string name ,string newName , string mail , string newMail)
        {
            string currentName =  await page.Locator("//input[@name='name']").InputValueAsync();
            if (currentName.Equals(name))
            {
                await page.Locator("//input[@name='name']").ClearAsync();
                await page.Locator("//input[@name='name']").FillAsync(newName);
                await page.WaitForTimeoutAsync(10000);

            }

            string currentMail = await page.Locator("//input[@name='email']").InputValueAsync();
            if (currentMail.Equals(mail))
            {
                await page.Locator("//input[@name='email']").ClearAsync();
                await page.Locator("//input[@name='email']").FillAsync(newMail);
                await page.WaitForTimeoutAsync(10000);

            }
            await page.Locator("button:has-text('Save Changes')").ClickAsync();
            await Expect(page.Locator("b:has-text('Success')")).ToBeVisibleAsync();
            await page.WaitForTimeoutAsync(10000);

        }

        public async Task DeleteUser(string name , string mail)
        {
            var emailCell = page.Locator("#default-table tr", new() { HasText = mail });
            TestContext.WriteLine("Located");
            //var emailRow =  emailCell.Locator("#default-table tr");
            //TestContext.WriteLine(emailRow);
            await emailCell.Locator("//a[@class = 'delete tooltip']").ClickAsync();
            await page.WaitForTimeoutAsync(5000);
            var modal = page.Locator(".modal__body:visible");
            await Expect(modal).ToBeVisibleAsync();
            await Expect(modal.Locator("h3")).ToHaveTextAsync("Confirm Deletion");
            await modal.Locator("button:has-text('Delete')").ClickAsync();

        }

        public async Task ConfrimDeletion()
        {
            await Expect(page.Locator("b:has-text('Success')")).ToBeVisibleAsync();

        }

        //File Download
        public async Task NavigateToImportCustomer()
        {
            await page.Locator("a:has-text('Import Customers')").ClickAsync();
        }

        public async Task ClickDownload()
        {
            await Expect(page.Locator("h2:has-text('Import Customers')")).ToBeVisibleAsync();
            downloadPromise = page.WaitForDownloadAsync();
            await page.Locator("a:has-text('US-style CSV file with columns separated by ,')").ClickAsync();
        }

        public async Task ConfirmDownload()
        {
            var download = await downloadPromise;
            var path = Path.Combine(Directory.GetCurrentDirectory(), download.SuggestedFilename);
            await download.SaveAsAsync(path);
        }

        //Create New Ticket
        public async Task ClickCreateTicket()
        {
            await page.Locator("a:has-text('Create New Ticket')").ClickAsync();
            

            await page.Locator("//select[@name='category']").SelectOptionAsync(new SelectOptionValue { Label = "General" },
            new LocatorSelectOptionOptions { Force = true });

            await Expect(page.Locator("//select[@name='category']")).ToHaveTextAsync("General");

            await page.Locator("button:has-text('Click to continue')").ClickAsync();

            await Expect(page.Locator("h3:has-text('Insert a new ticket')")).ToBeVisibleAsync();
        }

        public async Task InsertNewTicket(string name, string email, string followerName, string followerEmail, string subject, string message,string dueDate)
        {
            var newCust = page.Locator("a").GetByText("[New Customer]");
            await Expect(newCust).ToBeVisibleAsync();   
            await newCust.ClickAsync();
            await Expect(page.Locator("h3:has-text('New Customer')")).ToBeVisibleAsync();

            //await page.Locator("input[name='name']").FillAsync(name);
            await page.Locator("input[name='name']").PressSequentiallyAsync(name, new() { Delay = 100 });

            // await page.Locator("input[name='email']").FillAsync(email);
            await page.Locator("input[name='email']").PressSequentiallyAsync(email, new() { Delay = 100 });            
            var saveButton = page.Locator("a:has-text('Save')");
            await Expect(saveButton).ToBeVisibleAsync();
            await Expect(saveButton).Not.ToHaveClassAsync(new Regex("disabled"));
            await saveButton.ClickAsync();

            var newFollower = page.Locator("a").GetByText("[New Follower]");
            await Expect(newFollower).ToBeVisibleAsync();
            await newFollower.ClickAsync();
            await Expect(page.Locator("h3:has-text('New Follower')")).ToBeVisibleAsync();

            //await page.Locator("input[name='name']").FillAsync(name);
            await page.Locator("input[name='name']").PressSequentiallyAsync(followerName, new() { Delay = 100 });

            // await page.Locator("input[name='email']").FillAsync(email);
            await page.Locator("input[name='email']").PressSequentiallyAsync(followerEmail, new() { Delay = 100 });
            var saveButton1 = page.Locator("a:has-text('Save')");
            await Expect(saveButton1).ToBeVisibleAsync();
            await Expect(saveButton1).Not.ToHaveClassAsync(new Regex("disabled"));
            await saveButton1.ClickAsync();



            //NewFollower

            // 1. Open the dropdown
            await page.Locator(".select-priority .label").ClickAsync();

            // 2. Click the option
            await page.Locator(".select-priority .dropdown-list li", new() { HasText = "Medium" }).ClickAsync();

            TestContext.WriteLine("Working priority");
           

            // 1. Open the dropdown
            await page.Locator("#ticket-status-div .label").ClickAsync();

            // 2. Click the option
            await page.Locator("#ticket-status-div .dropdown-list li", new() { HasText = "In Progress" }).ClickAsync();

            await page.WaitForTimeoutAsync(5000);

            await page.Locator("//input[@name ='subject']").FillAsync(subject);
            await page.Locator("//textarea[@name ='message']").FillAsync(message);



            await page.EvaluateAsync(@"(date) => {
            const input = document.querySelector('#due_date');
            input.value = date;
            input.dispatchEvent(new Event('input', { bubbles: true }));
            input.dispatchEvent(new Event('change', { bubbles: true }));
            input.blur(); }",dueDate);
           await Expect(page.Locator("#due_date")).ToHaveValueAsync(dueDate);
            TestContext.WriteLine("Date is setted :" + dueDate);


            await page.WaitForTimeoutAsync(2000);

            await page.Locator("button:has-text('Submit Ticket')").ClickAsync();

            await Expect(page.Locator("b:has-text('Success')")).ToBeVisibleAsync();


        }
    }
}
