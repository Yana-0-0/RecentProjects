using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using System.Text.RegularExpressions;

namespace RecentProjectControl.Behaviors
{
    /// <summary>
    /// Поведение для подсветки текста в TextBlock с использованием Inline элементов
    /// </summary>
    public static class TextHighlightBehavior
    {
        #region Attached Properties

        /// <summary>
        /// Defines the Text attached property.
        /// </summary>
        public static readonly AttachedProperty<string> TextProperty =
            AvaloniaProperty.RegisterAttached<TextBlock, string>(
                "Text",
                typeof(TextHighlightBehavior));

        /// <summary>
        /// Defines the HighlightText attached property.
        /// </summary>
        public static readonly AttachedProperty<string> HighlightTextProperty =
            AvaloniaProperty.RegisterAttached<TextBlock, string>(
                "HighlightText",
                typeof(TextHighlightBehavior));

        /// <summary>
        /// Defines the HighlightBrush attached property.
        /// </summary>
        public static readonly AttachedProperty<IBrush> HighlightBrushProperty =
            AvaloniaProperty.RegisterAttached<TextBlock, IBrush>(
                "HighlightBrush",
                typeof(TextHighlightBehavior),
                Brushes.Yellow);

        #endregion

        #region Static Constructor

        /// <summary>
        /// Инициализирует статические обработчики изменений свойств
        /// </summary>
        static TextHighlightBehavior()
        {
            TextProperty.Changed.AddClassHandler<TextBlock>(OnHighlightPropertiesChanged);
            HighlightTextProperty.Changed.AddClassHandler<TextBlock>(OnHighlightPropertiesChanged);
            HighlightBrushProperty.Changed.AddClassHandler<TextBlock>(OnHighlightPropertiesChanged);
        }

        #endregion

        #region Property Accessors

        /// <summary>
        /// Получает значение свойства Text для указанного TextBlock
        /// </summary>
        public static string GetText(TextBlock obj) => obj.GetValue(TextProperty);

        /// <summary>
        /// Устанавливает значение свойства Text для указанного TextBlock
        /// </summary>
        public static void SetText(TextBlock obj, string value) => obj.SetValue(TextProperty, value);

        /// <summary>
        /// Получает значение свойства HighlightText для указанного TextBlock
        /// </summary>
        public static string GetHighlightText(TextBlock obj) => obj.GetValue(HighlightTextProperty);

        /// <summary>
        /// Устанавливает значение свойства HighlightText для указанного TextBlock
        /// </summary>
        public static void SetHighlightText(TextBlock obj, string value) => obj.SetValue(HighlightTextProperty, value);

        /// <summary>
        /// Получает значение свойства HighlightBrush для указанного TextBlock
        /// </summary>
        public static IBrush GetHighlightBrush(TextBlock obj) => obj.GetValue(HighlightBrushProperty);

        /// <summary>
        /// Устанавливает значение свойства HighlightBrush для указанного TextBlock
        /// </summary>
        public static void SetHighlightBrush(TextBlock obj, IBrush value) => obj.SetValue(HighlightBrushProperty, value);

        #endregion

        #region Private Methods

        /// <summary>
        /// Обработчик изменений свойств подсветки
        /// </summary>
        private static void OnHighlightPropertiesChanged(TextBlock textBlock, AvaloniaPropertyChangedEventArgs e)
        {
            UpdateHighlight(textBlock);
        }

        /// <summary>
        /// Обновляет подсветку текста в TextBlock
        /// </summary>
        private static void UpdateHighlight(TextBlock textBlock)
        {
            var text = GetText(textBlock);
            var highlightText = GetHighlightText(textBlock);
            var highlightBrush = GetHighlightBrush(textBlock);

            textBlock.Inlines.Clear();

            if (string.IsNullOrEmpty(text))
                return;

            if (string.IsNullOrEmpty(highlightText))
            {
                textBlock.Inlines.Add(new Run { Text = text });
                return;
            }

            ApplyHighlight(textBlock.Inlines, text, highlightText, highlightBrush);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Применяет подсветку текста в коллекции Inline элементов
        /// </summary>
        /// <param name="inlines">Коллекция Inline элементов</param>
        /// <param name="text">Исходный текст</param>
        /// <param name="highlightText">Текст для подсветки</param>
        /// <param name="highlightBrush">Кисть для подсветки</param>
        public static void ApplyHighlight(InlineCollection inlines, string text, string highlightText, IBrush highlightBrush)
        {
            int currentIndex = 0;

            // Ищем все вхождения текста для подсветки (без учета регистра)
            var matches = Regex.Matches(text, Regex.Escape(highlightText), RegexOptions.IgnoreCase);

            foreach (Match match in matches)
            {
                // Добавляем текст перед совпадением
                if (match.Index > currentIndex)
                {
                    string beforeMatch = text.Substring(currentIndex, match.Index - currentIndex);
                    inlines.Add(new Run { Text = beforeMatch });
                }

                // Добавляем подсвеченный текст
                string matchedText = text.Substring(match.Index, match.Length);
                inlines.Add(new Run
                {
                    Text = matchedText,
                    Background = highlightBrush
                });

                currentIndex = match.Index + match.Length;
            }

            // Добавляем оставшийся текст после последнего совпадения
            if (currentIndex < text.Length)
            {
                string afterMatch = text.Substring(currentIndex);
                inlines.Add(new Run { Text = afterMatch });
            }

            // Если совпадений не найдено, добавляем весь текст как есть
            if (inlines.Count == 0)
            {
                inlines.Add(new Run { Text = text });
            }
        }

        #endregion
    }
}