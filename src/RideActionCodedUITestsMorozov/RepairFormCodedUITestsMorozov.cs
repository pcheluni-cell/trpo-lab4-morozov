using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UITesting;

namespace RideActionCodedUITestsMorozov
{
    [CodedUITest]
    public class RepairFormCodedUITestsMorozov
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
        public void CalculateTotal_CodedUI_Morozov()
        {
            mapMorozov.EnterOrderMorozov("1500", "500", "2");
            mapMorozov.ClickCalculateMorozov();

            Assert.AreEqual("2500", mapMorozov.TotalMorozov.Text);
        }

        [TestCleanup]
        public void CloseApplicationMorozov()
        {
            if (appMorozov != null)
                appMorozov.Close();
        }
    }
}
