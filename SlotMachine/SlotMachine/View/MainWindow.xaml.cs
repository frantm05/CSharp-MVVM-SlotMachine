using SlotMachine.ViewModels;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace SlotMachine
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var viewModel = (MainViewModel)DataContext;
        }
    }
}