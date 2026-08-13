namespace Ejercicio1_6376115;

public partial class Suma : ContentPage
{
    public Suma()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(entry1.Text) &&
            !string.IsNullOrEmpty(entry2.Text) &&
            !string.IsNullOrEmpty(entry3.Text) &&
            !string.IsNullOrEmpty(entry4.Text))
        {
            string[] numeros = new string[]
            {
                entry1.Text,
                entry2.Text,
                entry3.Text,
                entry4.Text
            };

            Array.Reverse(numeros);

            entry1.Text = numeros[0];
            entry2.Text = numeros[1];
            entry3.Text = numeros[2];
            entry4.Text = numeros[3];
        }
        else
        {
            DisplayAlertAsync("Error", "Por favor introduce los 4 números", "ok");
        }
    }
}