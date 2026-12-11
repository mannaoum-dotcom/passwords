using System.Security.Cryptography;
using System.Text.Json;

namespace passwords;

public static class PasswordStorageService
{
    private const string EntriesKey = "topoman_entries_v1";
    private const string PinKey = "topoman_pin_v1";

    private const string Uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Specials = "!@#$%^&*_-+=?";

    public static string GenerateStrongPassword(int length = 14)
    {
        if (length < 8) length = 8;

        var allChars = Uppercase + Lowercase + Digits + Specials;
        var chars = new char[length];

        // Εγγύηση ότι πληροί όλα τα πρότυπα ασφαλείας
        chars[0] = GetRandomChar(Uppercase);
        chars[1] = GetRandomChar(Lowercase);
        chars[2] = GetRandomChar(Digits);
        chars[3] = GetRandomChar(Specials);

        for (int i = 4; i < length; i++)
        {
            chars[i] = GetRandomChar(allChars);
        }

        // Ανακάτεμα θέσεων (Fisher-Yates) με κρυπτογραφικά ασφαλή γεννήτρια
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }

    private static char GetRandomChar(string pool)
    {
        int index = RandomNumberGenerator.GetInt32(pool.Length);
        return pool[index];
    }

    public static async Task<List<PasswordEntry>> GetEntriesAsync()
    {
        var json = await SecureStorage.Default.GetAsync(EntriesKey);
        if (string.IsNullOrWhiteSpace(json))
            return new List<PasswordEntry>();

        return JsonSerializer.Deserialize<List<PasswordEntry>>(json) ?? new List<PasswordEntry>();
    }

    public static async Task AddEntryAsync(PasswordEntry entry)
    {
        var list = await GetEntriesAsync();
        list.Insert(0, entry);
        var json = JsonSerializer.Serialize(list);
        await SecureStorage.Default.SetAsync(EntriesKey, json);
    }

    public static async Task DeleteEntryAsync(string id)
    {
        var list = await GetEntriesAsync();
        list.RemoveAll(x => x.Id == id);
        var json = JsonSerializer.Serialize(list);
        await SecureStorage.Default.SetAsync(EntriesKey, json);
    }

    public static async Task<bool> HasPinAsync()
    {
        var pin = await SecureStorage.Default.GetAsync(PinKey);
        return !string.IsNullOrWhiteSpace(pin) && pin.Length == 4;
    }

    public static async Task SetPinAsync(string pin)
    {
        await SecureStorage.Default.SetAsync(PinKey, pin);
    }

    public static async Task<bool> VerifyPinAsync(string inputPin)
    {
        var savedPin = await SecureStorage.Default.GetAsync(PinKey);
        return savedPin == inputPin;
    }
}