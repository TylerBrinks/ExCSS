using System.Linq;
using Xunit;

namespace ExCSS.Tests
{
    public class ShorthandImportanceTests : CssConstructionFunctions
    {
        [Theory]
        [InlineData("background: red")]
        [InlineData("border: none")]
        [InlineData("border-top: solid")]
        [InlineData("font: 12px Arial")]
        [InlineData("list-style: none")]
        [InlineData("outline: none")]
        [InlineData("text-decoration: none")]
        [InlineData("animation: a 1s")]
        [InlineData("margin: 1px")]
        public void EveryLonghandGetsTheImportanceOfTheShorthand(string declaration)
        {
            Assert.All(ParseDeclarations(declaration + " !important").Declarations, m => Assert.True(m.IsImportant, m.Name));
            Assert.All(ParseDeclarations(declaration).Declarations, m => Assert.False(m.IsImportant, m.Name));
        }

        [Fact]
        public void ResetLonghandOfImportantShorthandIsNotOverridden()
        {
            var style = ParseDeclarations("background: red !important; background-image: url(a.png)");

            Assert.Equal("initial", style.BackgroundImage);
        }
    }
}
