namespace Presents.Tests
{
    using NUnit.Framework;
    using System;

    public class PresentsTests
    {
        [Test]
        public void Test_Bag_Create()
        {
            var bag = new Bag();
            var expected = Assert.Throws<ArgumentNullException>(() => bag.Create(null));
            Assert.That(expected.Message, Is.EqualTo("Present is null"));
        }
    }

}

