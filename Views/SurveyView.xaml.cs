using System.Windows.Controls;
using System.Windows.Input;

namespace Views;

public partial class SurveyView : UserControl
{
    public SurveyView()
    {
        InitializeComponent();
    }

    private void PasswordBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Tab && e.Key != Key.Left && e.Key != Key.Right)
        {
            e.Handled = true; 
        }
    }
}