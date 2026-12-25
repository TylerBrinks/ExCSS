using System.Collections.Generic;
using System.Linq;

namespace ExCSS
{
    /// <summary>
    /// Wraps a list converter so it refuses a keyword that is only valid when it is not part of a list of several items,
    /// like <c>none</c> in the <c>transition</c> shorthand.
    /// </summary>
    internal sealed class UnlistedKeywordValueConverter : IValueConverter
    {
        private readonly IValueConverter _converter;
        private readonly string _keyword;

        public UnlistedKeywordValueConverter(IValueConverter converter, string keyword)
        {
            _converter = converter;
            _keyword = keyword;
        }

        public IPropertyValue Convert(IEnumerable<Token> value)
        {
            var items = value.ToList();

            return items.Count > 1 && items.Any(item => item.Any(token => TimelineGrammar.IsKeyword(token, _keyword)))
                ? null
                : _converter.Convert(value);
        }

        public IPropertyValue Construct(Property[] properties) => _converter.Construct(properties);
    }
}
