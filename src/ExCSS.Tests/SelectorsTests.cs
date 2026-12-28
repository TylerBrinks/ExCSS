using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace ExCSS.Tests;

public class SelectorsTests
{
    [Fact]
    public async Task FindAllStyleRulesForAnElement()
    {
        // Arrange
        var sheet = await ParseBootstrapAsync();

        // Act
        var list = sheet.StyleRules
            .Where(r =>
                r.Selector is TypeSelector { Text: "input" }
                || (r.Selector is CompoundSelector selector && selector.First() is TypeSelector { Text: "input" })
            );

        // Assert
        Assert.Equal(6, list.Count());
    }

    [Fact]
    public async Task FindAllStyleRulesElementsWithMoreThanTwoCompoundSelectors()
    {
        // Arrange
        var sheet = await ParseBootstrapAsync();

        // Act
        var list = sheet.StyleRules
            .Where(r => (r.Selector as CompoundSelector)?.Length > 2);

        // Assert
        Assert.Equal(2, list.Count());
    }

    [Fact]
    public async Task FindAllStyleRulesWithCompoundSelector()
    {
        // Arrange
        var sheet = await ParseBootstrapAsync();

        // Act
        var list = sheet.StyleRules
            .Where(r => r.Selector is CompoundSelector selector && selector.Last().Text.StartsWith("["));

        // Assert
        Assert.Equal(7, list.Count());
    }

    private static readonly string[] _standardPseudoElementNames = new[] {
        PseudoElementNames.After,
        PseudoElementNames.Before,
        PseudoElementNames.Content,
        PseudoElementNames.FirstLetter,
        PseudoElementNames.FirstLine,
        PseudoElementNames.Selection
    };

    public static string[] StandardPseudoElementNames
    {
        get
        {
            return _standardPseudoElementNames;
        }
    }

    [Theory]
    [InlineData(false, false, 277)]
    [InlineData(false, true, 0)]
    [InlineData(true, false, 277)]
    [InlineData(true, true, 6)]
    public async Task FindAllStandardPseudoElementSelectors(bool allowInvalidSelectors,
                                                            bool nonStandard,
                                                            int expectedCount)
    {
        // Arrange
        var sheet = await ParseBootstrapAsync(allowInvalidSelectors);

        // Act
        var list = sheet.StyleRules
            .Where(r => HasStandardPseudoElementSelector(r.Selector, negate: nonStandard));

        // Assert
        Assert.Equal(expectedCount, list.Count());
    }

    [Theory]
    [InlineData(false, false, 0)]
    [InlineData(false, true, 0)]
    [InlineData(true, false, 1)]
    [InlineData(true, true, 1)]
    public void InvalidSelectorHandlingUsesSelectorOption(
        bool tolerateInvalidSelectors,
        bool tolerateInvalidValues,
        int expectedStyleRuleCount)
    {
        var parser = new StylesheetParser(
            tolerateInvalidSelectors: tolerateInvalidSelectors,
            tolerateInvalidValues: tolerateInvalidValues);
        var stylesheet = parser.Parse(":bogus-pseudo { color: red; }");

        Assert.Equal(expectedStyleRuleCount, stylesheet.StyleRules.Count());
    }

    [Theory]
    [InlineData(":host")]
    [InlineData(":defined")]
    [InlineData(":modal")]
    [InlineData(":fullscreen")]
    [InlineData(":picture-in-picture")]
    [InlineData(":autofill")]
    [InlineData(":user-valid")]
    [InlineData(":user-invalid")]
    [InlineData(":popover-open")]
    [InlineData(":open")]
    [InlineData(":target-within")]
    [InlineData(":local-link")]
    [InlineData(":current")]
    [InlineData(":past")]
    [InlineData(":future")]
    [InlineData(":playing")]
    [InlineData(":paused")]
    [InlineData(":seeking")]
    [InlineData(":buffering")]
    [InlineData(":stalled")]
    [InlineData(":muted")]
    [InlineData(":volume-locked")]
    [InlineData(":host(.theme)")]
    [InlineData(":host-context(.theme)")]
    [InlineData(":state(--loaded)")]
    [InlineData("::placeholder")]
    [InlineData("::backdrop")]
    [InlineData("::file-selector-button")]
    [InlineData("::details-content")]
    [InlineData("::target-text")]
    [InlineData("::spelling-error")]
    [InlineData("::grammar-error")]
    [InlineData("::cue")]
    [InlineData("::cue-region")]
    [InlineData("::view-transition")]
    [InlineData("::part(label)")]
    [InlineData("::slotted(span)")]
    [InlineData("::highlight(search)")]
    [InlineData("::cue(b)")]
    [InlineData("::view-transition-group(root)")]
    [InlineData("::view-transition-image-pair(root)")]
    [InlineData("::view-transition-old(root)")]
    [InlineData("::view-transition-new(root)")]
    public void AdditionalPseudoSelectorsParseAndRoundTrip(string selector)
    {
        var sheet = new StylesheetParser().Parse(selector + " { color: red }");

        var rule = Assert.Single(sheet.StyleRules);
        Assert.Equal(selector, rule.SelectorText);
    }

