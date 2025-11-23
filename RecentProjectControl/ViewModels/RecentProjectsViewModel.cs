using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace RecentProjectControl.ViewModels
{
    /// <summary>
    /// Модель данных для недавнего проекта
    /// </summary>
    public class RecentProjectsViewModel
    {
        #region Public Properties

        /// <summary>
        /// Имя файла проекта
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// Полный путь к файлу проекта
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Дата последнего изменения проекта
        /// </summary>
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// Команда открытия расположения файла
        /// </summary>
        public ICommand OpenLocationCommand { get; }

        /// <summary>
        /// Команда копирования пути к файлу
        /// </summary>
        public ICommand CopyPathCommand { get; }

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует новый экземпляр класса RecentProject
        /// </summary>
        public RecentProjectsViewModel()
        {
            OpenLocationCommand = new RelayCommand(OpenLocation);
            CopyPathCommand = new RelayCommand(CopyPath);
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса RecentProject с указанным путем к файлу
        /// </summary>
        /// <param name="filePath">Путь к файлу проекта</param>
        public RecentProjectsViewModel(string filePath) : this()
        {
            FilePath = filePath;
            FileName = Path.GetFileName(filePath);
            ModifiedDate = File.GetLastWriteTime(filePath);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Открывает расположение файла в проводнике
        /// </summary>
        private void OpenLocation(object parameter)
        {
            try
            {
                string directory = Path.GetDirectoryName(FilePath);
                if (Directory.Exists(directory))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = directory,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error opening location: " + ex.Message);
            }
        }

        /// <summary>
        /// Копирует путь к файлу в буфер обмена
        /// </summary>
        private async void CopyPath(object parameter)
        {
            try
            {
                if (Avalonia.Application.Current?.ApplicationLifetime
                    is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    await desktop.MainWindow.Clipboard.SetTextAsync(FilePath);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error copying path: " + ex.Message);
            }
        }

        #endregion
    }

    /// <summary>
    /// Реализация команды для привязки в XAML
    /// </summary>
    public class RelayCommand : ICommand
    {
        #region Private Fields

        private readonly Action<object> _execute;

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует новый экземпляр класса RelayCommand
        /// </summary>
        /// <param name="execute">Метод для выполнения</param>
        public RelayCommand(Action<object> execute)
        {
            _execute = execute;
        }

        #endregion

        #region ICommand Implementation

        /// <inheritdoc/>
        public bool CanExecute(object parameter) => true;

        /// <inheritdoc/>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        /// <inheritdoc/>
        public event EventHandler CanExecuteChanged;

        #endregion
    }
}