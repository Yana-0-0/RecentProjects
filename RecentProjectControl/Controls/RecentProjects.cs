using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using RecentProjectControl.ViewModels;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace RecentProjectControl.Controls
{
    /// <summary>
    /// Контрол для отображения и управления списком последних проектов
    /// </summary>
    public class RecentProjects : TemplatedControl
    {
        #region Styled Properties

        public static readonly StyledProperty<ObservableCollection<RecentProjectsViewModel>> ProjectsProperty =
            AvaloniaProperty.Register<RecentProjects, ObservableCollection<RecentProjectsViewModel>>(nameof(Projects));

        public static readonly StyledProperty<string> SearchTextProperty =
            AvaloniaProperty.Register<RecentProjects, string>(nameof(SearchText));

        #endregion

        #region Public Properties

        /// <summary>
        /// Коллекция всех проектов
        /// </summary>
        public ObservableCollection<RecentProjectsViewModel> Projects
        {
            get => GetValue(ProjectsProperty);
            set => SetValue(ProjectsProperty, value);
        }

        /// <summary>
        /// Текст для фильтрации проектов
        /// </summary>
        public string SearchText
        {
            get => GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }

        /// <summary>
        /// Отфильтрованная и отсортированная коллекция проектов
        /// </summary>
        public ObservableCollection<RecentProjectsViewModel> FilteredProjects { get; } = new ObservableCollection<RecentProjectsViewModel>();

        #endregion

        #region Private Fields

        private ScrollViewer _scrollViewer = null!;
        private ScrollBar _customScrollBar = null!;
        private SearchBox? _searchBox;
        private bool _isScrollingFromCustomBar = false;
        private bool _isTemplateApplied = false;

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует новый экземпляр контрола последних проектов
        /// </summary>
        public RecentProjects()
        {
            Projects = new ObservableCollection<RecentProjectsViewModel>();
        }

        #endregion

        #region Template Methods

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);

            InitializeTemplateElements(e);
            SetupEventHandlers();

            _isTemplateApplied = true;
            SortAndFilterProjects();

            // Обновляем скроллбар после загрузки
            Dispatcher.UIThread.Post(() =>
            {
                UpdateScrollBar();
                ScrollToTop();
            }, DispatcherPriority.Loaded);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            // Обновляем фильтрацию при изменении текста поиска или коллекции проектов
            if (change.Property == SearchTextProperty || change.Property == ProjectsProperty)
            {
                SortAndFilterProjects();
                if (_isTemplateApplied)
                {
                    CloseAllContextMenus();
                }
            }
        }

        /// <inheritdoc/>
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            CloseAllContextMenus();
        }

        #endregion

        #region Private Methods - Template Initialization

        /// <summary>
        /// Инициализирует элементы шаблона
        /// </summary>
        private void InitializeTemplateElements(TemplateAppliedEventArgs e)
        {
            _searchBox = e.NameScope.Find<SearchBox>("PART_SearchBox");
            _scrollViewer = e.NameScope.Find<ScrollViewer>("PART_ScrollViewer")
                ?? throw new NullReferenceException("PART_ScrollViewer not found");
            _customScrollBar = e.NameScope.Find<ScrollBar>("PART_CustomScrollBar")
                ?? throw new NullReferenceException("PART_CustomScrollBar not found");
        }

        /// <summary>
        /// Настраивает обработчики событий
        /// </summary>
        private void SetupEventHandlers()
        {
            _customScrollBar.ValueChanged += OnCustomScrollBarValueChanged;
            _scrollViewer.ScrollChanged += OnScrollViewerScrollChanged;
            PointerWheelChanged += OnPointerWheelChanged;

            // Подписываемся на изменение коллекции проектов
            Projects.CollectionChanged += (s, e) => SortAndFilterProjects();
        }

        #endregion

        #region Private Methods - Projects Filtering

        /// <summary>
        /// Сортирует и фильтрует проекты по тексту поиска и дате изменения
        /// </summary>
        private void SortAndFilterProjects()
        {
            FilteredProjects.Clear();

            // Фильтруем проекты по тексту поиска (без учета регистра)
            var filtered = string.IsNullOrEmpty(SearchText)
                ? Projects
                : Projects.Where(p => p.FileName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true);

            // Сортируем по дате изменения (сначала новые)
            var sorted = filtered.OrderByDescending(p => p.ModifiedDate);

            foreach (var project in sorted)
            {
                FilteredProjects.Add(project);
            }

            if (_isTemplateApplied)
            {
                UpdateScrollBar();
            }
        }

        #endregion

        #region Private Methods - Context Menu Management

        /// <summary>
        /// Закрывает все открытые контекстные меню в контроле
        /// </summary>
        private void CloseAllContextMenus()
        {
            if (_scrollViewer.Content is ItemsControl itemsControl)
            {
                CloseContextMenusInVisualTree(itemsControl);
            }
        }

        /// <summary>
        /// Рекурсивно закрывает контекстные меню в визуальном дереве
        /// </summary>
        private void CloseContextMenusInVisualTree(Visual visual)
        {
            foreach (var child in visual.GetVisualChildren())
            {
                if (child is Border { ContextMenu: { IsOpen: true } } border)
                {
                    border.ContextMenu.Close();
                }

                CloseContextMenusInVisualTree(child);
            }
        }

        #endregion

        #region Private Methods - Scroll Bar Implementation

        /// <summary>
        /// Обновляет состояние и параметры кастомного скроллбара
        /// </summary>
        private void UpdateScrollBar()
        {
            double extent = _scrollViewer.Extent.Height;
            double viewport = _scrollViewer.Viewport.Height;

            bool shouldShowScroll = extent > viewport && viewport > 0;

            if (shouldShowScroll)
            {
                _customScrollBar.Opacity = 1;
                _customScrollBar.IsHitTestVisible = true;
                _customScrollBar.Minimum = 0;
                _customScrollBar.Maximum = Math.Max(0, extent - viewport);
                _customScrollBar.ViewportSize = viewport;

                UpdateScrollBarValueFromScrollViewer();
            }
            else
            {
                ResetScrollBar();
            }
        }

        /// <summary>
        /// Синхронизирует значение скроллбара с позицией ScrollViewer
        /// </summary>
        private void UpdateScrollBarValueFromScrollViewer()
        {
            if (_isScrollingFromCustomBar) return;

            // Инвертируем Value скроллбара: scroll вверху -> Value минимален (0), внизу -> максимум
            _customScrollBar.Value = _customScrollBar.Maximum - _scrollViewer.Offset.Y;
        }

        /// <summary>
        /// Сбрасывает состояние скроллбара
        /// </summary>
        private void ResetScrollBar()
        {
            _customScrollBar.Opacity = 0;
            _customScrollBar.IsHitTestVisible = false;
            _customScrollBar.Value = 0;
        }

        /// <summary>
        /// Прокручивает список к началу
        /// </summary>
        private void ScrollToTop()
        {
            _scrollViewer.Offset = new Vector(0, 0);
            _customScrollBar.Value = _customScrollBar.Maximum;
        }

        /// <summary>
        /// Возвращает скорость прокрутки колесиком мыши из ресурсов
        /// </summary>
        private double GetScrollWheelSpeed()
        {
            var resource = this.FindResource("ScrollWheelSpeed");
            return resource is double speed ? speed : 50.0;
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Обработчик изменения значения кастомного скроллбара
        /// </summary>
        private void OnCustomScrollBarValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            _isScrollingFromCustomBar = true;

            // Инвертируем позицию прокрутки для ScrollViewer
            double invertedValue = _customScrollBar.Maximum - e.NewValue;
            _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, invertedValue);

            _isScrollingFromCustomBar = false;
            CloseAllContextMenus();
        }

        /// <summary>
        /// Обработчик прокрутки основного ScrollViewer
        /// </summary>
        private void OnScrollViewerScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            UpdateScrollBarValueFromScrollViewer();
            Dispatcher.UIThread.Post(UpdateScrollBar, DispatcherPriority.Background);
        }

        /// <summary>
        /// Обработчик колесика мыши для прокрутки списка
        /// </summary>
        private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
        {
            if (!_customScrollBar.IsHitTestVisible) return;

            double scrollWheelSpeed = GetScrollWheelSpeed();
            double delta = e.Delta.Y * scrollWheelSpeed;

            double newValue = _customScrollBar.Value + delta;
            newValue = Math.Max(_customScrollBar.Minimum, Math.Min(_customScrollBar.Maximum, newValue));

            _isScrollingFromCustomBar = true;
            _customScrollBar.Value = newValue;
            _isScrollingFromCustomBar = false;

            e.Handled = true;
            CloseAllContextMenus();
        }

        #endregion
    }
}