    [Theory]
    [InlineData(":host")]
    [InlineData(":host(.theme)")]
    [InlineData(":defined")]
    [InlineData(":state(--loaded)")]
    [InlineData("::backdrop")]
    [InlineData("::part(label)")]
    [InlineData("::highlight(search)")]
    public void AdditionalPseudoSelectorDoesNotInvalidateSelectorList(string selector)
    {
        var sheet = new StylesheetParser().Parse($":root, {selector} {{ --brand: blue }}");

        var rule = Assert.Single(sheet.StyleRules);
        var list = Assert.IsType<ListSelector>(rule.Selector);
        Assert.Equal(2, list.Length);
        Assert.Equal(":root", list[0].Text);
        Assert.Equal(selector, list[1].Text);
    }

    [Fact]
    public void RootHostListKeepsBothSelectors()
    {
        var sheet = new StylesheetParser().Parse(":root, :host { --x: 1 }");

        var rule = Assert.Single(sheet.StyleRules);
        Assert.Equal(":root,:host", rule.SelectorText);
    }

    [Theory]
    [InlineData(":HOST( .a )", ":HOST(.a)")]
    [InlineData(":host( .a )", ":host(.a)")]
    [InlineData("::highlight( search )", "::highlight(search)")]
    [InlineData("::part( a  b )", "::part(a  b)")]
    public void AdditionalPseudoSelectorsTrimArguments(string authored, string expected)
    {
        var sheet = new StylesheetParser().Parse(authored + " { color: red }");

        var rule = Assert.Single(sheet.StyleRules);
        Assert.Equal(expected, rule.SelectorText);
    }

    [Fact]
    public void FunctionalPseudoElementKeepsItsArgument()
    {
        var sheet = new StylesheetParser().Parse("::part(a) { color: red } ::part(b) { color: blue }");

        Assert.Equal(new[] { "::part(a)", "::part(b)" }, sheet.StyleRules.Select(r => r.SelectorText));
    }

    [Fact]
    public void HostPseudoClassExposesClassName()
    {
        var sheet = new StylesheetParser().Parse(":host { color: red }");

        var selector = Assert.IsType<PseudoClassSelector>(Assert.Single(sheet.StyleRules).Selector);
        Assert.Equal(PseudoClassNames.Host, selector.Class);
    }

    [Theory]
    [InlineData("p, :bogus-pseudo { color: red }")]
    [InlineData("p, ::bogus-pseudo { color: red }")]
    [InlineData("p, ::bogus-pseudo(x) { color: red }")]
    [InlineData("p, :bogus-fn(x) { color: red }")]
    public void UnknownPseudoSelectorStillInvalidatesTheList(string css)
    {
        var sheet = new StylesheetParser().Parse(css);

        Assert.Empty(sheet.StyleRules);
    }

    [Theory]
    // "Whitespace is permitted on either side of the + or - that separates the An and B parts when both
    // are present" (CSS Syntax 3 6.1), which lists "3n + 1" among its valid examples. The sign then
    // arrives as a standalone delim token rather than as part of a signed <number>.
    [InlineData(":nth-child(10n + 1)", 10, 1)]
    [InlineData(":nth-child(10n - 1)", 10, -1)]
    [InlineData(":nth-child(2n + 0)", 2, 0)]
    [InlineData(":nth-child(-2n + 3)", -2, 3)]
    [InlineData(":nth-child( 10n  +  1 )", 10, 1)]
    // The compact form has always worked and must keep working.
    [InlineData(":nth-child(10n+1)", 10, 1)]
    [InlineData(":nth-child(10n-1)", 10, -1)]
    [InlineData(":nth-child(odd)", 2, 1)]
    [InlineData(":nth-child(even)", 2, 0)]
    public void NthChildAcceptsAnBWithAndWithoutSpaces(string selector, int step, int offset)
    {
        var sheet = new StylesheetParser().Parse(selector + " { color: red }");

        Assert.Equal(1, sheet.Rules.Length);
        var child = Assert.IsAssignableFrom<ChildSelector>(((StyleRule)sheet.Rules[0]).Selector);
        Assert.Equal(step, child.Step);
        Assert.Equal(offset, child.Offset);
    }

