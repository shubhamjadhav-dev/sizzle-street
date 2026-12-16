using System;
using NUnit.Framework;
using SizzleStreet.Core;

namespace SizzleStreet.Core.Tests
{
    public class RecipeTests
    {
        [Test]
        public void Constructor_NoIngredients_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Recipe("x", "Nothing", Array.Empty<string>(), 5));
        }
    }
}
