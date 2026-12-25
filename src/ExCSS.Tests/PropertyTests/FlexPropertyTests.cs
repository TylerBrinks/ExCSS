using System.Linq;
using Xunit;

namespace ExCSS.Tests.PropertyTests
{
    public class FlexPropertyTests
    {

        [Fact]
        public void JustifyAlign_Parses()
        {
            string css = """
html {
    justify-content: center;
    align-items: center;
    align-content: center;
    align-self: center;
}
""";
            var stylesheet = new StylesheetParser().Parse(css);

            var info = stylesheet.StyleRules.First() as ExCSS.StyleRule;

            Assert.Equal(@"center", info.Style.AlignItems);
            Assert.Equal(@"center", info.Style.AlignContent);
            Assert.Equal(@"center", info.Style.AlignSelf);
            Assert.Equal(@"center", info.Style.JustifyContent);
        }

        [Fact]
        public void FlexAuto_Parses()
        {
            string css = """
html {
    flex: auto;
}
""";

            var stylesheet = new StylesheetParser().Parse(css);
            var info = stylesheet.StyleRules.First() as ExCSS.StyleRule;
            Assert.Equal(@"1 1 auto", info.Style.Flex);
        }

        [Theory]
        // CSS Flexbox 1 7.1.1: none is 0 0 auto and initial is 0 1 auto.
        [InlineData("none", "0", "0", "auto")]
        [InlineData("initial", "0", "1", "auto")]
        [InlineData("auto", "1", "1", "auto")]
        [InlineData("2", "2", "1", "0")]
        [InlineData("inherit", "inherit", "inherit", "inherit")]
        [InlineData("unset", "unset", "unset", "unset")]
        [InlineData("revert", "revert", "revert", "revert")]
        [InlineData("revert-layer", "revert-layer", "revert-layer", "revert-layer")]
        public void FlexExpandsToItsLonghands(string value, string grow, string shrink, string basis)
        {
            var style = ParseDeclarations("flex: " + value);

            Assert.Equal(grow, style.FlexGrow);
            Assert.Equal(shrink, style.FlexShrink);
            Assert.Equal(basis, style.FlexBasis);
        }

        [Theory]
        [InlineData("none", "0 0 auto")]
        [InlineData("initial", "0 1 auto")]
        public void FlexKeywordIsRebuiltFromItsLonghands(string value, string expected)
        {
            Assert.Equal(expected, ParseDeclarations("flex: " + value).Flex);
        }

        [Theory]
        // flex-flow is "<'flex-direction'> || <'flex-wrap'>", so either order is valid and both normalize
        // to the canonical direction-then-wrap value.
        [InlineData("row wrap", "row wrap", "row", "wrap")]
        [InlineData("wrap row", "row wrap", "row", "wrap")]
        [InlineData("column nowrap", "column nowrap", "column", "nowrap")]
        [InlineData("nowrap column", "column nowrap", "column", "nowrap")]
        [InlineData("wrap-reverse row-reverse", "row-reverse wrap-reverse", "row-reverse", "wrap-reverse")]
        [InlineData("column-reverse wrap", "column-reverse wrap", "column-reverse", "wrap")]
        public void FlexFlowAcceptsBothValuesInEitherOrder(string value, string expected,
            string direction, string wrap)
        {
            var property = ParseDeclaration("flex-flow: " + value);

            Assert.True(property.HasValue);
            Assert.Equal(expected, property.Value);

            var style = ParseDeclarations("flex-flow: " + value);
            Assert.Equal(direction, style.FlexDirection);
            Assert.Equal(wrap, style.FlexWrap);
        }

        [Theory]
        // A single value is still valid on its own.
        [InlineData("row")]
        [InlineData("wrap")]
        [InlineData("column-reverse")]
        public void FlexFlowAcceptsSingleValue(string value)
        {
            var property = ParseDeclaration("flex-flow: " + value);

            Assert.True(property.HasValue);
            Assert.Equal(value, property.Value);
        }

        [Theory]
        // "||" still means at most one occurrence of each operand.
        [InlineData("row row")]
        [InlineData("wrap wrap")]
        [InlineData("row column")]
        [InlineData("bogus wrap")]
        [InlineData("wrap bogus")]
        [InlineData("inherit wrap")]
        [InlineData("row initial")]
        public void FlexFlowRejectsInvalidCombinations(string value)
        {
            var property = ParseDeclaration("flex-flow: " + value);

            Assert.False(property.HasValue);
        }

        [Theory]
        // The shorthand is rebuilt from both longhands, and one at its initial value is left out.
        [InlineData("flex-flow: row wrap", "row wrap")]
        [InlineData("flex-flow: wrap", "wrap")]
        [InlineData("flex-flow: column", "column")]
        [InlineData("flex-flow: column nowrap", "column nowrap")]
        [InlineData("flex-direction: row; flex-wrap: wrap", "row wrap")]
        [InlineData("flex-wrap: wrap-reverse; flex-direction: column", "column wrap-reverse")]
        [InlineData("flex-flow: column; flex-wrap: wrap", "column wrap")]
        [InlineData("flex-direction: column; flex-wrap: initial", "column")]
        [InlineData("flex-flow: initial", "initial")]
        [InlineData("flex-flow: inherit", "inherit")]
        [InlineData("flex-flow: revert-layer", "revert-layer")]
        public void FlexFlowIsRebuiltFromItsLonghands(string declarations, string expected)
        {
            var style = ParseDeclarations(declarations);

            Assert.Equal(expected, style.FlexFlow);
            Assert.Equal("flex-flow: " + expected, style.CssText);
        }

        [Theory]
        // A CSS-wide keyword is only valid as the whole value, and var() may stand for one.
        [InlineData("flex-direction: inherit; flex-wrap: wrap")]
        [InlineData("flex-direction: column; flex-wrap: unset")]
        [InlineData("flex-direction: inherit; flex-wrap: initial")]
        [InlineData("flex-direction: var(--direction); flex-wrap: wrap")]
        [InlineData("flex-direction: var(--value); flex-wrap: var(--value)")]
        public void FlexFlowIsNotRebuiltWhenItCannotHoldBothLonghands(string declarations)
        {
            var style = ParseDeclarations(declarations);

            Assert.Null(style.FlexFlow);
            Assert.Equal(declarations, style.CssText);
        }

        private static StyleDeclaration ParseDeclarations(string declarations)
        {
            var parser = new StylesheetParser();
            var style = new StyleDeclaration(parser);
            style.Update(declarations);
            return style;
        }

        private static Property ParseDeclaration(string source)
        {
            return new StylesheetParser().ParseDeclaration(source);
        }
    }
}
