using System;
using System.Collections.Generic;
using System.Reflection;
using CalcClassBr;
using ErrorLibrary;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalcClassBr.Tests
{
    [TestClass]
    public class AddTests
    {
        private const string ConnStr =
            @"Server=(localdb)\MSSQLLocalDB;Database=CalcTestsDb;Integrated Security=true;TrustServerCertificate=true;";

        public static IEnumerable<object[]> AddCasesFromDb()
        {
            var rows = new List<object[]>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT Id, TestName, A, B, ExpectedResult, ExpectedError FROM dbo.AddTestCases ORDER BY Id", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        rows.Add(new object[]
                        {
                            r.GetInt32(0),
                            r.GetString(1),
                            r.GetInt64(2),
                            r.GetInt64(3),
                            r.IsDBNull(4) ? (long?)null : r.GetInt64(4),
                            r.IsDBNull(5) ? null : r.GetString(5)
                        });
                    }
                }
            }
            return rows;
        }

        public static string DisplayName(MethodInfo method, object[] data)
        {
            return $"Add #{data[0]:D2}: {data[1]}";
        }

        [TestMethod]
        [DynamicData(nameof(AddCasesFromDb), DynamicDataSourceType.Method,
            DynamicDataDisplayName = nameof(DisplayName))]
        public void Add_DataFromDatabase(int id, string name, long a, long b, long? expected, string expectedError)
        {
            if (expectedError == null)
            {
                int actual = CalcClass.Add(a, b);
                Assert.AreEqual((int)expected.Value, actual);
                Assert.AreEqual("", CalcClass.lastError);
            }
            else
            {
                try
                {
                    CalcClass.Add(a, b);
                    Assert.Fail("Очікувався виняток для a=" + a + ", b=" + b);
                }
                catch (ArgumentOutOfRangeException)
                {
                    Assert.AreEqual(ErrorsExpression.ERROR_06, CalcClass.lastError);
                }
            }
        }
    }
}