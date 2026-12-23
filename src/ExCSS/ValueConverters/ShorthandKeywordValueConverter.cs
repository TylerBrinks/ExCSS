using System.Collections.Generic;

namespace ExCSS
{
    /// <summary>
    /// Matches a keyword that is only valid in a shorthand and stands for a set of longhand values, such as
    /// the <c>none</c> of <c>flex</c>, which means <c>0 0 auto</c>.
    /// </summary>
    internal sealed class ShorthandKeywordValueConverter : IValueConverter
    {
        private readonly string _keyword;
        private readonly Dictionary<string, TokenValue> _longhands;

        /// <param name="keyword">The keyword to match.</param>
        /// <param name="longhands">The value the keyword gives to each longhand, by property name.</param>
        public ShorthandKeywordValueConverter(string keyword, Dictionary<string, TokenValue> longhands)
        {
            _keyword = keyword;
            _longhands = longhands;
        }

        public IPropertyValue Convert(IEnumerable<Token> value)
        {
            return value.Is(_keyword) ? new KeywordValue(_keyword, _longhands, value) : null;
        }

        // The longhands hold plain values, so the shorthand's main converter rebuilds it from them.
        public IPropertyValue Construct(Property[] properties) => null;

        private sealed class KeywordValue : IPropertyValue
        {
            private readonly Dictionary<string, TokenValue> _longhands;

            public KeywordValue(string keyword, Dictionary<string, TokenValue> longhands, IEnumerable<Token> tokens)
            {
                _longhands = longhands;
                CssText = keyword;
                Original = new TokenValue(tokens);
            }

            public string CssText { get; }

            public TokenValue Original { get; }

            public TokenValue ExtractFor(string name)
            {
                return _longhands.TryGetValue(name, out var value) ? value : Original;
            }
        }
    }
}
