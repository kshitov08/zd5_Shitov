using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zad4_Shitov.Views
{
    public partial class ExchangeRatesPage : ContentPage
    {
        public ExchangeRatesPage()
        {
            InitializeComponent();
            CurrentDatePicker.Date = DateTime.Today;
        }
    }
}