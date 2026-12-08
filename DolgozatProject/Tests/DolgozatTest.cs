using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        Dolgozat dolgozat;

        [SetUp]
        public void Setup()
        {
            dolgozat = new Dolgozat();
        }

        [Test]
        public void UjPont()
        {
            Assert.That(() => dolgozat.PontFelvesz(1), Throws.Nothing);
        }

        [Test]
        public void UjPontHibas()
        {
            Assert.That(() => dolgozat.PontFelvesz(1000), Throws.TypeOf<ArgumentException>);
        }
    }
}
