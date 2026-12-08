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
            Assert.That(() => dolgozat.PontFelvesz(1000), Throws.ArgumentException);
        }

        [Test]
        public void UjPontHibas2()
        {
            Assert.That(() => dolgozat.PontFelvesz(-2), Throws.ArgumentException);
        }

        [Test]
        public void MindenkiMegirta()
        {
            dolgozat.PontFelvesz(1);
            dolgozat.PontFelvesz(2);
            Assert.That(() => dolgozat.MindenkiMegirta(), Is.EqualTo(true));
        }

        [Test]
        public void MindenkiMegirtaDeIgazabolNem()
        {
            dolgozat.PontFelvesz(-1);
            Assert.That(() => dolgozat.MindenkiMegirta(), Is.EqualTo(false));
        }

        [Test]
        public void MindenkiMegirtaHibas()
        {
            Assert.That(() => dolgozat.MindenkiMegirta(), Throws.ArgumentException);
        }

        [Test]
        public void BukasJo()
        {
            dolgozat.PontFelvesz(11);
            dolgozat.PontFelvesz(49);
            dolgozat.PontFelvesz(70);
            Assert.That(() => dolgozat.Bukas(), Is.EqualTo(2));
        }

        [Test]
        public void Bukas2()
        {
            dolgozat.PontFelvesz(12);
            Assert.That(() => dolgozat.Bukas(), Is.Not.EqualTo(2));

        }

        [Test]
        public void Elegseges()
        {
            dolgozat.PontFelvesz(40);
            dolgozat.PontFelvesz(50);
            dolgozat.PontFelvesz(80);
            Assert.That(() => dolgozat.Elegseges(), Is.EqualTo(1));
        }

        [Test]
        public void Elegseges2()
        {
            dolgozat.PontFelvesz(0);
            dolgozat.PontFelvesz(70);
            Assert.That(() => dolgozat.Elegseges(), Is.Not.EqualTo(2));
        }

        [Test]
        public void Kozepes()
        {
            dolgozat.PontFelvesz(65);
            dolgozat.PontFelvesz(23);
            Assert.That(() => dolgozat.Kozepes(), Is.EqualTo(1));
        }

        [Test]
        public void Kozepes2()
        {
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(100);
            Assert.That(() => dolgozat.Kozepes(), Is.Not.EqualTo(2));
        }

        public void Jo()
        {
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(76);
            Assert.That(() => dolgozat.Jo(), Is.EqualTo(2));
        }

        [Test]
        public void Jo2()
        {
            dolgozat.PontFelvesz(80);
            dolgozat.PontFelvesz(76);
            Assert.That(() => dolgozat.Jo(), Is.Not.EqualTo(1));
        }

        [Test]
        public void Jeles()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(81);
            dolgozat.PontFelvesz(99);
            dolgozat.PontFelvesz(54);
            dolgozat.PontFelvesz(32);
            dolgozat.PontFelvesz(0);
            Assert.That(() => dolgozat.Jeles(), Is.EqualTo(3));
        }

        [Test]
        public void Jeles2()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(81);
            dolgozat.PontFelvesz(2);
            Assert.That(() => dolgozat.Jeles(), Is.Not.EqualTo(3));
        }

        [Test]
        public void Gyanus()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(81);
            dolgozat.PontFelvesz(2);
            Assert.That(() => dolgozat.Gyanus(1), Is.True);
        }

        [Test]
        public void GyanusRossz()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(81);
            dolgozat.PontFelvesz(2);
            Assert.That(() => dolgozat.Gyanus(2), Throws.ArgumentException);
        }

        [Test]
        public void GyanusRossz2()
        {
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(100);
            dolgozat.PontFelvesz(2);
            Assert.That(() => dolgozat.Gyanus(-1), Throws.ArgumentException);
        }

        [Test]
        public void Ervenytelen()
        {
            dolgozat.PontFelvesz(20);
            dolgozat.PontFelvesz(-1);
            dolgozat.PontFelvesz(-1);
            Assert.That(() => dolgozat.Ervenytelen(), Is.True);
        }

        [Test]
        public void Ervenytelen2()
        {
            dolgozat.PontFelvesz(20);
            dolgozat.PontFelvesz(43);
            dolgozat.PontFelvesz(-1);
            Assert.That(() => dolgozat.Ervenytelen(), Is.Not.True);
        }
    }
}
