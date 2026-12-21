using NUnit.Framework;
using EmployeeManagerApp.Models;
using System;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
        {
            // 1. ARRANGE
            var employee = new Employee { Salary = 60000m };
            decimal expectedBonus = 6000m;

            // 2. ACT
            decimal actualBonus = employee.CalculateAnnualBonus();

            // 3. ASSERT
            Assert.That(actualBonus, Is.EqualTo(expectedBonus));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            // 1. ARRANGE
            var employee = new Employee { Salary = -5000m };

            // 2. ACT & 3. ASSERT
            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());
        }
    }
}