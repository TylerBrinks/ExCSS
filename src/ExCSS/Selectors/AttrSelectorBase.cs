using System;

namespace ExCSS
{
    public abstract class AttrSelectorBase : SelectorBase, IAttrSelector
    {
        protected AttrSelectorBase(string attribute, string value, string text)
            : this(attribute, value, text, AttrCaseSensitivity.Default)
        {
        }

        protected AttrSelectorBase(string attribute, string value, string text, AttrCaseSensitivity caseSensitivity)
            : base(Priority.OneClass, text, EscapeName(attribute, text))
        {
            Attribute = attribute;
            Value = value;
            CaseSensitivity = caseSensitivity;
        }

        public string Attribute { get; }
        public string Value { get; }
        public AttrCaseSensitivity CaseSensitivity { get; }

        // The text starts with "[name", where the name can have a namespace prefix ("ns|name" or "*|name").
        private static string EscapeName(string attribute, string text)
        {
            var start = string.Concat("[", attribute);
            if (string.IsNullOrEmpty(attribute) || !text.StartsWith(start, StringComparison.Ordinal)) return text;

            var separator = attribute.IndexOf('|');
            var name = attribute.Substring(separator + 1).StylesheetIdentifier();

            if (separator >= 0)
            {
                var prefix = attribute.Substring(0, separator);
                if (!prefix.Is(Keywords.Asterisk)) prefix = prefix.StylesheetIdentifier();
                name = string.Concat(prefix, Combinators.Pipe, name);
            }

            return string.Concat("[", name, text.Substring(start.Length));
        }

        internal static string Flag(AttrCaseSensitivity caseSensitivity)
        {
            return caseSensitivity switch
            {
                AttrCaseSensitivity.Insensitive => " i",
                AttrCaseSensitivity.Sensitive => " s",
                _ => string.Empty
            };
        }
    }
}