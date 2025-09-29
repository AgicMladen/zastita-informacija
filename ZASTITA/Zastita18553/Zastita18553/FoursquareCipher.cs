using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zastita18553
{
    public class FoursquareCipher
    {
        private readonly char[,] square1;
        private readonly char[,] square2;
        private readonly char[,] square3;
        private readonly char[,] square4;
        private const string alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; // J izostavljen

        public FoursquareCipher(string key1, string key2)
        {
            square1 = GenerateSquare(alphabet);
            square4 = GenerateSquare(alphabet);
            square2 = GenerateSquare(BuildKeyAlphabet(key1));
            square3 = GenerateSquare(BuildKeyAlphabet(key2));
        }

        private string BuildKeyAlphabet(string key)
        {
            key = key.ToUpper().Replace("J", "I");
            string result = "";
            foreach (char c in key + alphabet)
            {
                if (!result.Contains(c))
                    result += c;
            }
            return result;
        }

        private char[,] GenerateSquare(string alpha)
        {
            var square = new char[5, 5];
            int index = 0;
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    square[r, c] = alpha[index++];
            return square;
        }

        private (int, int) Find(char[,] square, char c)
        {
            c = c == 'J' ? 'I' : c;
            for (int r = 0; r < 5; r++)
                for (int c2 = 0; c2 < 5; c2++)
                    if (square[r, c2] == c)
                        return (r, c2);
            throw new Exception("Char not found: " + c);
        }

        public string Encrypt(string plaintext)
        {
            //plaintext = plaintext.ToUpper().Replace("J", "I");
            plaintext = Normalize(plaintext);
            if (plaintext.Length % 2 == 1) plaintext += "X";
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < plaintext.Length; i += 2)
            {
                char a = plaintext[i];
                char b = plaintext[i + 1];

                var (r1, c1) = Find(square1, a);
                var (r2, c2) = Find(square4, b);

                char enc1 = square2[r1, c2];
                char enc2 = square3[r2, c1];

                sb.Append(enc1).Append(enc2);
            }
            return sb.ToString();
        }

        public string Decrypt(string ciphertext)
        {
            ciphertext = Normalize(ciphertext);
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < ciphertext.Length; i += 2)
            {
                char a = ciphertext[i];
                char b = ciphertext[i + 1];

                var (r1, c1) = Find(square2, a); // iz square2
                var (r2, c2) = Find(square3, b); // iz square3

                // OBRNUTO: koristimo iste r i c, ali zamenjujemo tablice
                char dec1 = square1[r1, c2];
                char dec2 = square4[r2, c1];

                sb.Append(dec1).Append(dec2);
            }
            return sb.ToString();
        }

        private string Normalize(string input)
        {
            input = input.ToUpper().Replace("J", "I");
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (alphabet.Contains(c)) // samo slova iz definisanog alfabeta
                    sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
