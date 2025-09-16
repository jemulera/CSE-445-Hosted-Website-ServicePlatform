using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EncryptionDLL
{
    public class Encryption
    {

        /// <summary>
        /// Encrypts the given plaintext using AES-CBC. Prepends the IV to the ciphertext before Base64‑encoding.
        /// </summary>
        public string EncryptString(string plainText, byte[] key)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");
            if (key == null || key.Length != 32) throw new ArgumentException("Key must be 32 bytes.", "key");

            using (var aes = new AesCryptoServiceProvider())
            {
                aes.KeySize = 256;
                aes.Key = key;
                aes.GenerateIV();

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream())
                {
                    // write IV
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    // write ciphertext
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var writer = new StreamWriter(cs, Encoding.UTF8))
                    {
                        writer.Write(plainText);
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// Decrypts a Base64 string that contains IV + ciphertext.
        /// </summary>
        public string DecryptString(string cipherText, byte[] key)
        {
            if (cipherText == null) throw new ArgumentNullException("cipherText");
            if (key == null || key.Length != 32) throw new ArgumentException("Key must be 32 bytes.", "key");

            byte[] fullCipher = Convert.FromBase64String(cipherText);

            using (var aes = new AesCryptoServiceProvider())
            {
                aes.KeySize = 256;
                aes.Key = key;

                int ivLength = aes.BlockSize / 8; // typically 16
                byte[] iv = new byte[ivLength];
                Array.Copy(fullCipher, 0, iv, 0, ivLength);
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream(fullCipher, ivLength, fullCipher.Length - ivLength))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// Generates a random salt of the given size (in bytes).
        /// </summary>
        public byte[] GenerateSalt(int size = 16)
        {
            var salt = new byte[size];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        /// <summary>
        /// Derives a 256-bit key from the given password and salt using PBKDF2 (HMAC-SHA1).
        /// </summary>
        public byte[] DeriveKey(string password, byte[] salt, int iterations = 10000)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (salt == null || salt.Length < 8) throw new ArgumentException("Salt must be at least 8 bytes.", "salt");

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                return pbkdf2.GetBytes(32); // 256 bits
            }
        }

        /// <summary>
        /// Export a byte array to a string (for storage purposes
        /// </summary>
        /// 
        public string ExportByteArray(byte[] salt)
        {
            return Convert.ToBase64String(salt);
        }

        /// <summary>
        /// Import a byte array to a string (for storage purposes
        /// </summary>
        ///
        public byte[] ImportByteArray(string salt)
        {

            return Convert.FromBase64String(salt);
        }

    }
}
