using System;

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SourceGit.Views
{
    /// <summary>
    ///     Unified diff shown inside the commit info page, sized to its whole content.
    /// </summary>
    public partial class InlineTextDiffView : UserControl
    {
        // Without its own scrolling the editor lays out every line at once on the UI thread,
        // which freezes the app on huge diffs. Those go to the Changes tab, which only lays out what is visible
        public const int MaxInlineLines = 1000;

        public InlineTextDiffView()
        {
            InitializeComponent();
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);

            var tooLarge = DataContext is ViewModels.CombinedTextDiff { Data: { } data } && data.Lines.Count > MaxInlineLines;
            TooLargeTip.IsVisible = tooLarge;
            DiffHost.Content = tooLarge ? null : DataContext;
        }

        private void OnOpenInChangesTab(object sender, RoutedEventArgs e)
        {
            if (this.FindAncestorOfType<ListBoxItem>()?.DataContext is Models.Change change)
                this.FindAncestorOfType<CommitDetail>()?.ShowInChangesTab(change);

            e.Handled = true;
        }
    }
}
