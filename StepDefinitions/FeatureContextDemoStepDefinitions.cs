using Microsoft.Playwright;
using OrangeHRM.Reports.Screenshots;
using OrangeHRM.TestPages;
using OrangeHRM.Utils;
using Reqnroll;
using System;
using System.Threading.Tasks;

namespace OrangeHRM.StepDefinitions
{
    [Binding]
    public class FeatureContextDemoStepDefinitions
    {
        public readonly IPage page;

        readonly FeatureContextPages featureContextPages;
        public FeatureContextDemoStepDefinitions(FeatureContextPages featureContextPages)
        {
            page = Hooks.Page;
            this.featureContextPages = featureContextPages;

        }

        [Given("the user is on the login page for featureContext")]
        public async Task GivenTheUserIsOnTheLoginPageForFeatureContext()
        {
            await featureContextPages.GotoURL();
        }

        [When("the user enters the valid credentials for featureContext")]
        public async Task WhenTheUserEntersTheValidCredentialsForFeatureContext()
        {
            try
            {
                Hooks.Scenario.Info("Entering UserName and Password");
                await featureContextPages.EnterValidCredentials();

            }
            catch (Exception ex)
            {
                Hooks.Scenario.Fail("Failed to enter UserName and Password");
                Hooks.Scenario.Fail(ex.Message);
                throw;
            }

        }

        [When("click the login button for featureContext")]
        public async Task WhenClickTheLoginButtonForFeatureContext()
        {
            try
            {
                await featureContextPages.ClickLoginButton();
                Hooks.Scenario.Pass("Login button successfully clicked");

            }
            catch (Exception ex)
            {
                Hooks.Scenario.Fail("Unable to click login button");
                Hooks.Scenario.Fail(ex.Message);
                throw;
            }
        }

        [Then("they should be redirected into dashboard page for featureContext")]
        public async Task ThenTheyShouldBeRedirectedIntoDashboardPageForFeatureContext()
        {
            try
            {
                await featureContextPages.DashBoard();
                Hooks.Scenario.Pass("Successfully navigated to Dashboard");
                await ScreenShotHelper.CaptureAndAttachAsync(page, Hooks.Scenario, "Dashboard");

            }
            catch (Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);
            }
        }


        [Given("the user navigates to Support ticket form")]
        public async Task GivenTheUserNavigatesToSupportTicketForm()
        {
            try
            {
                await featureContextPages.GotoTicketForm();

            }catch(Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);
            }
        }

        [When("the user enters the valid inputs {string} ,{string},{string},{string} and submit the support ticket form")]
        public async Task WhenTheUserEntersTheValidInputsAndSubmitTheSupportTicketForm(string name, string email, string subject, string message)
        {
            try
            {
                await featureContextPages.SubmitSupportTicket(name, email, subject, message);

            }
            catch (Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);
            }
        }

        [Then("the respective Tracking ID should be generated and stored")]
        public async Task ThenTheRespectiveTrackingIDShouldBeGeneratedAndStored()
        {
            try
            {
                await featureContextPages.StoreTrackingID();

            }catch(Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);
            }
        }

        //Using trackID search
        [Given("the user navigates to tickets webpage")]
        public async Task GivenTheUserNavigatesToTicketsWebpage()
        {
            try
            {
                await featureContextPages.GotoTickets();

            }catch(Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);
            }
        }

        [When("the user enter the respective Tracking ID in the Search bar")]
        public async Task WhenTheUserEnterTheRespectiveTrackingIDInTheSearchBar()
        {
            try
            {
                await featureContextPages.EnterTrackID();

            }catch(Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);

            }
        }

        [Then("the Support ticket details should be display correctly")]
        public async Task ThenTheSupportTicketDetailsShouldBeDisplayCorrectly()
        {
            try
            {
                await featureContextPages.NameDisplayCorrectly();

            }catch(Exception ex)
            {
                Hooks.Scenario.Fail(ex.Message);

            }
        }

    }
}
