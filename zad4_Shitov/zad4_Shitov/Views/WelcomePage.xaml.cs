using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace zad4_Shitov.Views
{
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SurnameEntry.Text))
            {
                ErrorLabel.Text = "Пожалуйста, введите фамилию!";
                return;
            }

            string surname = SurnameEntry.Text.Trim();

            //Переход на второй экран с передачей фамилии
            var calculatorPage = new LoanCalculatorPage(surname);
            await Navigation.PushAsync(calculatorPage);
        }
    }
}