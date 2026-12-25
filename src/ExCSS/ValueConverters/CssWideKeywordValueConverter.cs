using System.Collections.Generic;
using System.Linq;

namespace ExCSS
{
    /// <summary>
    /// Adds the CSS-wide keywords (<c>inherit</c>, <c>initial</c>, <c>unset</c>, ...) to the converter of a
    /// shorthand. A CSS-wide keyword is only valid as the whole value (CSS Cascade 4 7.3), so longhands that
    /// mix one with other values cannot be written as the shorthand. The exception is <c>initial</c>, which
    /// is what a longhand holds when the shorthand leaves it out.
    /// </summary>
    internal sealed class CssWideKeywordValueConverter : IValueConverter
    {
        private readonly IValueConverter _converter;
        private readonly IValueConverter _converterOrKeyword;

        /// <param name="converter">The shorthand's own converter, in which every longhand is optional.</param>
        public CssWideKeywordValueConverter(IValueConverter converter)
        {
            _converter = converter;
            _converterOrKeyword = converter.OrGlobalValue();
        }

        public IPropertyValue Convert(IEnumerable<Token> value) => _converterOrKeyword.Convert(value);

        public IPropertyValue Construct(Property[] properties)
        {
            if (properties.All(IsPart) && !properties.All(m => m.IsInitial)) return _converter.Construct(properties);

            // All longhands share one CSS-wide keyword: so does the shorthand.
            var text = properties[0].Value;

            return properties.All(m => m.Value.Is(text)) ? Convert(TokenValue.FromString(text)) : null;
        }

        // A longhand that holds var() or a CSS-wide keyword other than "initial" cannot be one part of the value.
        private bool IsPart(Property property)
        {
            return property.IsInitial || _converter.Convert(property.DeclaredValue.Original) != null;
        }
    }
}
