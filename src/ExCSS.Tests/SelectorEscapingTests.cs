using Xunit;

namespace ExCSS.Tests
{
    public class SelectorEscapingTests : CssConstructionFunctions
    {
        [Theory]
        [InlineData(@".md\:flex")]
        [InlineData(@".w-1\/2")]
        [InlineData(@".\[a\=b\]")]
        [InlineData(@".a\.b.c")]
        [InlineData(@".a\ b")]
        [InlineData(@".a\\b")]
        [InlineData(@".\-")]
        [InlineData(@".-\31 a")]
        [InlineData(@"#\31 23")]
        [InlineData(@"#a\:b")]
        [InlineData(@"a\:b")]
        [InlineData(@"a\:b|c\:d")]
        [InlineData(@"[a\:b]")]
        [InlineData(@"[a\:b=""c""]")]
        [InlineData(@"[a\:b^=""c"" i]")]
        [InlineData(@"[ns|a\:b~=""c""]")]
        [InlineData(@"[*|a\:b]")]
        [InlineData(@":not(.md\:flex)")]
        [InlineData(@":is(.a\:b,.c\:d)")]
        [InlineData(@"a:has(> .b\:c)")]
        [InlineData(@":host-context(.a\:b)")]
        [InlineData(@".a\:b>.c\:d .e\:f,.g\:h.i\:j")]
        [InlineData(".é_-1")]
        [InlineData(".😀")]
        public void EscapedIdentifiersRoundTrip(string selector)
        {
            var css = ParseCss(selector);

            Assert.Equal(selector, css);
            Assert.Equal(css, ParseCss(css));
        }

        [Theory]
        // An escape that isn't needed is dropped, and a needed one is written in its canonical form.
        [InlineData(@".\66 oo", ".foo")]
        [InlineData(@".a\3a b", @".a\:b")]
        [InlineData(@".a\1 b", @".a\1 b")]
        public void EscapesAreNormalized(string selector, string expected)
        {
            Assert.Equal(expected, ParseCss(selector));
        }

        [Fact]
        public void NamesAreExposedWithoutEscapes()
        {
            Assert.Equal("md:flex", Assert.IsType<ClassSelector>(Parse(@".md\:flex")).Class);
            Assert.Equal("1a", Assert.IsType<IdSelector>(Parse(@"#\31 a")).Id);
            Assert.Equal("a:b", Assert.IsType<TypeSelector>(Parse(@"a\:b")).Name);
            Assert.Equal("a:b", Assert.IsType<AttrAvailableSelector>(Parse(@"[a\:b]")).Attribute);
        }

        [Theory]
        [InlineData(@".md\:flex", ".md:flex")]
        [InlineData(@"a\:b > [c\:d],:not(#e\:f)", "a:b>[c:d],:not(#e:f)")]
        public void TextKeepsNamesWithoutEscapes(string selector, string expected)
        {
            Assert.Equal(expected, Parse(selector).Text);
        }

        [Theory]
        [InlineData(@".md\:flex { color: red }")]
        [InlineData(@"@media screen { .md\:flex { color: red } }")]
        public void RulesAreWrittenWithEscapes(string css)
        {
            var written = ParseStyleSheet(css).ToCss();

            Assert.Contains(@".md\:flex {", written);
            Assert.Equal(written, ParseStyleSheet(written).ToCss());
        }

        [Fact]
        public void NestedRulesResolveAgainstAnEscapedParent()
        {
            var sheet = ParseStyleSheet(@".md\:flex { &:hover { color: red } @media print { color: blue } }");

            var parent = Assert.IsType<StyleRule>(Assert.Single(sheet.Rules));

            Assert.Equal(@":is(.md\:flex):hover", Assert.IsType<StyleRule>(Assert.Single(parent.NestedRules)).Selector.ToCss());

            var media = Assert.IsType<MediaRule>(Assert.Single(parent.NestedRuleList, m => m is MediaRule));

            Assert.Equal(@".md\:flex", Assert.IsType<StyleRule>(media.Rules[0]).Selector.ToCss());
        }

        private static ISelector Parse(string selector)
        {
            var sheet = ParseStyleSheet(selector + " { color: red }");
            return Assert.IsType<StyleRule>(Assert.Single(sheet.Rules)).Selector;
        }

        private static string ParseCss(string selector)
        {
            return Parse(selector).ToCss();
        }
    }
}
