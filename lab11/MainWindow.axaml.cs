using Avalonia.Controls;
using Avalonia.Interactivity;

namespace lab11;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (listBox1.SelectedItem == null)
        {
            label1.Text = "Оберіть рядок!";
            return;
        }

        var item = (ListBoxItem)listBox1.SelectedItem;
        string input = item.Content?.ToString() ?? "";

        string[] words = input.Split(new char[]{' '}, System.StringSplitOptions.RemoveEmptyEntries);

        if (words.Length >= 2)
        {
            string temp = words[0];
            words[0] = words[1];
            words[1] = temp;
        }

        label1.Text = string.Join(" ", words);
    }
}