using _2var.Models;

namespace _2var.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly LoanCalculator _calculator = new LoanCalculator();

        private string _principalText = "3000000";
        public string PrincipalText
        {
            get => _principalText;
            set { if (SetProperty(ref _principalText, value)) Recalculate(); }
        }

        private string _rateText = "12";
        public string RateText
        {
            get => _rateText;
            set { if (SetProperty(ref _rateText, value)) Recalculate(); }
        }

        private string _monthsText = "60";
        public string MonthsText
        {
            get => _monthsText;
            set { if (SetProperty(ref _monthsText, value)) Recalculate(); }
        }

        private string _monthlyText = "Платёж/мес: 0,00";
        public string MonthlyText
        {
            get => _monthlyText;
            private set => SetProperty(ref _monthlyText, value);
        }

        private string _overpayText = "Переплата: 0,00";
        public string OverpayText
        {
            get => _overpayText;
            private set => SetProperty(ref _overpayText, value);
        }

        private string _errorText = "";
        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        private void Recalculate()
        {
            if (!decimal.TryParse(PrincipalText, out var p))
            { ErrorText = "Сумма > 0"; MonthlyText = "Платёж/мес: 0,00"; OverpayText = "Переплата: 0,00"; return; }
            if (!decimal.TryParse(RateText, out var r))
            { ErrorText = "Ставка >= 0"; MonthlyText = "Платёж/мес: 0,00"; OverpayText = "Переплата: 0,00"; return; }
            if (!int.TryParse(MonthsText, out var n))
            { ErrorText = "Срок > 0"; MonthlyText = "Платёж/мес: 0,00"; OverpayText = "Переплата: 0,00"; return; }

            if (!_calculator.TryCalculate(p, r, n))
            {
                ErrorText = _calculator.Error;
                MonthlyText = "Платёж/мес: 0,00";
                OverpayText = "Переплата: 0,00";
                return;
            }

            ErrorText = "";
            MonthlyText = $"Платёж/мес: {_calculator.MonthlyPayment:N2}";
            OverpayText = $"Переплата: {_calculator.Overpayment:N2}";
        }
    }
}