using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using SumEvenNumbers.Models;

namespace SumEvenNumbers.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly EvenSumCalculator _calculator;
        private CancellationTokenSource _cancellationTokenSource;

        private long _startNumber;
        private long _endNumber;
        private long _result;
        private bool _isCalculating;
        private string _status;

        public long StartNumber
        {
            get => _startNumber;
            set => SetProperty(ref _startNumber, value);
        }

        public long EndNumber
        {
            get => _endNumber;
            set => SetProperty(ref _endNumber, value);
        }

        public long Result
        {
            get => _result;
            set => SetProperty(ref _result, value);
        }

        public bool IsCalculating
        {
            get => _isCalculating;
            set
            {
                SetProperty(ref _isCalculating, value);
                // Уведомляем команды об изменении доступности
                ((RelayCommand)CalculateCommand).RaiseCanExecuteChanged();
                ((RelayCommand)CancelCommand).RaiseCanExecuteChanged();
            }
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public ICommand CalculateCommand { get; }
        public ICommand CancelCommand { get; }

        public MainViewModel()
        {
            _calculator = new EvenSumCalculator();

            StartNumber = 1;
            EndNumber = 100_000_000; // 100 млн — для заметной нагрузки
            Result = 0;
            Status = "Готов";

            CalculateCommand = new RelayCommand(async _ => await CalculateAsync(), _ => !IsCalculating);
            CancelCommand = new RelayCommand(_ => Cancel(), _ => IsCalculating);
        }

        private async Task CalculateAsync()
        {
            if (StartNumber > EndNumber)
            {
                Status = "Ошибка: начальное число больше конечного";
                return;
            }

            _cancellationTokenSource = new CancellationTokenSource();
            IsCalculating = true;
            Status = "Вычисление...";
            Result = 0;

            try
            {
                long sum = await _calculator.SumEvenNumbersAsync(StartNumber, EndNumber, _cancellationTokenSource.Token);
                Result = sum;
                Status = "Завершено успешно";
            }
            catch (OperationCanceledException)
            {
                Status = "Вычисление отменено";
                Result = 0;
            }
            catch (Exception ex)
            {
                Status = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsCalculating = false;
                _cancellationTokenSource.Dispose();
            }
        }

        private void Cancel()
        {
            _cancellationTokenSource?.Cancel();
            Status = "Отмена...";
        }
    }
}