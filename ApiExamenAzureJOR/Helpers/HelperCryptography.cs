using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ApiExamenAzureJOR.Helpers
{
    public static class HelperCryptography
    {
        private static string KeyCifrado;

        public static async Task Initialize(string cypherkey)
        {
            KeyCifrado = cypherkey;
        }

        public static string CifrarString(string data)
        {
            byte[] keyData = GetKeyData();
            string res = EncryptString(keyData, data);
            return res;
        }

        public static string DescifrarString(string data)
        {
            byte[] keyData = GetKeyData();
            string res = DecryptString(keyData, data);
            return res;
        }

        private static byte[] GetKeyData()
        {
            string key = KeyCifrado ?? string.Empty;
            return SHA256.HashData(Encoding.UTF8.GetBytes(key));
        }

        private static string EncryptString(byte[] key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        private static string DecryptString(byte[] key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }

}
