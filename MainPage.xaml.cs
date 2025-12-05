using System;
using lab3Graduates.Models;
using lab3Graduates.ViewModels;
using Microsoft.Maui.Controls;

namespace lab3Graduates.Views
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel ViewModel => BindingContext as MainViewModel;

        public MainPage()
        {
            InitializeComponent();
        }


        private async void OnAboutClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AboutPage());
        }


        private async void OnAddGraduateClicked(object sender, EventArgs e)
        {
            if (ViewModel == null)
                return;

            var editVm = new EditGraduateViewModel();

            var editPage = new EditGraduatePage
            {
                BindingContext = editVm
            };

            editVm.OnSaveRequested += async graduate =>
            {
                ViewModel.AddGraduate(graduate);
                await Navigation.PopAsync();
            };

            editVm.OnCancelRequested += async () =>
            {
                await Navigation.PopAsync();
            };

            await Navigation.PushAsync(editPage);
        }

        private async void OnEditGraduateClicked(object sender, EventArgs e)
        {
            if (ViewModel == null)
                return;

            if (GraduatesCollection.SelectedItem is not Graduate selected)
            {
                await DisplayAlert("Увага", "Будь ласка, оберіть випускника для редагування.", "ОК");
                return;
            }

            var original = selected;
            var editVm = new EditGraduateViewModel(original);

            var editPage = new EditGraduatePage
            {
                BindingContext = editVm
            };

            editVm.OnSaveRequested += async updated =>
            {
                ViewModel.UpdateGraduate(original, updated);
                await Navigation.PopAsync();
            };

            editVm.OnCancelRequested += async () =>
            {
                await Navigation.PopAsync();
            };

            await Navigation.PushAsync(editPage);
        }

        private async void OnDeleteGraduateClicked(object sender, EventArgs e)
        {
            if (ViewModel == null)
                return;

            if (GraduatesCollection.SelectedItem is not Graduate selected)
            {
                await DisplayAlert("Увага", "Будь ласка, оберіть випускника для видалення.", "ОК");
                return;
            }

            bool confirm = await DisplayAlert(
                "Підтвердження",
                $"Видалити запис про випускника:\n{selected.FullName}?",
                "Так",
                "Ні");

            if (confirm)
            {
                ViewModel.RemoveGraduate(selected);
            }
        }
    }
}
