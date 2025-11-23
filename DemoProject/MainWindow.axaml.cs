using Avalonia.Controls;
using RecentProjectControl.Controls;
using RecentProjectControl.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace DemoProject
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Создаем тестовые данные
            var testProjects = new ObservableCollection<RecentProjectsViewModel>
            {
                new RecentProjectsViewModel
                {
                    FileName = "4439ГС.gte",
                    FilePath = @"C:\Projects\GTEditor",
                    ModifiedDate = new DateTime(2025, 10, 16, 11, 41, 0)
                },
                new RecentProjectsViewModel
                {
                    FileName = "4439ГС_правленный после интерпретации.gte",
                    FilePath = @"C:\Projects\GTEditor",
                    ModifiedDate = new DateTime(2025, 10, 15, 12, 35, 0)
                },
                new RecentProjectsViewModel
                {
                    FileName = "158 от Петропавловского.gte",
                    FilePath = @"C:\Projects\Проекты на интерпретацию\Петропавловский район",
                    ModifiedDate = new DateTime(2025, 10, 15, 12, 34, 0)
                },
                new RecentProjectsViewModel
                {
                    FileName = "Приобское_78569Горизонт.gte",
                    FilePath = @"C:\Projects\Проекты ГТН_Хантос",
                    ModifiedDate = new DateTime(2025, 10, 15, 12, 34, 0)
                },
                new RecentProjectsViewModel
                {
                    FileName = "Арчинское_78Разведка.gte",
                    FilePath = @"C:\Projects\Арчинское месторождение",
                    ModifiedDate = new DateTime(2025, 10, 15, 12, 34, 0)
                }
            };
            for (int i = 0; i < 10; i++)
            {
                testProjects.Add(new RecentProjectsViewModel
                {
                    FileName = $"Тестовый проект {i}.gte",
                    FilePath = @"C:\Very\Very\Long\Path\To\Project\Directory",
                    ModifiedDate = DateTime.Now.AddDays(-i)
                });
            }
            // Передаем данные в контрол
            RecentProjects.Projects = testProjects;
        }
    }
}