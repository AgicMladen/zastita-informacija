using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Zastita18553
{
    public static class FileProcessor
    {
        public static void EncryptFileFoursquare(string inputPath, string outputPath, string key)
        {
            string key1 = key.Substring(0, key.Length / 2);
            string key2 = key.Substring(key.Length / 2);
            var fs = new FoursquareCipher(key1, key2);

            string text = File.ReadAllText(inputPath);
            string enc = fs.Encrypt(text);
            File.WriteAllText(outputPath, enc);
        }

        public static void DecryptFileFoursquare(string inputPath, string outputPath, string key)
        {
            string key1 = key.Substring(0, key.Length / 2);
            string key2 = key.Substring(key.Length / 2);
            var fs = new FoursquareCipher(key1, key2);

            string text = File.ReadAllText(inputPath);
            string dec = fs.Decrypt(text);
            File.WriteAllText(outputPath, dec);
        }

        public static void EncryptFileLEA_PCBC(string inputPath, string outputPath, byte[] key, byte[] iv)
        {
            byte[] data = File.ReadAllBytes(inputPath);
            var cipher = new LEA_PCBC(key);
            byte[] enc = cipher.Encrypt(data, iv);
            File.WriteAllBytes(outputPath, enc);
        }

        public static void DecryptFileLEA_PCBC(string inputPath, string outputPath, byte[] key, byte[] iv)
        {
            byte[] data = File.ReadAllBytes(inputPath);
            var cipher = new LEA_PCBC(key);
            byte[] dec = cipher.Decrypt(data, iv);
            File.WriteAllBytes(outputPath, dec);
        }
    }
}
