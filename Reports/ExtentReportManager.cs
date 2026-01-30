using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrangeHRM.Reports
{
    public class ExtentReportManager
    {
        private static ExtentReports? extent;

        public static ExtentReports GetExtent()
        
           {
           if (extent == null)
            {
                string timeStamp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
                var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
                var reportsDir = Path.Combine(projectRoot, "Reports");
                if (!Directory.Exists(reportsDir))
                {
                    Directory.CreateDirectory(reportsDir);
                }


                var reportPath = Path.Combine(reportsDir, $"ExtentReport_{timeStamp}.html");
                Console.WriteLine("Extent Report Path: " + reportPath);
                var htmlFile = new ExtentSparkReporter(reportPath);

                extent = new ExtentReports();
                extent.AttachReporter(htmlFile);

                extent.AddSystemInfo("Project", "OrangeHRM");
                extent.AddSystemInfo("Tester", "Manoj");
                extent.AddSystemInfo("Framework", "Playwright + Reqnroll");

            }
                return extent;

        }

    }
}
