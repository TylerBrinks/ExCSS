using System.IO;

namespace ExCSS
{
    public abstract class ChildSelector : StylesheetNode, ISelector
    {
        private readonly string _name;
        public int Step { get; private set; }
        public int Offset { get; private set; }
        protected ISelector Kind;

        protected ChildSelector(string name)
        {
            _name = name;
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            var a = Step.ToString();

            var b = Offset switch
            {
                > 0 => "+" + Offset,
                < 0 => Offset.ToString(),
                _ => string.Empty
            };

            // Without an "of S" clause the kind is the universal selector, which is left out.
            var kind = Kind is null or AllSelector ? string.Empty : " of " + Kind.ToCss(formatter);

            writer.Write(":{0}({1}n{2}{3})", _name, a, b, kind);
        }

        // "of S" adds the specificity of the most specific selector in S (CSS Selectors 4 16.1).
        public Priority Specificity => Kind is null ? Priority.OneClass : Priority.OneClass + Kind.Specificity;
        public string Text => this.ToCss();

        internal ChildSelector With(int step, int offset, ISelector kind)
        {
            Step = step;
            Offset = offset;
            Kind = kind;
            return this;
        }
    }
}