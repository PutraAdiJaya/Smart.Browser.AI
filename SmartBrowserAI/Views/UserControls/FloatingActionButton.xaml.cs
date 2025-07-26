using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SmartBrowserAI.Views.UserControls
{
    /// <summary>
    /// Interaction logic for FloatingActionButton.xaml
    /// </summary>
    public partial class FloatingActionButton : UserControl
    {
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register("Command", typeof(ICommand), typeof(FloatingActionButton), new PropertyMetadata(null));

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public FloatingActionButton()
        {
            InitializeComponent();
        }
    }
}
