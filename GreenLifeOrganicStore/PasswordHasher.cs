using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHasher
{
    //Password Hasing
    public static string HashPassword(string password)
    {
        // Generate random 16-byte salt
        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // Generate PBKDF2 hash with 100,000 iterations
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(32); // 32-byte hash

            // Combine salt + hash into one array (48 bytes)
            byte[] hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 32);

            // Return Base64 string to store in database
            return Convert.ToBase64String(hashBytes);
        }
    }

    // Password Verification
    public static bool VerifyPassword(string inputPassword, string storedHash)
    {
        // Convert Base64 string back to byte array
        byte[] hashBytes = Convert.FromBase64String(storedHash);

        // Extract salt (first 16 bytes)
        byte[] salt = new byte[16];
        Array.Copy(hashBytes, 0, salt, 0, 16);

        // Hash the input password using the same salt and iterations
        using (var pbkdf2 = new Rfc2898DeriveBytes(inputPassword, salt, 100000, HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(32);

            // Compare byte by byte
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                    return false;
            }
        }

        return true; // Password matches
    }
}