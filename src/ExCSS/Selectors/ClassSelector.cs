namespace ExCSS
{
    public sealed class ClassSelector : SelectorBase
    {
        private ClassSelector(string name) : base(Priority.OneClass, $".{name}", $".{name.StylesheetIdentifier()}")
        {
            Class = name;
        }

        public string Class { get; }

        public static ClassSelector Create(string name)
        {
            return new ClassSelector(name);
        }
    }
}