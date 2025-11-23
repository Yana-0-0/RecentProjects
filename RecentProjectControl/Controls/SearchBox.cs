using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace RecentProjectControl.Controls
{
    /// <summary>
    /// Контрол поиска
    /// </summary>
    public class SearchBox : TemplatedControl
    {
        public static readonly StyledProperty<string> SearchTextProperty =
            AvaloniaProperty.Register<SearchBox, string>(nameof(SearchText));

        /// <summary>
        /// Текст поиска
        /// </summary>
        public string SearchText
        {
            get => GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }
    }
}