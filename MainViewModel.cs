using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using lab3Graduates.Models;
using lab3Graduates.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace lab3Graduates.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Graduate> Graduates { get; private set; } =
            new ObservableCollection<Graduate>();

        private ObservableCollection<Graduate> _filteredGraduates =
            new ObservableCollection<Graduate>();
        public ObservableCollection<Graduate> FilteredGraduates
        {
            get => _filteredGraduates;
            private set
            {
                _filteredGraduates = value;
                OnPropertyChanged();
            }
        }

        private string _searchName;
        public string SearchName
        {
            get => _searchName;
            set
            {
                _searchName = value;
                OnPropertyChanged();
            }
        }

        private string _searchFaculty;
        public string SearchFaculty
        {
            get => _searchFaculty;
            set
            {
                _searchFaculty = value;
                OnPropertyChanged();
            }
        }

        private string _searchEnrollmentYear;
        public string SearchEnrollmentYear
        {
            get => _searchEnrollmentYear;
            set
            {
                _searchEnrollmentYear = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadFileCommand { get; }
        public ICommand SaveFileCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ResetSearchCommand { get; }

        private string _loadedFilePath;

        public MainViewModel()
        {
            LoadFileCommand = new Command(async () => await LoadFileAsync());
            SaveFileCommand = new Command(async () => await SaveFileAsync());
            SearchCommand = new Command(ApplySearch);
            ResetSearchCommand = new Command(ResetSearch);
        }

        private async Task LoadFileAsync()
        {
            try
            {
                var fileResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Оберіть JSON-файл випускників"
                });

                if (fileResult == null)
                    return;

                _loadedFilePath = fileResult.FullPath;

                List<Graduate> loadedList = await JsonService.LoadFromJsonAsync(_loadedFilePath);

                Graduates = new ObservableCollection<Graduate>(loadedList);
                OnPropertyChanged(nameof(Graduates));

                FilteredGraduates = new ObservableCollection<Graduate>(Graduates);
            }
            catch (Exception ex)
            {
                await Application.Current?.MainPage?.DisplayAlert(
                    "Помилка",
                    $"Не вдалося відкрити файл: {ex.Message}",
                    "ОК");
            }
        }

        private async Task SaveFileAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_loadedFilePath))
                {
                    await Application.Current?.MainPage?.DisplayAlert(
                        "Увага",
                        "Спочатку відкрийте JSON-файл.",
                        "ОК");
                    return;
                }

                await JsonService.SaveToJsonAsync(_loadedFilePath, Graduates.ToList());

                await Application.Current?.MainPage?.DisplayAlert(
                    "Успіх",
                    "Дані успішно збережено у файл.",
                    "ОК");
            }
            catch (Exception ex)
            {
                await Application.Current?.MainPage?.DisplayAlert(
                    "Помилка",
                    $"Не вдалося зберегти файл: {ex.Message}",
                    "ОК");
            }
        }

      
        private void ApplySearch()
        {
            int? year = null;
            if (!string.IsNullOrWhiteSpace(SearchEnrollmentYear) &&
                int.TryParse(SearchEnrollmentYear, out var parsedYear))
            {
                year = parsedYear;
            }

            var query = Graduates.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchName))
            {
                query = query.Where(g =>
                    g.FullName != null &&
                    g.FullName.Contains(SearchName, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(SearchFaculty))
            {
                query = query.Where(g =>
                    g.Faculty != null &&
                    g.Faculty.Contains(SearchFaculty, StringComparison.OrdinalIgnoreCase));
            }

            if (year.HasValue)
            {
                query = query.Where(g => g.EnrollmentYear == year.Value);
            }

            FilteredGraduates = new ObservableCollection<Graduate>(query);
        }

        private void ResetSearch()
        {
            SearchName = string.Empty;
            SearchFaculty = string.Empty;
            SearchEnrollmentYear = string.Empty;

            FilteredGraduates = new ObservableCollection<Graduate>(Graduates);
        }


        public void AddGraduate(Graduate graduate)
        {
            if (graduate == null) return;

            Graduates.Add(graduate);
            ApplySearch();
        }

        public void UpdateGraduate(Graduate original, Graduate updated)
        {
            if (original == null || updated == null) return;

            int index = Graduates.IndexOf(original);
            if (index >= 0)
            {
                Graduates[index] = updated;
                ApplySearch();
            }
        }

        public void RemoveGraduate(Graduate graduate)
        {
            if (graduate == null) return;

            Graduates.Remove(graduate);
            ApplySearch();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
