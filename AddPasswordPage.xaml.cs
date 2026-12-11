namespace passwords;

public partial class AddPasswordPage : ContentPage
{
    public AddPasswordPage()
    {
        InitializeComponent();
        // Προαιρετικά παράγει έναν αρχικό κωδικό μόλις ανοίξει η φόρμα
        GeneratedPasswordEntry.Text = PasswordStorageService.GenerateStrongPassword();
    }

    private void OnGenerateClicked(object sender, EventArgs e)
    {
        GeneratedPasswordEntry.Text = PasswordStorageService.GenerateStrongPassword();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var serviceName = ServiceNameEntry.Text?.Trim();
        var password = GeneratedPasswordEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(serviceName))
        {
            await DisplayAlert("Προσοχή", "Παρακαλώ γράψτε όνομα υπηρεσίας (π.χ. Alpha Bank).", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Προσοχή", "Πατήστε Generate για να δημιουργηθεί κωδικός.", "OK");
            return;
        }

        var entry = new PasswordEntry
        {
            ServiceName = serviceName,
            PasswordValue = password,
            CreatedAt = DateTime.Now
        };

        await PasswordStorageService.AddEntryAsync(entry);
        await Navigation.PopAsync();
    }
}