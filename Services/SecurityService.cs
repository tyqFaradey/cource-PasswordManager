using System.IO;
using System.Security.Cryptography;

namespace Services;

public class SecurityService
{
    private const int Iterations = 50000; 

    public byte[] GenerateKey(string masterPassword, byte[] salt)
    {
        using (var deriveBytes = new Rfc2898DeriveBytes(masterPassword, salt, Iterations, HashAlgorithmName.SHA256))
        {
            return deriveBytes.GetBytes(32);
        }
    }
    
    public byte[] GenerateSalt()
    {
        var salt = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }
    
    public string HashPassword(string password, byte[] salt)
    {
        var hashBytes = GenerateKey(password, salt); 
        return Convert.ToBase64String(hashBytes);
    }
    
    public string Encrypt(string plainText, byte[] key)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        using (var aes = Aes.Create())
        {
            aes.Key = key;
            aes.GenerateIV();

            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            using (var memoryStream = new MemoryStream())
            {
                memoryStream.Write(aes.IV, 0, aes.IV.Length);

                using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                using (var streamWriter = new StreamWriter(cryptoStream))
                {
                    streamWriter.Write(plainText);
                }
                return Convert.ToBase64String(memoryStream.ToArray());
            }
        }
    }
    
    public string Decrypt(string cipherText, byte[] key)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;

        var fullCipher = Convert.FromBase64String(cipherText);

        using (var aes = Aes.Create())
        {
            aes.Key = key;

            var iv = new byte[aes.BlockSize / 8];
            Array.Copy(fullCipher, 0, iv, 0, iv.Length);
            aes.IV = iv;

            using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            using (var memoryStream = new MemoryStream(fullCipher, iv.Length, fullCipher.Length - iv.Length))
            using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
            using (var streamReader = new StreamReader(cryptoStream))
            {
                return streamReader.ReadToEnd();
            }
        }
    }
}