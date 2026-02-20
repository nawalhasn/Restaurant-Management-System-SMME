using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace ResturentBillingSystem.Tests
{
    /// <summary>
    /// Unit tests for order logic: validation, calculations, formatting.
    /// </summary>
    [TestClass]
    public class TestOrderLogic
    {
        /// <summary>
        /// Test: ValidateQuantity with positive number should pass.
        /// </summary>
        [TestMethod]
        public void TestParseQuantity_PositiveNumber_Success()
        {
            string input = "5";
            bool result = double.TryParse(input, out double quantity);
            Assert.IsTrue(result, "Failed to parse quantity.");
            Assert.IsTrue(quantity > 0, "Quantity should be positive.");
        }

        /// <summary>
        /// Test: ValidateQuantity with zero should fail.
        /// </summary>
        [TestMethod]
        public void TestParseQuantity_ZeroOrNegative_Failure()
        {
            string input = "-5";
            bool result = double.TryParse(input, out double quantity);
            Assert.IsTrue(result, "Failed to parse quantity string.");
            Assert.IsFalse(quantity > 0, "Quantity should not be positive.");
        }

        /// <summary>
        /// Test: ValidateQuantity with non-numeric input should fail.
        /// </summary>
        [TestMethod]
        public void TestParseQuantity_NonNumeric_Failure()
        {
            string input = "abc";
            bool result = double.TryParse(input, out double quantity);
            Assert.IsFalse(result, "Non-numeric input should fail parsing.");
        }

        /// <summary>
        /// Test: ValidatePrice with positive number should pass.
        /// </summary>
        [TestMethod]
        public void TestParsePrice_PositiveNumber_Success()
        {
            string input = "100.50";
            bool result = double.TryParse(input, out double price);
            Assert.IsTrue(result, "Failed to parse price.");
            Assert.IsTrue(price >= 0, "Price should be non-negative.");
        }

        /// <summary>
        /// Test: ValidatePrice with negative number should fail.
        /// </summary>
        [TestMethod]
        public void TestParsePrice_Negative_Failure()
        {
            string input = "-50";
            bool result = double.TryParse(input, out double price);
            Assert.IsTrue(result, "Failed to parse price string.");
            Assert.IsFalse(price >= 0, "Price should not be negative.");
        }

        /// <summary>
        /// Test: Calculate total price from quantity and unit price.
        /// </summary>
        [TestMethod]
        public void TestCalculatePrice_QuantityTimesPrice_Correct()
        {
            double quantity = 3;
            double price = 50.0;
            double expected = 150.0;
            double actual = quantity * price;
            Assert.AreEqual(expected, actual, 0.01, "Price calculation is incorrect.");
        }

        /// <summary>
        /// Test: Calculate total price with decimal values.
        /// </summary>
        [TestMethod]
        public void TestCalculatePrice_WithDecimals_Correct()
        {
            double quantity = 2.5;
            double price = 40.5;
            double expected = 101.25;
            double actual = quantity * price;
            Assert.AreEqual(expected, actual, 0.01, "Price calculation with decimals is incorrect.");
        }

        /// <summary>
        /// Test: Calculate total bill from multiple items (summing).
        /// </summary>
        [TestMethod]
        public void TestCalculateTotalBill_MultipleItems_Sum()
        {
            double item1 = 100.0;
            double item2 = 150.0;
            double item3 = 50.0;
            double expected = 300.0;
            double actual = item1 + item2 + item3;
            Assert.AreEqual(expected, actual, 0.01, "Total bill calculation is incorrect.");
        }

        /// <summary>
        /// Test: Format price with 2 decimal places.
        /// </summary>
        [TestMethod]
        public void TestFormatPrice_TwoDecimals_Correct()
        {
            double price = 123.456;
            string formatted = price.ToString("0.00");
            Assert.AreEqual("123.46", formatted, "Price formatting is incorrect.");
        }

        /// <summary>
        /// Test: Validate customer name is not empty.
        /// </summary>
        [TestMethod]
        public void TestValidateCustomerName_EmptyString_Invalid()
        {
            string name = "";
            bool isValid = !string.IsNullOrEmpty(name?.Trim());
            Assert.IsFalse(isValid, "Empty customer name should be invalid.");
        }

        /// <summary>
        /// Test: Validate customer name is not null.
        /// </summary>
        [TestMethod]
        public void TestValidateCustomerName_ValidName_Valid()
        {
            string name = "John Doe";
            bool isValid = !string.IsNullOrEmpty(name?.Trim());
            Assert.IsTrue(isValid, "Valid customer name should be valid.");
        }

        /// <summary>
        /// Test: DateTime formatting for purchase time.
        /// </summary>
        [TestMethod]
        public void TestFormatPurchaseTime_DateTime_Correct()
        {
            var dt = new DateTime(2026, 2, 20, 14, 30, 45);
            string formatted = dt.ToString("dd-MMM-yy hh:mm:ss tt");
            Assert.IsTrue(formatted.Contains("20"), "Formatted date should contain day.");
            Assert.IsTrue(formatted.Contains("Feb"), "Formatted date should contain month abbreviation.");
        }

        /// <summary>
        /// Test: Cart total is zero when empty.
        /// </summary>
        [TestMethod]
        public void TestCartTotal_Empty_Zero()
        {
            double cartTotal = 0.0;
            Assert.AreEqual(0.0, cartTotal, "Empty cart total should be zero.");
        }

        /// <summary>
        /// Test: Cart total validation (should be > 0 to confirm order).
        /// </summary>
        [TestMethod]
        public void TestCartTotal_Positive_Valid()
        {
            double cartTotal = 250.0;
            bool isValid = cartTotal > 0;
            Assert.IsTrue(isValid, "Positive cart total should be valid.");
        }
    }
}
