using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RideActionCoreMorozov;

namespace RideActionUnitTestsMorozov
{
    [TestClass]
    public class RepairCalculatorTestsMorozov
    {
        [TestMethod]
        public void CalculateTotal_StandardOrder_Morozov()
        {
            decimal actual = RepairCalculatorMorozov.CalculateTotal(1500m, 500m, 2);
            Assert.AreEqual(2500m, actual);
        }

        [TestMethod]
        public void CalculateTotal_ServiceOnly_Morozov()
        {
            decimal actual = RepairCalculatorMorozov.CalculateTotal(1200m, 0m, 0);
            Assert.AreEqual(1200m, actual);
        }

        [TestMethod]
        public void CalculateTotal_NegativeServiceCost_Throws_Morozov()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                RepairCalculatorMorozov.CalculateTotal(-1m, 500m, 1));
        }

        [TestMethod]
        public void CalculateTotal_NegativePartPrice_Throws_Morozov()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                RepairCalculatorMorozov.CalculateTotal(1000m, -1m, 1));
        }

        [TestMethod]
        public void NormalizePhone_EightPrefix_Morozov()
        {
            string actual = RepairCalculatorMorozov.NormalizePhone("8 (999) 123-45-67");
            Assert.AreEqual("+79991234567", actual);
        }

        [TestMethod]
        public void NormalizePhone_TenDigits_Morozov()
        {
            string actual = RepairCalculatorMorozov.NormalizePhone("9991234567");
            Assert.AreEqual("+79991234567", actual);
        }

        [TestMethod]
        public void NormalizePhone_Invalid_Throws_Morozov()
        {
            Assert.ThrowsException<FormatException>(() =>
                RepairCalculatorMorozov.NormalizePhone("123"));
        }
    }
}
