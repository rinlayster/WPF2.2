using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfLayoutPractices
{
    public partial class WindowSplitter : Window
    {
        public WindowSplitter()
        {
            InitializeComponent();
            listBox.SelectionChanged += ListBox_SelectionChanged;
        }

        public object textBox { get; private set; }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listBox.SelectedItem != null)
            {
                textBox = $"Вы выбрали: {listBox.SelectedItem}";
            }
        }
    }

    internal class listBox
    {
        public static object SelectedItem { get; internal set; }
        public static Action<object, SelectionChangedEventArgs> SelectionChanged { get; internal set; }
    }
}