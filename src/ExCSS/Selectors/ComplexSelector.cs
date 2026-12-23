using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ExCSS
{
    public sealed class ComplexSelector : StylesheetNode, ISelector, IEnumerable<CombinatorSelector>
    {
        private readonly List<CombinatorSelector> _selectors;

        public ComplexSelector()
        {
            _selectors = new List<CombinatorSelector>();
        }

        public string Text => Format(selector => selector.Text);
        public int Length => _selectors.Count;
        public bool IsReady { get; private set; }

        public CombinatorSelector this[int index] => _selectors[index];

        /// <summary>The compounds and their combinators in source order, without copying them.</summary>
        public IReadOnlyList<CombinatorSelector> Entries => _selectors;

        /// <summary>The last compound (the subject), or <c>null</c> for an empty selector.</summary>
        public ISelector Subject => _selectors.Count > 0 ? _selectors[_selectors.Count - 1].Selector : null;

        public Priority Specificity
        {
            get
            {
                var sum = new Priority();
                var n = _selectors.Count;

                for (var i = 0; i < n; i++) sum += _selectors[i].Selector.Specificity;

                return sum;
            }
        }

        public override void ToCss(TextWriter writer, IStyleFormatter formatter)
        {
            writer.Write(Format(selector => selector.ToCss(formatter)));
        }

        // The last entry has no delimiter.
        private string Format(Func<ISelector, string> format)
        {
            return string.Concat(_selectors.Select(entry => format(entry.Selector) + entry.Delimiter));
        }

        public void ConcludeSelector(ISelector selector)
        {
            if (IsReady) return;

            _selectors.Add(new CombinatorSelector
            {
                Selector = selector,
                Delimiter = null
            });
            IsReady = true;
        }

        public void AppendSelector(ISelector selector, Combinator combinator)
        {
            if (!IsReady)
                _selectors.Add(new CombinatorSelector
                {
                    Selector = combinator.Change(selector),
                    Delimiter = combinator.Delimiter,
                });
        }

        public IEnumerator<CombinatorSelector> GetEnumerator()
        {
            return _selectors.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}