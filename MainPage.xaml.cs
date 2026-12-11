namespace passwords;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await LoadEntriesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Σφάλμα εκκίνησης", ex.Message, "OK");
        }
    }

    private async Task LoadEntriesAsync()
    {
        var entries = await PasswordStorageService.GetEntriesAsync();
        PasswordsCollectionView.ItemsSource = entries;
    }

    private async void OnAddButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddPasswordPage());
    }

    private async void OnEntryTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not PasswordEntry entry)
            return;

        bool authenticated = await AuthenticateUserAsync();
        if (!authenticated)
            return;

        string action = await DisplayActionSheetAsync(
            $"{entry.ServiceName}",
            "Κλείσιμο",
            "Διαγραφή",
            null,
            $"Κωδικός: {entry.PasswordValue}",
            "Αντιγραφή κωδικού");

        if (action == "Αντιγραφή κωδικού")
        {
            await Clipboard.Default.SetTextAsync(entry.PasswordValue);
            await DisplayAlertAsync("Αντιγράφηκε", "Ο κωδικός αντιγράφηκε στο πρόχειρο.", "OK");
        }
        else if (action == "Διαγραφή")
        {
            bool confirm = await DisplayAlertAsync("Διαγραφή", $"Να διαγραφεί το {entry.ServiceName};", "Ναι", "Όχι");
            if (confirm)
            {
                await PasswordStorageService.DeleteEntryAsync(entry.Id);
                await LoadEntriesAsync();
            }
        }
    }

    private async Task<bool> AuthenticateUserAsync()
    {
        bool hasPin = await PasswordStorageService.HasPinAsync();

        if (!hasPin)
        {
            string newPin = await DisplayPromptAsync(
                "Ρύθμιση PIN",
                "Ορίστε έναν 4ψήφιο κωδικό ασφαλείας για την προβολή κωδικών:",
                accept: "Αποθήκευση",
                cancel: "Ακύρωση",
                maxLength: 4,
                keyboard: Keyboard.Numeric);

            if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
            {
                await DisplayAlertAsync("Σφάλμα", "Το PIN πρέπει να αποτελείται από ακριβώς 4 ψηφία.", "OK");
                return false;
            }

            await PasswordStorageService.SetPinAsync(newPin);
            await DisplayAlertAsync("Έτοιμο", "Το 4ψήφιο PIN αποθηκεύτηκε.", "OK");
            return true;
        }

        string inputPin = await DisplayPromptAsync(
            "Έλεγχος Ασφαλείας",
            "Εισάγετε το 4ψήφιο PIN σας:",
            accept: "Ξεκλείδωμα",
            cancel: "Ακύρωση",
            maxLength: 4,
            keyboard: Keyboard.Numeric);

        if (string.IsNullOrEmpty(inputPin))
            return false;

        bool valid = await PasswordStorageService.VerifyPinAsync(inputPin);
        if (!valid)
        {
            await DisplayAlertAsync("Λάθος PIN", "Ο 4ψήφιος κωδικός δεν είναι σωστός.", "OK");
            return false;
        }

        return true;
    }
}