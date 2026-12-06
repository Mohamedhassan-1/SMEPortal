using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SME_Portal.Services
{
    public class DataProtectionService
    {

        private static readonly byte[] Key = {
        0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
        0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16,
        0x17, 0x18, 0x19, 0x20, 0x21, 0x22, 0x23, 0x24,
        0x25, 0x26, 0x27, 0x28, 0x29, 0x30, 0x31, 0x32
    }; // 32 bytes = AES-256
        public static async Task<bool> EncryptAppsettings(string inputPath, string outputPath)
        {
            try
            {
                // Read the entire JSON file as text
                string jsonContent = await File.ReadAllTextAsync(inputPath, Encoding.UTF8);

                // Encrypt the text and write to output file
                await EncryptStringToFileAsync(jsonContent, outputPath);
                Console.WriteLine("The file was encrypted.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encryption failed: {ex.Message}");
                return false;
            }
        }
        private static async Task EncryptStringToFileAsync(string plainText, string outputPath)
        {
            using Aes aes = Aes.Create();
            aes.Key = Key;
            aes.GenerateIV(); // Random IV for each encryption (important!)

            byte[] iv = aes.IV;

            // Write IV first (16 bytes), then encrypted data
            using FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);

            await outputStream.WriteAsync(iv, 0, iv.Length);

            using CryptoStream cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using StreamWriter writer = new StreamWriter(cryptoStream, Encoding.UTF8);

            await writer.WriteAsync(plainText);
            // StreamWriter flushes on dispose, so everything is written properly
        }
        public static async Task<JsonObject> DecryptToJsonObjectAsync(string encryptedFilePath)
        {
            using Aes aes = Aes.Create();
            aes.Key = Key;

            using FileStream inputStream = new FileStream(encryptedFilePath, FileMode.Open, FileAccess.Read);

            // Read IV (first 16 bytes)
            byte[] iv = new byte[16];
            int bytesRead = await inputStream.ReadAsync(iv, 0, iv.Length);
            if (bytesRead < 16)
                throw new InvalidDataException("File is too short or corrupted (missing IV).");

            aes.IV = iv;

            // Decrypt and parse directly to JsonObject
            using CryptoStream cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader reader = new StreamReader(cryptoStream, Encoding.UTF8);

            string decryptedJson = await reader.ReadToEndAsync();

            // Parse to JsonObject (dynamic-like, easy to read/write)
            var jsonObject = JsonNode.Parse(decryptedJson)?.AsObject()
                             ?? throw new JsonException("Decrypted content is not valid JSON.");

            return jsonObject;
        }
        public static async Task<string> EncryptStringToBytesAsync(string plainText)
        {
            using Aes aes = Aes.Create();
            aes.Key = Key;                    // Make sure Key is a static byte[] with correct size (16, 24, or 32 bytes)
            aes.GenerateIV();                 // Random IV every time — very important!

            using var ms = new MemoryStream();

            // 1. Write IV first (16 bytes)
            await ms.WriteAsync(aes.IV, 0, aes.IV.Length);

            // 2. Encrypt the plaintext and write to the same stream
            using (var cryptoStream = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var writer = new StreamWriter(cryptoStream, Encoding.UTF8))
            {
                await writer.WriteAsync(plainText);
            } // cryptoStream flushes here

            // 3. Return everything (IV + ciphertext) as Base64 string
            byte[] encryptedBytes = ms.ToArray();
            return Convert.ToBase64String(encryptedBytes);
        }
        public static async Task<string> DecryptStringFromBytesAsync(string base64Encrypted)
        {
            byte[] fullData = Convert.FromBase64String(base64Encrypted);

            using Aes aes = Aes.Create();
            aes.Key = Key;

            // Extract IV (first 16 bytes)
            byte[] iv = new byte[16];
            byte[] cipherBytes = new byte[fullData.Length - 16];
            Array.Copy(fullData, 0, iv, 0, 16);
            Array.Copy(fullData, 16, cipherBytes, 0, cipherBytes.Length);

            aes.IV = iv;

            using var ms = new MemoryStream(cipherBytes);
            using var cryptoStream = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var reader = new StreamReader(cryptoStream, Encoding.UTF8);

            return await reader.ReadToEndAsync();
        }
    }


}