    [Theory]
    [InlineData(":nth-last-child(3n + 2)", 3, 2)]
    [InlineData(":nth-of-type(3n + 2)", 3, 2)]
    [InlineData(":nth-last-of-type(3n + 2)", 3, 2)]
    public void NthVariantsAcceptSpacedSign(string selector, int step, int offset)
    {
        var sheet = new StylesheetParser().Parse(selector + " { color: red }");

        Assert.Equal(1, sheet.Rules.Length);
        var child = Assert.IsAssignableFrom<ChildSelector>(((StyleRule)sheet.Rules[0]).Selector);
        Assert.Equal(step, child.Step);
        Assert.Equal(offset, child.Offset);
    }

    [Theory]
    [InlineData("li:nth-child(2 of .a)", "li:nth-child(0n+2 of .a)", 2, 1)]
    [InlineData(":nth-child(odd of .a, #b > c)", ":nth-child(2n+1 of .a,#b>c)", 1, 1, 1)]
    [InlineData(":nth-last-child(-n+3 of li:not(.a))", ":nth-last-child(-1n+3 of li:not(.a))", 2, 1)]
    [InlineData(":nth-child(2n+1)", ":nth-child(2n+1)", 1, 0)]
    public void NthChildKeepsItsOfSelector(string selector, string expected, byte classes, byte types, byte ids = 0)
    {
        var rule = (StyleRule)new StylesheetParser().Parse(selector + " { color: red }").Rules[0];

        Assert.Equal(expected, rule.SelectorText);
        Assert.Equal(expected + " { color: rgb(255, 0, 0) }", rule.ToCss());
        Assert.Equal(new Priority(0, ids, classes, types), rule.Selector.Specificity);
    }

    [Theory]
    // The production requires a <signless-integer> after a standalone sign, so a second sign is invalid.
    // CSS Syntax 3 6.1 lists "3n + -6" among its invalid examples.
    [InlineData(":nth-child(3n + -6)")]
    [InlineData(":nth-child(10n + -1)")]
    [InlineData(":nth-child(10n + +1)")]
    [InlineData(":nth-child(10n + + 1)")]
    [InlineData(":nth-child(10n + n)")]
    // 6.1's invalid whitespace examples: the An part and the leading sign may not be split.
    [InlineData(":nth-child(3 n)")]
    [InlineData(":nth-child(+ 2n)")]
    [InlineData(":nth-child(+ 2)")]
    public void NthChildRejectsMalformedSpacedOffset(string selector)
    {
        var sheet = new StylesheetParser().Parse(selector + " { color: red }");

        Assert.Equal(0, sheet.Rules.Length);
    }

    [Theory]
    // ::marker is a standard pseudo-element (CSS Lists 3 6.1). It was unregistered, so a rule using it
    // was rejected wholesale rather than parsed. Only the two-colon form exists - unlike ::before/::after,
    // ::marker has no one-colon legacy spelling.
    [InlineData("li::marker", "li::marker")]
    [InlineData("::marker", "::marker")]
    public void MarkerPseudoElementIsParsed(string selector, string expectedText)
    {
        var sheet = new StylesheetParser().Parse(selector + " { color: red }");

        Assert.Equal(1, sheet.Rules.Length);
        Assert.Equal(expectedText, ((StyleRule)sheet.Rules[0]).SelectorText);
    }

    [Fact]
    public void MarkerPseudoElementProducesPseudoElementSelector()
    {
        var sheet = new StylesheetParser().Parse("li::marker { color: red }");
        var selector = ((StyleRule)sheet.Rules[0]).Selector;
        var subject = selector is CompoundSelector compound ? compound.Last() : selector;

        var pseudo = Assert.IsType<PseudoElementSelector>(subject);
        Assert.Equal("marker", pseudo.Name);
    }

    private static bool HasStandardPseudoElementSelector(ISelector selector, bool negate = false)
    {
        if (selector is PseudoElementSelector pes)
            return negate ^ StandardPseudoElementNames.Contains(pes.Name);
        else if (selector is CompoundSelector comp)
            return HasStandardPseudoElementSelector(comp.Last(), negate);
        else if (selector is ListSelector list)
            return list.Any(s => HasStandardPseudoElementSelector(s, negate));
        else if (selector is ComplexSelector complex)
            return HasStandardPseudoElementSelector(complex.Last().Selector, negate);
        return false;
    }

    private async Task<Stylesheet> ParseBootstrapAsync(bool tolerateInvalidSelectors = false)
    {
        await using var stream = GetStream("bootstrap.css");
        var parser = new StylesheetParser(tolerateInvalidSelectors: tolerateInvalidSelectors);
        return await parser.ParseAsync(stream);
    }

    private Stream GetStream(string fileName)
    {
        var fullyQualifiedName = $"{GetType().Namespace}.{fileName}";
        return GetType().Assembly.GetManifestResourceStream(fullyQualifiedName);
    }
}