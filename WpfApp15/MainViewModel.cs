using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Threading.Tasks;

namespace WpfApp15
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ArraySorter _sorter;
        private readonly SynchronizationContext _uiContext;
        private int[] _originalArray;

        [ObservableProperty]
        private int _arraySize = 1000;

        [ObservableProperty]
        private string _originalArrayString;

        [ObservableProperty]
        private string _bubbleSortResult;

        [ObservableProperty]
        private string _quickSortResult;

        [ObservableProperty]
        private string _insertionSortResult;

        [ObservableProperty]
        private string _totalComparisons = "Общее число сравнений: 0";

        [ObservableProperty]
        private bool _canGenerate = true;

        [ObservableProperty]
        private bool _useTask = true;

        public MainViewModel()
        {
            _sorter = new ArraySorter();
            _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();

            _sorter.BubbleSortCompleted += OnBubbleSortCompleted;
            _sorter.QuickSortCompleted += OnQuickSortCompleted;
            _sorter.InsertionSortCompleted += OnInsertionSortCompleted;
        }

        [RelayCommand(CanExecute = nameof(CanGenerateArray))]
        private void GenerateArray()
        {
            _sorter.ResetTotalComparisons();
            _originalArray = _sorter.GenerateRandomArray(ArraySize);

            
            string arrayText;
            if (_originalArray.Length <= 20)
            {
                arrayText = string.Join(", ", _originalArray);
            }
            else
            {
                
                int[] first20 = new int[20];
                Array.Copy(_originalArray, first20, 20);
                arrayText = string.Join(", ", first20) + "...";
            }

            OriginalArrayString = "Исходный массив: " + arrayText;

            
            BubbleSortResult = "";
            QuickSortResult = "";
            InsertionSortResult = "";
            TotalComparisons = "Общее число сравнений: 0";

            
            BubbleSortThreadCommand?.NotifyCanExecuteChanged();
            QuickSortThreadCommand?.NotifyCanExecuteChanged();
            InsertionSortThreadCommand?.NotifyCanExecuteChanged();
            BubbleSortTaskCommand?.NotifyCanExecuteChanged();
            QuickSortTaskCommand?.NotifyCanExecuteChanged();
            InsertionSortTaskCommand?.NotifyCanExecuteChanged();
        }

        private bool CanGenerateArray() => CanGenerate;

        #region Команды для Thread

        private bool CanSortBubbleThread() => _originalArray != null && BubbleSortResult != "Сортируется...";

        [RelayCommand(CanExecute = nameof(CanSortBubbleThread))]
        private void BubbleSortThread()
        {
            BubbleSortResult = "Сортируется...";
            BubbleSortThreadCommand.NotifyCanExecuteChanged();
            Thread thread = new Thread(() => _sorter.BubbleSort(_originalArray));
            thread.Start();
        }

        private bool CanSortQuickThread() => _originalArray != null && QuickSortResult != "Сортируется...";

        [RelayCommand(CanExecute = nameof(CanSortQuickThread))]
        private void QuickSortThread()
        {
            QuickSortResult = "Сортируется...";
            QuickSortThreadCommand.NotifyCanExecuteChanged();
            Thread thread = new Thread(() => _sorter.QuickSort(_originalArray));
            thread.Start();
        }

        private bool CanSortInsertionThread() => _originalArray != null && InsertionSortResult != "Сортируется...";

        [RelayCommand(CanExecute = nameof(CanSortInsertionThread))]
        private void InsertionSortThread()
        {
            InsertionSortResult = "Сортируется...";
            InsertionSortThreadCommand.NotifyCanExecuteChanged();
            Thread thread = new Thread(() => _sorter.InsertionSort(_originalArray));
            thread.Start();
        }

        #endregion

        #region Команды для Task

        [RelayCommand]
        private async Task BubbleSortTask()
        {
            BubbleSortResult = "Сортируется...";
            BubbleSortTaskCommand.NotifyCanExecuteChanged();

            var result = await _sorter.BubbleSortAsync(_originalArray);

            BubbleSortResult = $"Пузырьковая: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
            BubbleSortTaskCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand]
        private async Task QuickSortTask()
        {
            QuickSortResult = "Сортируется...";
            QuickSortTaskCommand.NotifyCanExecuteChanged();

            var result = await _sorter.QuickSortAsync(_originalArray);

            QuickSortResult = $"Быстрая: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
            QuickSortTaskCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand]
        private async Task InsertionSortTask()
        {
            InsertionSortResult = "Сортируется...";
            InsertionSortTaskCommand.NotifyCanExecuteChanged();

            var result = await _sorter.InsertionSortAsync(_originalArray);

            InsertionSortResult = $"Вставками: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
            InsertionSortTaskCommand.NotifyCanExecuteChanged();
        }

        #endregion

        #region Обработчики событий для Thread

        private void OnBubbleSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                
                BubbleSortResult = $"Пузырьковая: {FormatArray(sortedArray)}, время: {elapsedMs:F2} мс, сравнений: {comparisons}";
                UpdateTotalComparisons();
                BubbleSortThreadCommand.NotifyCanExecuteChanged();
            }, null);
        }

        private void OnQuickSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                QuickSortResult = $"Быстрая: {FormatArray(sortedArray)}, время: {elapsedMs:F2} мс, сравнений: {comparisons}";
                UpdateTotalComparisons();
                QuickSortThreadCommand.NotifyCanExecuteChanged();
            }, null);
        }

        private void OnInsertionSortCompleted(int[] sortedArray, long comparisons, double elapsedMs)
        {
            _uiContext.Post(_ =>
            {
                InsertionSortResult = $"Вставками: {FormatArray(sortedArray)}, время: {elapsedMs:F2} мс, сравнений: {comparisons}";
                UpdateTotalComparisons();
                InsertionSortThreadCommand.NotifyCanExecuteChanged();
            }, null);
        }

        #endregion

        private void UpdateTotalComparisons()
        {
            TotalComparisons = $"Общее число сравнений: {_sorter.TotalComparisons}";
        }

        private string FormatArray(int[] arr)
        {
            if (arr == null)
                return "[]";
            if (arr.Length <= 10)
                return string.Join(", ", arr);
            else
            {
                int showCount = Math.Min(5, arr.Length);
                return string.Join(", ", arr.Take(showCount)) + "...";
            }
        }




    }
}