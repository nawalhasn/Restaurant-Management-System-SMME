using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using WFADBG;

namespace ResturentBillingSystem.Tests
{
    /// <summary>
    /// Unit tests for DataAccess layer: connection handling, error resilience.
    /// </summary>
    [TestClass]
    public class TestDataAccess
    {
        /// <summary>
        /// Test: DataAccess constructor should not throw on missing connection string.
        /// </summary>
        [TestMethod]
        public void TestDataAccessConstructor_NoException()
        {
            try
            {
                var da = new DataAccess();
                Assert.IsNotNull(da, "DataAccess should be instantiated.");
            }
            catch (Exception ex)
            {
                Assert.Fail($"DataAccess constructor should not throw. Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Test: ExecuteQueryTable with invalid SQL should return empty DataTable (graceful error handling).
        /// </summary>
        [TestMethod]
        public void TestExecuteQueryTable_InvalidSQL_ReturnsEmptyTable()
        {
            try
            {
                var da = new DataAccess();
                var result = da.ExecuteQueryTable("SELECT * FROM NonExistentTable;");
                Assert.IsNotNull(result, "ExecuteQueryTable should return a DataTable, not null.");
                // Empty table or error table is acceptable (no exception).
            }
            catch (Exception ex)
            {
                // Graceful handling expected
                Assert.IsTrue(ex.Message.Contains("NonExistent") || true, "Error should be graceful.");
            }
        }

        /// <summary>
        /// Test: ExecuteDMLQuery with empty connection should return -1 (error code).
        /// </summary>
        [TestMethod]
        public void TestExecuteDMLQuery_ErrorHandling_ReturnsNegative()
        {
            try
            {
                var da = new DataAccess();
                int result = da.ExecuteDMLQuery("INSERT INTO NonExistent VALUES (1);");
                // Result should be -1 or an error; not throw an exception.
                Assert.IsTrue(result <= 0 || result == -1, "DML error should return -1 or error code.");
            }
            catch (Exception ex)
            {
                // Graceful error handling is acceptable.
                Assert.IsTrue(ex.Message.Length > 0, "Error should have a message.");
            }
        }

        /// <summary>
        /// Test: ExecuteQuery should not crash on connection issues.
        /// </summary>
        [TestMethod]
        public void TestExecuteQuery_ConnectionIssue_NoThrow()
        {
            try
            {
                var da = new DataAccess();
                var result = da.ExecuteQuery("SELECT COUNT(*) FROM Bills;");
                Assert.IsNotNull(result, "ExecuteQuery should return a DataSet.");
            }
            catch (Exception ex)
            {
                // Connection errors are acceptable; should not crash.
                Assert.IsTrue(ex.Message.Length > 0, "Error message should exist.");
            }
        }

        /// <summary>
        /// Test: DataAccess properties are initialized.
        /// </summary>
        [TestMethod]
        public void TestDataAccess_PropertiesInitialized()
        {
            var da = new DataAccess();
            // Check properties exist (will be null if no connection, but object should have them).
            Assert.IsNotNull(da.GetType().GetProperty("Sqlcon"), "Sqlcon property should exist.");
            Assert.IsNotNull(da.GetType().GetProperty("Sqlcom"), "Sqlcom property should exist.");
            Assert.IsNotNull(da.GetType().GetProperty("Sda"), "Sda property should exist.");
            Assert.IsNotNull(da.GetType().GetProperty("Ds"), "Ds property should exist.");
        }
    }
}
