
using System;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AnalaizerClassLibrary;

namespace CalculatorUnitTests
{
    [TestClass]
    public class DatabaseTests
    {
        [TestMethod]
        public void TestMethods_FromDatabase()
        {
            string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=CalculatorTests;Integrated Security=True;TrustServerCertificate=True;";

            MethodInfo isOperator = typeof(AnalaizerClass).GetMethod(
                "IsOperator",
                BindingFlags.NonPublic | BindingFlags.Static);

            MethodInfo isDelimeter = typeof(AnalaizerClass).GetMethod(
                "IsDelimeter",
                BindingFlags.NonPublic | BindingFlags.Static);

            Assert.IsNotNull(isOperator, "Метод IsOperator не знайдено.");
            Assert.IsNotNull(isDelimeter, "Метод IsDelimeter не знайдено.");

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                      "SELECT MethodName, InputValue, ExpectedResult " +
                      "FROM TestCases1 ORDER BY Id";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    int count = 0;

                    while (reader.Read())
                    {
                        string methodName = reader.GetString(0);
                        string input = reader.GetString(1);
                        bool expected = reader.GetBoolean(2);

                        object result;

                        if (methodName == "IsOperator")
                        {
                            result = isOperator.Invoke(
                                null, new object[] { input });
                        }
                        else if (methodName == "IsDelimeter")
                        {
                            Assert.IsTrue(input.Length > 0,
                                "Для IsDelimeter потрібен один символ.");

                            result = isDelimeter.Invoke(
                                null, new object[] { input[0] });
                        }
                        else
                        {
                            Assert.Fail("Невідомий метод: " + methodName);
                            continue;
                        }

                        Assert.AreEqual(
                            expected,
                            (bool)result,
                            "Помилка в тесті №" + (count + 1) +
                            ", метод: " + methodName);

                        count++;
                    }

                    Assert.AreEqual(20, count,
                        "У базі має бути 20 тестових записів.");
                }
            }
        }
    }
}
