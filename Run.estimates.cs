// файл: RunEstimateTests.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AnalaizerClassLibrary;
using Microsoft.Data.SqlClient;
using System;

namespace Analaizer.Tests
{
    [TestClass]
    public class RunEstimateTests
    {
        private const string ConnectionString =
"Data Source=VANA\\SQLEXPRESS;Initial Catalog=CalculatorDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        [TestInitialize]
        public void Init()
        {
            AnalaizerClass.ShowMessage = false;
        }

        private static (string expression, string expected) GetTestCase(int id)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT Expression, ExpectedResult FROM dbo.TestCases WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string expr = reader.GetString(0);
                string expected = reader.GetString(1);

                expected = expected switch
                {
                    "Error 01" => ErrorLibrary.ErrorsExpression.ERROR_01,
                    "Error 02" => ErrorLibrary.ErrorsExpression.ERROR_02,
                    "Error 03" => ErrorLibrary.ErrorsExpression.ERROR_03,
                    "Error 04" => ErrorLibrary.ErrorsExpression.ERROR_04,
                    "Error 05" => ErrorLibrary.ErrorsExpression.ERROR_05,
                    "Error 06" => ErrorLibrary.ErrorsExpression.ERROR_06,
                    "Error 07" => ErrorLibrary.ErrorsExpression.ERROR_07,
                    "Error 08" => ErrorLibrary.ErrorsExpression.ERROR_08,
                    "Error 09" => ErrorLibrary.ErrorsExpression.ERROR_09,
                    _ => expected
                };

                return (expr, expected);
            }

            throw new Exception($"Test case with Id={id} not found in DB");
        }

        private static void RunTestCase(int id)
        {
            var (expr, expected) = GetTestCase(id);
            AnalaizerClass.expression = expr;
            var actual = AnalaizerClass.Estimate();

            if (expected.StartsWith('&') || expected.StartsWith("Error"))
            {
                Assert.IsTrue(actual.Contains(expected) || actual.StartsWith('&'),
                    $"❌ Expression: {expr}\nExpected: {expected}\nActual: {actual}");
            }
            else
            {
                Assert.AreEqual(expected, actual,
                    $"❌ Expression: {expr}\nExpected: {expected}\nActual: {actual}");
            }
        }

        // --- Тести з бази (всього 19 унікальних)
        [TestMethod] public void Estimate_DB_Test1() => RunTestCase(1);
        [TestMethod] public void Estimate_DB_Test2() => RunTestCase(2);
        [TestMethod] public void Estimate_DB_Test3() => RunTestCase(3);
        [TestMethod] public void Estimate_DB_Test4() => RunTestCase(4);
        [TestMethod] public void Estimate_DB_Test5() => RunTestCase(5);
        [TestMethod] public void Estimate_DB_Test6() => RunTestCase(6);
        [TestMethod] public void Estimate_DB_Test7() => RunTestCase(7);
        [TestMethod] public void Estimate_DB_Test8() => RunTestCase(8);
        [TestMethod] public void Estimate_DB_Test9() => RunTestCase(9);
        [TestMethod] public void Estimate_DB_Test10() => RunTestCase(10);
        [TestMethod] public void Estimate_DB_Test11() => RunTestCase(11);
        [TestMethod] public void Estimate_DB_Test12() => RunTestCase(12);
        [TestMethod] public void Estimate_DB_Test13() => RunTestCase(13);
        [TestMethod] public void Estimate_DB_Test14() => RunTestCase(14);
        [TestMethod] public void Estimate_DB_Test15() => RunTestCase(15);
        [TestMethod] public void Estimate_DB_Test16() => RunTestCase(16);
        [TestMethod] public void Estimate_DB_Test17() => RunTestCase(17);
        [TestMethod] public void Estimate_DB_Test18() => RunTestCase(18);
        [TestMethod] public void Estimate_DB_Test19() => RunTestCase(19);
    }
}
