
namespace urzadzenia;

public partial class MainPage : ContentPage
{
    private bool odkurzaczWlaczony = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private void Zatwierdz_Clicked(object sender, EventArgs e)
    {
        if (int.TryParse(entryPranie.Text, out int numer))
        {
            if (numer >= 1 && numer <= 12)
            {
                labelPranie.Text = $"Numer prania: {numer}";
            }
        }
    }

    private void Odkurzacz_Clicked(object sender, EventArgs e)
    {
        odkurzaczWlaczony = !odkurzaczWlaczony;

        if (odkurzaczWlaczony)
        {
            buttonOdkurzacz.Text = "Wyłącz";
            labelOdkurzacz.Text = "Odkurzacz włączony";
        }
        else
        {
            buttonOdkurzacz.Text = "Włącz";
            labelOdkurzacz.Text = "Odkurzacz wyłączony";
        }
    }
}