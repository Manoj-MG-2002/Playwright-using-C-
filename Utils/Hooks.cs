using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using OrangeHRM.Reports;
using OrangeHRM.TestPages;
using Reqnroll;
using Reqnroll.BoDi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OrangeHRM.Utils
{
    [Binding]
    public class Hooks
    {
        public static IPage Page;
        public IPlaywright playwright;
        public IBrowser browser;
        public static IBrowserContext context;

        private static ExtentReports extent;
        private static ExtentTest feature;
        private static ExtentTest scenario;
        public static ExtentTest Scenario => scenario; // scenario is your ExtentTest



        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            extent = ExtentReportManager.GetExtent();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            feature = extent.CreateTest(featureContext.FeatureInfo.Title);
        }


        [BeforeScenario]
        public async Task BeforeScenario(ScenarioContext scenarioContext)
        {
            scenario = feature.CreateNode(scenarioContext.ScenarioInfo.Title);

            playwright = await Playwright.CreateAsync();
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            var videoDir = Path.Combine(projectRoot, "Reports", "Videos");

            context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = videoDir,
                RecordVideoSize = new RecordVideoSize
                {
                    Width = 1280,
                    Height = 720
                }
            });
            Page = await context.NewPageAsync();

        }


        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            var stepText = scenarioContext.StepContext.StepInfo.Text;

            if (scenarioContext.TestError == null)
            {
                scenario.CreateNode(stepType, stepText).Pass("Passed");
            }
            else
            {
                scenario.CreateNode(stepType, stepText)
                        .Fail(scenarioContext.TestError.Message);
            }
        }



        [AfterScenario]
        public async Task AfterScenario()
        {
            var videoPath = Page.Video?.PathAsync();
            await context.CloseAsync();
            if (videoPath != null)
            {
                var path = await videoPath;
                Hooks.Scenario.Info("Test execution video recorded").AddScreenCaptureFromPath(path);
            }
            await context.CloseAsync();
            await browser.CloseAsync();
            playwright.Dispose();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ExtentReportManager.GetExtent().Flush();
        }

    }
}
