using System;

using Avalonia;
using Avalonia.Controls;

namespace SourceGit.Views
{
    /// <summary>
    ///     Lays its child out at its natural width and shifts it left by <see cref="Offset"/>,
    ///     clipping what falls outside. Used by the compact commit rows so every row's second
    ///     line scrolls by the same shared offset while the graph and the first line stay put.
    /// </summary>
    public class HorizontalOffsetDecorator : Decorator
    {
        public static readonly StyledProperty<bool> IsScrollableProperty =
            AvaloniaProperty.Register<HorizontalOffsetDecorator, bool>(nameof(IsScrollable));

        public bool IsScrollable
        {
            get => GetValue(IsScrollableProperty);
            set => SetValue(IsScrollableProperty, value);
        }

        public static readonly StyledProperty<double> OffsetProperty =
            AvaloniaProperty.Register<HorizontalOffsetDecorator, double>(nameof(Offset));

        public double Offset
        {
            get => GetValue(OffsetProperty);
            set => SetValue(OffsetProperty, value);
        }

        /// <summary>
        ///     How far the child extends past the visible width, as of the last arrange.
        /// </summary>
        public double Overflow { get; private set; }

        static HorizontalOffsetDecorator()
        {
            AffectsMeasure<HorizontalOffsetDecorator>(IsScrollableProperty);
            AffectsArrange<HorizontalOffsetDecorator>(OffsetProperty);
        }

        public HorizontalOffsetDecorator()
        {
            ClipToBounds = true;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var child = Child;
            if (child == null)
                return new Size();

            if (!IsScrollable)
            {
                child.Measure(availableSize);
                return child.DesiredSize;
            }

            child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
            var desired = child.DesiredSize;
            var width = double.IsInfinity(availableSize.Width) ? desired.Width : Math.Min(desired.Width, availableSize.Width);
            return new Size(width, desired.Height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var child = Child;
            if (child == null)
            {
                Overflow = 0;
                return finalSize;
            }

            if (!IsScrollable)
            {
                Overflow = 0;
                child.Arrange(new Rect(finalSize));
                return finalSize;
            }

            var width = Math.Max(child.DesiredSize.Width, finalSize.Width);
            Overflow = width - finalSize.Width;

            var offset = Math.Clamp(Offset, 0, Overflow);
            child.Arrange(new Rect(-offset, 0, width, finalSize.Height));
            return finalSize;
        }
    }
}
