using MaterialDesignThemes.Wpf;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace TimeTrackerApp
{
    public partial class ReminderDialog : Window
    {
        public int IntervalMinutes { get; set; }

        public ReminderDialog(int intervalMinutes)
        {
            InitializeComponent();
            IntervalMinutes = intervalMinutes;
            DataContext = this;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string activity = ActivityTextBox.Text;
                if (string.IsNullOrWhiteSpace(activity))
                {
                    await ShowMessageAsync("请输入活动内容");
                    return;
                }

                DatabaseHelper.SaveRecord(IntervalMinutes, activity);
                await ShowMessageAsync("记录已保存", true);
            }
            catch (Exception ex)
            {
                await ShowMessageAsync($"保存失败: {ex.Message}");
            }
        }

        private async Task ShowMessageAsync(string message, bool shouldClose = false)
        {
            var dialog = new MaterialDesignMessageBox
            {
                Title = "提示",
                Message = message
            };

            await DialogHost.Show(dialog, "Redia");
            if (shouldClose) Dispatcher.Invoke(Close);
        }
    }
}