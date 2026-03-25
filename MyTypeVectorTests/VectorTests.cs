using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyTypeVector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTypeVector.Tests
{
    [TestClass()]
    public class VectorTests
    {
        [TestMethod()]
        public void SumVectorTest()
        {
            var result = new Vector(1, 2, 3) + new Vector(1, 2, 3);
            Assert.AreEqual(new Vector(2, 4, 6), result);

            result = new Vector(0, 0, 0) + new Vector(0, 0, 0);
            Assert.AreEqual(new Vector(0, 0, 0), result);

            result = new Vector(-13, 0, 2) + new Vector(15, -1, -3);
            Assert.AreEqual(new Vector(2, -1, -1), result);
        }

        [TestMethod()]
        public void MinusVectorTest()
        {
            var result = new Vector(2, 4, 6) - new Vector(1, 2, 3);
            Assert.AreEqual(new Vector(1, 2, 3), result);

            result = new Vector(0, 0, 0) - new Vector(0, 0, 0);
            Assert.AreEqual(new Vector(0, 0, 0), result);

            result = new Vector(90, -11, 3) - new Vector(90, -13, -10);
            Assert.AreEqual(new Vector(0, 2, 13), result);
        }

        [TestMethod()]
        public void LengthVectorTest()
        {
            var result = new Vector(1, 2, 3).lengthVector();
            Assert.AreEqual(Math.Round(Math.Sqrt(14), 2).ToString(), result.ToString());

            result = new Vector(-1, -2, -3).lengthVector();
            Assert.AreEqual(Math.Round(Math.Sqrt(14), 2).ToString(), result.ToString());

            result = new Vector(0, 0, 0).lengthVector();
            Assert.AreEqual(Math.Round(Math.Sqrt(0), 2).ToString(), result.ToString());
        }

        [TestMethod()]
        public void VectorProductTest()
        {
            var result = Vector.vectorProduct(new Vector(10, 20, 30), new Vector(13, 5, 71));
            Assert.AreEqual(new Vector(1270, -320, -210), result);

            result = Vector.vectorProduct(new Vector(0, 0, 0), new Vector(0, 0, 0));
            Assert.AreEqual(new Vector(0, 0, 0), result);
        }

        [TestMethod()]
        public void ScalarProductTest()
        {
            var result = new Vector(2, 5, 4) * new Vector(1, 3, 2);
            Assert.AreEqual(25, result);

            result = new Vector(0, 0, 0) * new Vector(0, 0, 0);
            Assert.AreEqual(0, result);

            result = new Vector(-2, -5, -4) * new Vector(-1, -3, -2);
            Assert.AreEqual(25, result);

            result = new Vector(-3, 4, 5) * new Vector(-1, -4, 7);
            Assert.AreEqual(22, result);
        }
    }
}