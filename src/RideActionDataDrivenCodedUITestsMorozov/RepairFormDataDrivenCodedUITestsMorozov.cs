using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UITesting;
using RideActionCodedUITestsMorozov;

namespace RideActionDataDrivenCodedUITestsMorozov
{
    [CodedUITest]
    public class RepairFormDataDrivenCodedUITestsMorozov
    {
        private ApplicationUnderTest appMorozov;
        private UIMapMorozov mapMorozov;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void StartApplicationMorozov()
        {
            string exePath = Environment.GetEnvironmentVariable("RIDEACTION_UI_EXE_Morozov");
            if (string.IsNullOrWhiteSpace(exePath))
                Assert.Inconclusive("Задайте переменную RIDEACTION_UI_EXE_Morozov с путем к RideActionWinFormsMorozov.exe");

            appMorozov = ApplicationUnderTest.Launch(exePath);
            mapMorozov = new UIMapMorozov();
        }

        [TestMethod]
        [DeploymentItem("UICasesMorozov.csv")]
        [DataSource(
            "Microsoft.VisualStudio.TestTools.DataSource.CSV",
            "|DataDirectory|\\UICasesMorozov.csv",
            "UICasesMorozov#csv",
            DataAccessMethod.Sequential)]
        public void CalculateTotal_CodedUI_FromCsv_Morozov()
        {
            string service = TestContext.DataRow["ServiceCost"].ToString();
            string part = TestContext.DataRow["PartPrice"].ToString();
            string quantity = TestContext.DataRow["Quantity"].ToString();
            string expected = TestContext.DataRow["ExpectedTotal"].ToString();

            mapMorozov.EnterOrderMorozov(service, part, quantity);
            mapMorozov.ClickCalculateMorozov();

            Assert.AreEqual(expected, mapMorozov.TotalMorozov.Text,
                $"service={service}; part={part}; quantity={quantity}");
        }

        [TestCleanup]
        public void CloseApplicationMorozov()
        {
            if (appMorozov != null)
                appMorozov.Close();
        }
    }
}
