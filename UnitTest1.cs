
using AnalaizerClassLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace CalculatorUnitTests
{
    [TestClass]
    public class AnalyzerTests
    {
        private static bool CallIsDelimeter(char c)
        {
            MethodInfo method = typeof(AnalaizerClass)
                .GetMethod("IsDelimeter",
                    BindingFlags.NonPublic | BindingFlags.Static);

            Assert.IsNotNull(method, "Метод IsDelimeter не знайдено.");

            return (bool)method.Invoke(null, new object[] { c });
        }

        private static bool CallIsOperator(string s)
        {
            MethodInfo method = typeof(AnalaizerClass)
                .GetMethod("IsOperator",
                    BindingFlags.NonPublic | BindingFlags.Static);

            Assert.IsNotNull(method, "Метод IsOperator не знайдено.");

            return (bool)method.Invoke(null, new object[] { s });
        }

        [TestMethod]
        public void IsDelimeter_Space_ReturnsTrue()
        {
            Assert.IsTrue(CallIsDelimeter(' '));
        }

        [DataTestMethod]
        [DataRow('a')]
        [DataRow('1')]
        [DataRow('+')]
        [DataRow('\t')]
        [DataRow('\n')]
        public void IsDelimeter_NonSpace_ReturnsFalse(char c)
        {
            Assert.IsFalse(CallIsDelimeter(c));
        }

        [DataTestMethod]
        [DataRow("+")]
        [DataRow("-")]
        [DataRow("*")]
        [DataRow("/")]
        [DataRow("%")]
        [DataRow("m")]
        [DataRow("p")]
        [DataRow("(")]
        [DataRow(")")]
        public void IsOperator_ValidOperator_ReturnsTrue(string s)
        {
            Assert.IsTrue(CallIsOperator(s));
        }

        [DataTestMethod]
        [DataRow("1")]
        [DataRow("a")]
        [DataRow("++")]
        [DataRow("mod")]
        [DataRow("")]
        public void IsOperator_InvalidOperator_ReturnsFalse(string s)
        {
            Assert.IsFalse(CallIsOperator(s));
        }
    }
}