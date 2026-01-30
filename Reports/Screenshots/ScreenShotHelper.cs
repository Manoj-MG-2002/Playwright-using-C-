using AventStack.ExtentReports;
using Microsoft.Playwright;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrangeHRM.Reports.Screenshots
{
    public class ScreenShotHelper
    {
        public static async Task CaptureAndAttachAsync(IPage page, ExtentTest test , string screenShotName)
        {
            var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            var screenShotPath = Path.Combine(projectRoot, "Reports", "Screenshots");
            var filePath = Path.Combine(screenShotPath, $"{screenShotName}_{ DateTime.Now:yyyyMMdd_HHmmss}.png");
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = filePath,
                FullPage = true,
            });

            test.Pass("Dashboard Loaded Successfully").AddScreenCaptureFromPath(filePath);
        }
    }
}
