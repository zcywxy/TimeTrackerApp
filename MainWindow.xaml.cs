using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using MaterialDesignThemes.Wpf;

namespace TimeTrackerApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer? _timer;
        private DispatcherTimer? _countdownTimer;
        private int _intervalMinutes;
        private DateTime _nextReminderTime;

        public MainWindow()
        {
            InitializeComponent();
            _intervalMinutes = 30;
            DataContext = this;
            DatabaseHelper.InitializeDatabase();
            InitializeTimer();
            InitializeCountdownTimer();
            _nextReminderTime = DateTime.Now.AddMinutes(_intervalMinutes);
        }

        public int IntervalMinutes
        {
            get => _intervalMinutes;
            set
            {
                _intervalMinutes = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            UpdateTimerInterval();
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void InitializeCountdownTimer()
        {
            _countdownTimer = new DispatcherTimer();
            _countdownTimer.Interval = TimeSpan.FromSeconds(1);
            _countdownTimer.Tick += CountdownTimer_Tick;
            _countdownTimer.Start();
        }

        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            var remaining = _nextReminderTime - DateTime.Now;
            CountdownText.Text = remaining.ToString(@"mm\:ss");
        }

        private void UpdateTimerInterval()
        {
            _timer.Interval = TimeSpan.FromMinutes(_intervalMinutes);
            _nextReminderTime = DateTime.Now.AddMinutes(_intervalMinutes);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            ShowReminderDialog();
            _nextReminderTime = DateTime.Now.AddMinutes(_intervalMinutes);
            ViewRecords_Click(sender,null);
        }

        private void ShowReminderDialog()
        {
            var dialog = new ReminderDialog(_intervalMinutes);
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            dialog.Topmost = true;
            dialog.ShowDialog();
        }

        private async void SetInterval_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(IntervalTextBox.Text, out int newInterval) && newInterval > 0)
            {
                IntervalMinutes = newInterval;
                UpdateTimerInterval();
                var dialog = new MaterialDesignMessageBox
                {
                    Message = $"已设置提醒间隔为 {newInterval} 分钟",
                    Title = "设置成功"
                };
                await DialogHost.Show(dialog, "RootDialog");
            }
            else
            {
                var dialog = new MaterialDesignMessageBox
                {
                    Message = "请输入有效的分钟数",
                    Title = "输入错误"
                };
                await DialogHost.Show(dialog, "RootDialog");
            }
        }

        private async void ViewRecords_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RecordsTextBox.Text = DatabaseHelper.GetAllRecords();
            }
            catch (Exception ex)
            {
                var dialog = new MaterialDesignMessageBox
                {
                    Message = $"读取记录失败: {ex.Message}",
                    Title = "错误"
                };
                await DialogHost.Show(dialog, "RootDialog");
            }
        }
    }
}