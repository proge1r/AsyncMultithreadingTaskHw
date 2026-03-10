using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Multithreading.Async.Operations.Models;
using Multithreading.Async.Operations.Services;

namespace Multithreading.Async.Operations
{
    public partial class MainWindow : Window
    {
        private readonly FibonacciCalculator _fibCalculator = new FibonacciCalculator();
        private readonly FileSearcher _fileSearcher = new FileSearcher();

        private CancellationTokenSource? _searchCts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartDancing_Click(object sender, RoutedEventArgs e)
        {
            BarsContainer.Items.Clear();
            if (!int.TryParse(BarsCountInput.Text, out int count)) return;

            for (int i = 0; i < count; i++)
            {
                ProgressBar pb = new ProgressBar { Minimum = 0, Maximum = 100, Height = 20, Margin = new Thickness(0, 2, 0, 2) };
                BarsContainer.Items.Add(pb);

                new Thread(() => {
                    Random rnd = new Random();
                    Color color = Color.FromRgb((byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256));
                    Dispatcher.Invoke(() => pb.Foreground = new SolidColorBrush(color));

                    double currentVal = 0;
                    while (currentVal < 100)
                    {
                        double step = rnd.NextDouble() * 5;
                        currentVal += step;

                        if (currentVal > 100) currentVal = 100;

                        Dispatcher.Invoke(() => pb.Value = currentVal);
                        Thread.Sleep(rnd.Next(50, 200));
                    }
                })
                { IsBackground = true }.Start();
            }
        }

        private async void StartRace_Click(object sender, RoutedEventArgs e)
        {
            HorseTrack.Children.Clear();
            RaceResultsBox.Visibility = Visibility.Collapsed;
            RaceResultsGrid.ItemsSource = null;

            var results = new ObservableCollection<HorseResult>();
            var bars = new List<ProgressBar>();

            for (int i = 1; i <= 5; i++)
            {
                var pb = new ProgressBar { Minimum = 0, Maximum = 100, Height = 30, Margin = new Thickness(0, 5, 0, 5), Foreground = Brushes.Green };
                bars.Add(pb);
                HorseTrack.Children.Add(new Label { Content = $"Horse #{i}" });
                HorseTrack.Children.Add(pb);
            }

            int finishedCount = 0;
            var tasks = bars.Select((pb, index) => Task.Run(() => {
                Random rnd = new Random(Guid.NewGuid().GetHashCode());
                int currentPos = 0;
                while (currentPos < 100)
                {
                    currentPos += rnd.Next(1, 5);
                    if (currentPos > 100) currentPos = 100;

                    Dispatcher.Invoke(() => pb.Value = currentPos);
                    Thread.Sleep(rnd.Next(50, 150));
                }

                int place = Interlocked.Increment(ref finishedCount);

                Dispatcher.Invoke(() => results.Add(new HorseResult
                {
                    HorseNumber = index + 1,
                    Place = place,
                    FinishTime = DateTime.Now.ToString("HH:mm:ss:fff")
                }));
            })).ToArray();

            await Task.WhenAll(tasks);

            RaceResultsGrid.ItemsSource = results.OrderBy(r => r.Place).ToList();

            RaceResultsBox.Visibility = Visibility.Visible;
        }

        private async void CalculateFibonacci_Click(object sender, RoutedEventArgs e)
        {
            if (!long.TryParse(FibonacciLimitInput.Text, out long limit)) return;
            FibonacciResults.Items.Clear();
            SearchStatus.Text = "Calculating Fibonacci...";

            var result = await _fibCalculator.CalculateAsync(limit);
            foreach (var num in result) FibonacciResults.Items.Add(num);
            SearchStatus.Text = "Done.";
        }

        private async void StartSearch_Click(object sender, RoutedEventArgs e)
        {
            string path = SearchPathInput.Text;
            string word = SearchWordInput.Text;

            if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Please provide both a valid path and a word to search.");
                return;
            }

            _searchCts = new CancellationTokenSource();
            SearchStatus.Text = "Searching...";
            SearchResultsGrid.ItemsSource = null;

            try
            {
                var token = _searchCts?.Token ?? CancellationToken.None;

                if (SearchRecursive.IsChecked == true)
                {
                    var results = await _fileSearcher.SearchInDirectoryAsync(path, word, token);
                    SearchResultsGrid.ItemsSource = results;
                }
                else
                {
                    if (System.IO.Directory.Exists(path))
                    {
                        MessageBox.Show("For a single file search, please select a specific file, not a folder.");
                        SearchStatus.Text = "Idle.";
                        return;
                    }

                    int count = await _fileSearcher.CountInFileAsync(path, word, token);
                    var singleResult = new List<FileSearchReport> {
                new FileSearchReport {
                    FileName = System.IO.Path.GetFileName(path),
                    FilePath = path,
                    Occurrences = count
                }
            };
                    SearchResultsGrid.ItemsSource = singleResult;
                }
                SearchStatus.Text = "Search completed.";
            }
            catch (OperationCanceledException)
            {
                SearchStatus.Text = "Search was cancelled.";
            }
            catch (Exception ex)
            {
                SearchStatus.Text = $"Error: {ex.Message}";
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            if (dialog.ShowDialog() == true) SearchPathInput.Text = dialog.FileName;
        }

        private void CopyReport_Click(object sender, RoutedEventArgs e)
        {
            var reports = SearchResultsGrid.ItemsSource as IEnumerable<FileSearchReport>;
            if (reports == null || !reports.Any()) return;

            var sb = new System.Text.StringBuilder();
            foreach (var r in reports)
            {
                sb.AppendLine($"File Name: {r.FileName}");
                sb.AppendLine($"File Path: {r.FilePath}");
                sb.AppendLine($"Occurrences: {r.Occurrences}");
                sb.AppendLine(new string('-', 20));
            }

            Clipboard.SetText(sb.ToString());
            MessageBox.Show("Report copied to clipboard in required format!", "Success");
        }
 
    
    
    }
}


