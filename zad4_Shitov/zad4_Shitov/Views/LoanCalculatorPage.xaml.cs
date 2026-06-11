using System;

using Xamarin.Forms;

namespace zad4_Shitov.Views
{
    public partial class LoanCalculatorPage : ContentPage
    {
        private string userSurname;

        // Конструктор с параметром
        public LoanCalculatorPage(string surname)
        {
            InitializeComponent();
            userSurname = surname;
            RateSlider.ValueChanged += RateSlider_ValueChanged;

            // Отображаем фамилию
            WelcomeUserLabel.Text = $"Добро пожаловать, {userSurname}!";
        }

        private void RateSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            RateLabel.Text = $"{e.NewValue:F1}%";
        }
        private async void OnExchangeRatesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ExchangeRatesPage());
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0)
            {
                DisplayAlert("Ошибка", "Введите корректную сумму кредита", "OK");
                return;
            }

            if (!int.TryParse(TermEntry.Text, out int months) || months <= 0)
            {
                DisplayAlert("Ошибка", "Введите корректный срок (месяцев)", "OK");
                return;
            }

            double annualRate = RateSlider.Value;
            string paymentType = PaymentPicker.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(paymentType))
            {
                DisplayAlert("Ошибка", "Выберите тип платежа", "OK");
                return;
            }

            if (paymentType == "Аннуитетный")
            {
                double monthlyRate = annualRate / 100 / 12;
                double annuityRatio = monthlyRate * Math.Pow(1 + monthlyRate, months) / (Math.Pow(1 + monthlyRate, months) - 1);
                double monthlyPayment = sum * annuityRatio;
                double totalPayment = monthlyPayment * months;
                double overpayment = totalPayment - sum;

                MonthlyResult.Text = monthlyPayment.ToString("N2") + " ₽";
                TotalResult.Text = totalPayment.ToString("N2") + " ₽";
                OverpaymentResult.Text = overpayment.ToString("N2") + " ₽";
            }
            else
            {
                MonthlyResult.Text = "— (только для аннуитета)";
                TotalResult.Text = "—";
                OverpaymentResult.Text = "—";
                DisplayAlert("Информация", "Дифференцированный платёж пока не реализован.\nВыберите 'Аннуитетный'", "OK");
            }
        }
    }
}