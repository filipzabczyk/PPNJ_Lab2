using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab2_PPNJ;

namespace TestProject
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Problem_ShouldGenerateExactlyNItems()
        {
            Problem problem = new Problem(10, 1);
            Assert.AreEqual(10, problem.Items.Count);
        }

        [TestMethod]
        public void Solve_ShouldReturnAtLeastOneItem_WhenAnyItemFits()
        {
            Problem problem = new Problem(10, 3);
            int minWeight = problem.Items.Min(x => x.Weight);

            Wynik wynik = problem.Solve(minWeight);

            Assert.IsTrue(wynik.Items.Count >= 1);
        }

        [TestMethod]
        public void Solve_ShouldReturnEmpty_WhenNoItemFits()
        {
            Problem problem = new Problem(10, 3);
            int minWeight = problem.Items.Min(x => x.Weight);

            Wynik wynik = problem.Solve(minWeight - 1);

            Assert.AreEqual(0, wynik.Items.Count);
        }

        [TestMethod]
        public void Solve_ShouldNotExceedCapacity()
        {
            Problem problem = new Problem(10, 3);
            Wynik wynik = problem.Solve(20);

            Assert.IsTrue(wynik.TotalWeight <= 20);
        }

        [TestMethod]
        public void Solve_ShouldReturnCorrectResult_ForSeed3()
        {
            Problem problem = new Problem(10, 3);
            Wynik wynik = problem.Solve(20);

            CollectionAssert.AreEqual(new[] { 1, 2, 4, 6, 9 }, wynik.Items);
            Assert.AreEqual(34, wynik.TotalValue);
            Assert.AreEqual(14, wynik.TotalWeight);
        }

        [TestMethod]
        public void Solve_ShouldReturnAllItems_WhenCapacityIsLarge()
        {
            Problem problem = new Problem(10, 3);

            int totalWeight = problem.Items.Sum(x => x.Weight);

            Wynik wynik = problem.Solve(totalWeight);

            Assert.AreEqual(problem.Items.Count, wynik.Items.Count);
        }
    }
}
