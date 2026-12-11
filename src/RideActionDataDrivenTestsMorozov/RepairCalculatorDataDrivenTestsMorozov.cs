using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RideActionCoreMorozov;

namespace RideActionDataDrivenTestsMorozov
{
    [TestClass]
    public class RepairCalculatorDataDrivenTestsMorozov
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("RepairCasesMorozov.csv")]
        [DataSource(
            "Microsoft.VisualStudio.TestTools.DataSource.CSV",
            "|DataDirectory|\\RepairCasesMorozov.csv",
            "RepairCasesMorozov#csv",
            DataAccessMethod.Sequential)]
        public void CalculateTotal_FromCsv_Morozov()
        {
            decimal serviceCost = Convert.ToDecimal(TestContext.DataRow["ServiceCost"]);
            decimal partPrice = Convert.ToDecimal(TestContext.DataRow["PartPrice"]);
            int quantity = Convert.ToInt32(TestContext.DataRow["Quantity"]);
            decimal expected = Convert.ToDecimal(TestContext.DataRow["ExpectedTotal"]);

            decimal actual = RepairCalculatorMorozov.CalculateTotal(
                serviceCost, partPrice, quantity);

            Assert.AreEqual(expected, actual,
                $"serviceCost={serviceCost}; partPrice={partPrice}; quantity={quantity}");
        }
    }
}
