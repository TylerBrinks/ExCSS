using System.IO;

namespace ExCSS
{
    public abstract class SelectorBase : StylesheetNode, ISelector
    {
        private readonly string _css;

        protected SelectorBase(Priority specificity, string text) : this(specificity, text, text)
        {
        }

        // The text has the names as they are, and the CSS has them escaped where needed.
        internal SelectorBase(Priority specificity, string text, string css)
        {
            Specificity = specificity;
            Text = text;
            _css = css;
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            writer.Write(_css);
        }

        public Priority Specificity { get; }
        public string Text { get; }
    }
}