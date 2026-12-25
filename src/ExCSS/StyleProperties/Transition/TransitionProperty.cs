namespace ExCSS
{
    using static Converters;

    internal sealed class TransitionProperty : ShorthandProperty
    {
        // 'none' is only valid on its own, not as one of several transitions (CSS Transitions 1, 2.5).
        internal static readonly IValueConverter ListConverter = new UnlistedKeywordValueConverter(WithAny(
            AnimatableConverter.OrNone().Option().For(PropertyNames.TransitionProperty),
            TimeConverter.Option().For(PropertyNames.TransitionDuration),
            TransitionConverter.Option().For(PropertyNames.TransitionTimingFunction),
            TimeConverter.Option().For(PropertyNames.TransitionDelay),
            TimelineConverters.TransitionBehavior.Option().For(PropertyNames.TransitionBehavior)).FromList(), Keywords.None).OrDefault();

        internal TransitionProperty()
            : base(PropertyNames.Transition)
        {
        }

        internal override IValueConverter Converter => ListConverter;
    }
}