using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace PasswordStrengthLibrary
{
    // DLL component for hashing and verifying passwords
    public static class PasswordSecurity
    {
        // hash a password using SHA-256 and return it as a hex string
        public static string HashPassword(string password)
        {
            // treat null as empty string
            if (password == null)
                password = string.Empty;

            // create a SHA-256 hashing object
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password); // convert the password into bytes
                byte[] hash = sha.ComputeHash(bytes); // generate the hash from the bytes

                // build a readable hex string from the hash bytes
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2")); // convert each byte to two-digit hex
                }

                return sb.ToString(); // return the final hex string
            }
        }

        // check if a password matches an expected SHA-256 hash
        public static bool VerifyPassword(string password, string expectedHash)
        {
            // can't match if the expected hash is missing
            if (expectedHash == null)
                return false;

            // hash the incoming password
            string actualHash = HashPassword(password);

            // compare both hashes in a case-insensitive way
            return StringComparer.OrdinalIgnoreCase.Equals(actualHash, expectedHash);
        }
    }
}