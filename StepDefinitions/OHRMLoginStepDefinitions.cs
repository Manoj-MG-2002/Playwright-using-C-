using Microsoft.VisualBasic;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using NUnit.Framework;
using OrangeHRM.TestPages;
using Reqnroll;
using System;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OrangeHRM.StepDefinitions
{
    [Binding]
    public class OHRMLoginStepDefinitions
    {
        readonly Pages pages;

        public OHRMLoginStepDefinitions(Pages pages)
        {
            this.pages = pages;
        }


        [Given("the user is on the login page")]
        public async Task GivenTheUserIsOnTheLoginPage()
        {
            await pages.GotoURL();
        }

        [When("the user enters the valid credentials")]
        public async Task WhenTheUserEntersTheValidCredentials()
        {
            await pages.EnterValidCredentials();
        }

        [When("click the login button")]
        public async Task WhenClickTheLoginButton()
        {
            await pages.ClickLoginButton();
        }


        [Then("they should be redirected into dashboard page")]
        public async Task ThenTheyShouldBeRedirectedIntoDashboardPage()
        {
            await pages.DashBoard();
        }

        //Adding new User

        [Given("the user navigates to Customers tab in LeftSideMenu")]
        public async Task GivenTheUserNavigatesToCustomersTabInLeftSideMenu()
        {
            await pages.DashBoard();
            await pages.GotoCustomerTab();
        }


      

        [When("the user clicks the New Customer button and enter valid details {string} and {string} and Click Create user")]
        public async Task WhenTheUserClicksTheNewCustomerButtonAndEnterValidDetailsAndAndClickCreateUser(string userName, string email)
        {
            await pages.AddNewUser(userName, email);
        }



        [Then("verify that the added customer is displayed in the list")]
        public async Task ThenVerifyThatTheAddedCustomerIsDisplayedInTheList()
        {
            await pages.VerifyItsAdded();
        }

        

        


        //Edit UserName
       
        [Given("the user add the userDetails {string} and {string} using Add User button")]
        public async Task GivenTheUserAddTheUserDetailsAndUsingAddUserButton(string name, string email)
        {
            await pages.DashBoard();
            await pages.GotoCustomerTab();
            await pages.AddNewUser(name, email);
            await pages.VerifyItsAdded();
        }

        [When("the user clicks the edit option for specific userDetails {string} and {string}")]
        public async Task WhenTheUserClicksTheEditOptionForSpecificUserDetailsAnd(string name, string mail)
        {
            await pages.EditButton(name,mail);
        }


        [Then("the Edit form will appear with existing user details")]
        public async Task ThenTheEditFormWillAppearWithExistingUserDetails()
        {
            await pages.EditPageVisible();
        }


        [Then("after updating the changes ,user details should reflect with correct changes {string} to {string} and {string} to {string}  in the userList")]
        public async Task ThenAfterUpdatingTheChangesUserDetailsShouldReflectWithCorrectChangesToAndToInTheUserList(string name, string newName, string mail, string newMail)
        {
            await pages.EditUser(name, newName, mail, newMail); 
        }

        [Given("the user add the userDetails {string} and {string} using Add User button for deleting purpose")]
        public async Task GivenTheUserAddTheUserDetailsAndUsingAddUserButtonForDeletingPurpose(string name, string email)
        {
            await pages.DashBoard();
            await pages.GotoCustomerTab();
            await pages.AddNewUser(name, email);
            await pages.VerifyItsAdded();
        }


        [When("the user clicks the delete option for specific userDetails {string} and {string}")]
        public async Task WhenTheUserClicksTheDeleteOptionForSpecificUserDetailsAnd(string name, string email)
        {
            
            await pages.DeleteUser(name, email);
        }

        [Then("the User details will be successfully deleted")]
        public async Task ThenTheUserDetailsWillBeSuccessfullyDeleted()
        {
            await pages.ConfrimDeletion();
        }

        //File Download

        [Given("the user navigates to Import Customers page")]
        public async Task GivenTheUserNavigatesToImportCustomersPage()
        {
            await pages.DashBoard();
            await pages.GotoCustomerTab();
            await pages.NavigateToImportCustomer();
        }

        [When("the user clicks the downloadable hyperlink")]
        public async Task WhenTheUserClicksTheDownloadableHyperlink()
        {
            await pages.ClickDownload();
        }

        [Then("the file should be downloaded")]
        public async Task ThenTheFileShouldBeDownloaded()
        {
            
        }

        //Create a Ticket
        [Given("the user navigates to dashboard and click the Create Ticket button and navigates to ticket insertion page")]
        public async Task GivenTheUserNavigatesToDashboardAndClickTheCreateTicketButton()
        {
            await pages.DashBoard();
            await pages.ClickCreateTicket();
        }


        private string GetFutureDate(int daysFromToday)
        {
            return DateTime.Now.AddDays(daysFromToday).ToString("dd/MM/yyyy"); 
        }


        [When("the user insert a ticket with valid inputs {string},{string} {string},{string},{string},{string},{string} and submit the ticket")]
        public async Task WhenTheUserInsertATicketWithValidInputsAndSubmitTheTicket(string name, string email, string followerName, string followerEmail, string subject, string message, string dueDate)
        {
            int days = int.Parse(dueDate);
            string calculatedDueDate = GetFutureDate(days);
            TestContext.WriteLine(calculatedDueDate);
            await pages.InsertNewTicket(name, email, followerName, followerEmail, subject, message, calculatedDueDate);
        }






        [Then("the ticket should be successfully submitted")]
        public void ThenTheTicketShouldBeSuccessfullySubmitted()
        {
            
        }



    }
}
