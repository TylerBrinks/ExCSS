namespace ExCSS
{
    public sealed class NamespaceSelector : SelectorBase
    {
        private NamespaceSelector(string prefix) : base(Priority.Zero, prefix,
            prefix.Is(Keywords.Asterisk) ? prefix : prefix.StylesheetIdentifier())
        {
        }

        public static NamespaceSelector Create(string prefix)
        {
            return new NamespaceSelector(prefix);
        }
    }
}