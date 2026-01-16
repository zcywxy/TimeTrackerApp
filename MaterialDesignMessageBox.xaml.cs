using System.Windows;
using System.Windows.Controls;

namespace TimeTrackerApp
{
    public partial class MaterialDesignMessageBox : UserControl
    {
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register("Message", typeof(string), typeof(MaterialDesignMessageBox),
            new PropertyMetadata(""));

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(MaterialDesignMessageBox),
            new PropertyMetadata("提示"));

        public string Message
        {
            get => (string)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public MaterialDesignMessageBox()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}