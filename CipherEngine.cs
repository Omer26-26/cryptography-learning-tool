using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Numerics;

namespace CryptographyLearningTool
{
    public static class CipherEngine
    {

        public static readonly string Alphabet = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";
        public static readonly int N = 29;





        public static string PrepareText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            var sb = new StringBuilder();
            foreach (char c in text)
            {
                char upper = TurkishUpper(c);
                if (Alphabet.IndexOf(upper) >= 0)
                    sb.Append(upper);
            }
            return sb.ToString();
        }

        private static char TurkishUpper(char c)
        {
            switch (c)
            {
                case 'a': return 'A';
                case 'b': return 'B';
                case 'c': return 'C';
                case 'ç': return 'Ç';
                case 'd': return 'D';
                case 'e': return 'E';
                case 'f': return 'F';
                case 'g': return 'G';
                case 'ğ': return 'Ğ';
                case 'h': return 'H';
                case 'ı': return 'I';
                case 'i': return 'İ';
                case 'j': return 'J';
                case 'k': return 'K';
                case 'l': return 'L';
                case 'm': return 'M';
                case 'n': return 'N';
                case 'o': return 'O';
                case 'ö': return 'Ö';
                case 'p': return 'P';
                case 'r': return 'R';
                case 's': return 'S';
                case 'ş': return 'Ş';
                case 't': return 'T';
                case 'u': return 'U';
                case 'ü': return 'Ü';
                case 'v': return 'V';
                case 'y': return 'Y';
                case 'z': return 'Z';
                default: return char.ToUpper(c);
            }
        }




        public static string CaesarEncrypt(string plainText, int key)
        {
            string text = PrepareText(plainText);
            var sb = new StringBuilder();
            foreach (char c in text)
            {
                int idx = Alphabet.IndexOf(c);
                int newIdx = ((idx + key) % N + N) % N;
                sb.Append(Alphabet[newIdx]);
            }
            return sb.ToString();
        }

        public static string CaesarDecrypt(string cipherText, int key)
        {
            var sb = new StringBuilder();
            foreach (char c in cipherText)
            {
                int idx = Alphabet.IndexOf(c);
                if (idx < 0) continue;
                int newIdx = ((idx - key) % N + N) % N;
                sb.Append(Alphabet[newIdx]);
            }
            return sb.ToString();
        }






        public static string AffineEncrypt(string plainText, int a, int b)
        {
            if (GCD(a, N) != 1)
                throw new ArgumentException("'a' must be coprime with 29.");

            string text = PrepareText(plainText);
            var sb = new StringBuilder();
            foreach (char c in text)
            {
                int idx = Alphabet.IndexOf(c);
                int newIdx = ((a * idx + b) % N + N) % N;
                sb.Append(Alphabet[newIdx]);
            }
            return sb.ToString();
        }

        public static string AffineDecrypt(string cipherText, int a, int b)
        {
            if (GCD(a, N) != 1)
                throw new ArgumentException("'a' must be coprime with 29.");

            int aInv = ModInverse(a, N);
            var sb = new StringBuilder();
            foreach (char c in cipherText)
            {
                int idx = Alphabet.IndexOf(c);
                if (idx < 0) continue;
                int newIdx = ((aInv * (idx - b)) % N + N) % N;
                sb.Append(Alphabet[newIdx]);
            }
            return sb.ToString();
        }

        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0) { int t = b; b = a % b; a = t; }
            return a;
        }

        private static int ModInverse(int a, int m)
        {
            a = ((a % m) + m) % m;
            for (int x = 1; x < m; x++)
            {
                if ((a * x) % m == 1) return x;
            }
            throw new ArgumentException("Modular inverse was not found.");
        }






        public static string SubstitutionEncrypt(string plainText, string keyAlphabet)
        {
            keyAlphabet = keyAlphabet.ToUpper();
            if (keyAlphabet.Length != N)
                throw new ArgumentException("The key alphabet must have 29 characters.");

            string text = PrepareText(plainText);
            var sb = new StringBuilder();
            foreach (char c in text)
            {
                int idx = Alphabet.IndexOf(c);
                sb.Append(keyAlphabet[idx]);
            }
            return sb.ToString();
        }

        public static string SubstitutionDecrypt(string cipherText, string keyAlphabet)
        {
            keyAlphabet = keyAlphabet.ToUpper();
            if (keyAlphabet.Length != N)
                throw new ArgumentException("The key alphabet must have 29 characters.");

            var sb = new StringBuilder();
            foreach (char c in cipherText)
            {
                int idx = keyAlphabet.IndexOf(c);
                if (idx < 0) continue;
                sb.Append(Alphabet[idx]);
            }
            return sb.ToString();
        }







        public static string NumberKeyEncrypt(string plainText, int k)
        {
            if (k <= 0) throw new ArgumentException("The key must be greater than zero.");

            string text = PrepareText(plainText);
            int rowCount = (int)Math.Ceiling((double)text.Length / k);


            while (text.Length < rowCount * k)
                text += "Z";

            char[,] matrix = new char[rowCount, k];
            int idx = 0;


            for (int i = 0; i < rowCount; i++)
                for (int j = 0; j < k; j++)
                    matrix[i, j] = text[idx++];


            var sb = new StringBuilder();
            for (int j = 0; j < k; j++)
                for (int i = 0; i < rowCount; i++)
                    sb.Append(matrix[i, j]);

            return sb.ToString();
        }

        public static string NumberKeyDecrypt(string cipherText, int k)
        {
            if (k <= 0) throw new ArgumentException("The key must be greater than zero.");

            int rowCount = (int)Math.Ceiling((double)cipherText.Length / k);
            char[,] matrix = new char[rowCount, k];
            int idx = 0;


            for (int j = 0; j < k; j++)
            {
                for (int i = 0; i < rowCount; i++)
                {
                    if (idx < cipherText.Length)
                        matrix[i, j] = cipherText[idx++];
                }
            }


            var sb = new StringBuilder();
            for (int i = 0; i < rowCount; i++)
                for (int j = 0; j < k; j++)
                    sb.Append(matrix[i, j]);


            return sb.ToString().TrimEnd('Z');
        }






        public static string PermutationEncrypt(string plainText, int[] perm)
        {
            int blockSize = perm.Length;
            if (blockSize == 0) throw new ArgumentException("The permutation cannot be empty.");

            string text = PrepareText(plainText);

            while (text.Length % blockSize != 0)
                text += 'Z';

            var sb = new StringBuilder();
            for (int i = 0; i < text.Length; i += blockSize)
            {
                string block = text.Substring(i, blockSize);
                char[] encrypted = new char[blockSize];
                for (int j = 0; j < blockSize; j++)
                {
                    encrypted[j] = block[perm[j]];
                }
                sb.Append(new string(encrypted));
            }
            return sb.ToString();
        }

        public static string PermutationDecrypt(string cipherText, int[] perm)
        {
            int blockSize = perm.Length;
            if (blockSize == 0) throw new ArgumentException("The permutation cannot be empty.");


            int[] inversePerm = new int[blockSize];
            for (int i = 0; i < blockSize; i++)
                inversePerm[perm[i]] = i;

            var sb = new StringBuilder();
            for (int i = 0; i < cipherText.Length; i += blockSize)
            {
                int len = Math.Min(blockSize, cipherText.Length - i);
                string block = cipherText.Substring(i, len);
                if (len < blockSize)
                {
                    sb.Append(block);
                    break;
                }
                char[] decrypted = new char[blockSize];
                for (int j = 0; j < blockSize; j++)
                {
                    decrypted[j] = block[inversePerm[j]];
                }
                sb.Append(new string(decrypted));
            }
            return sb.ToString().TrimEnd('Z');
        }






        public static string RouteEncrypt(string plainText, int rows, int cols)
        {
            string text = PrepareText(plainText);


            while (text.Length < rows * cols)
                text += 'Z';


            char[,] matrix = new char[rows, cols];
            int k = 0;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    matrix[r, c] = text[k++];


            StringBuilder sb = new StringBuilder();
            int ust = 0, alt = rows - 1, sol = 0, sag = cols - 1;

            while (ust <= alt && sol <= sag)
            {

                for (int i = alt; i >= ust; i--) sb.Append(matrix[i, sol]);
                sol++;


                if (ust <= alt)
                {
                    for (int i = sol; i <= sag; i++) sb.Append(matrix[ust, i]);
                    ust++;
                }


                if (sol <= sag)
                {
                    for (int i = ust; i <= alt; i++) sb.Append(matrix[i, sag]);
                    sag--;
                }


                if (ust <= alt)
                {
                    for (int i = sag; i >= sol; i--) sb.Append(matrix[alt, i]);
                    alt--;
                }
            }
            return sb.ToString();
        }

        public static string RouteDecrypt(string cipherText, int rows, int cols)
        {
            if (string.IsNullOrEmpty(cipherText) || cipherText.Length < rows * cols) return cipherText;

            char[,] matrix = new char[rows, cols];
            int kIdx = 0;
            int ust = 0, alt = rows - 1, sol = 0, sag = cols - 1;


            while (ust <= alt && sol <= sag)
            {
                for (int i = alt; i >= ust; i--) matrix[i, sol] = cipherText[kIdx++];
                sol++;

                if (ust <= alt && kIdx < cipherText.Length)
                {
                    for (int i = sol; i <= sag; i++) matrix[ust, i] = cipherText[kIdx++];
                    ust++;
                }

                if (sol <= sag && kIdx < cipherText.Length)
                {
                    for (int i = ust; i <= alt; i++) matrix[i, sag] = cipherText[kIdx++];
                    sag--;
                }

                if (ust <= alt && kIdx < cipherText.Length)
                {
                    for (int i = sag; i >= sol; i--) matrix[alt, i] = cipherText[kIdx++];
                    alt--;
                }
            }


            StringBuilder sb = new StringBuilder();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    sb.Append(matrix[r, c]);

            return sb.ToString().TrimEnd('Z');
        }





        public static string ZigzagEncrypt(string plainText, int rails)
        {
            if (rails <= 1) return PrepareText(plainText);

            string text = PrepareText(plainText);
            if (text.Length == 0) return "";

            string[] rows = new string[rails];
            for (int i = 0; i < rails; i++) rows[i] = "";

            int currentRow = 0;
            bool goingDown = true;

            foreach (char c in text)
            {
                rows[currentRow] += c;
                if (currentRow == 0) goingDown = true;
                else if (currentRow == rails - 1) goingDown = false;
                currentRow += goingDown ? 1 : -1;
            }

            return string.Join("", rows);
        }

        public static string ZigzagDecrypt(string cipherText, int rails)
        {
            if (rails <= 1) return cipherText;
            if (cipherText.Length == 0) return "";

            int len = cipherText.Length;


            int[] rowLengths = new int[rails];
            int currentRow = 0;
            bool goingDown = true;

            for (int i = 0; i < len; i++)
            {
                rowLengths[currentRow]++;
                if (currentRow == 0) goingDown = true;
                else if (currentRow == rails - 1) goingDown = false;
                currentRow += goingDown ? 1 : -1;
            }


            string[] rows = new string[rails];
            int idx = 0;
            for (int r = 0; r < rails; r++)
            {
                rows[r] = cipherText.Substring(idx, rowLengths[r]);
                idx += rowLengths[r];
            }


            int[] rowIdx = new int[rails];
            var sb = new StringBuilder();
            currentRow = 0;
            goingDown = true;
            for (int i = 0; i < len; i++)
            {
                sb.Append(rows[currentRow][rowIdx[currentRow]]);
                rowIdx[currentRow]++;
                if (currentRow == 0) goingDown = true;
                else if (currentRow == rails - 1) goingDown = false;
                currentRow += goingDown ? 1 : -1;
            }

            return sb.ToString();
        }




        public static int[] ParsePermutation(string input)
        {
            return input.Split(new[] { ',', ';', ' ', '|', '[', ']', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.Parse(s.Trim()))
                        .ToArray();
        }




        public static string[] ParseKeys(string input)
        {
            if (string.IsNullOrEmpty(input)) return new string[0];

            char[] separators = { ',', ';', ' ', '|', '(', ')', '[', ']', '{', '}' };
            return input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        }







        public static string VigenereEncrypt(string plainText, string key)
        {
            string text = PrepareText(plainText);
            string k    = PrepareText(key);
            if (k.Length == 0)
                throw new ArgumentException("The key word must contain letters from the Turkish alphabet.");

            var sb = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                int p   = Alphabet.IndexOf(text[i]);
                int ki  = Alphabet.IndexOf(k[i % k.Length]);
                int idx = (p + ki) % N;
                sb.Append(Alphabet[idx]);
            }
            return sb.ToString();
        }

        public static string VigenereDecrypt(string cipherText, string key)
        {
            string k = PrepareText(key);
            if (k.Length == 0)
                throw new ArgumentException("The key word must contain letters from the Turkish alphabet.");

            var sb = new StringBuilder();
            for (int i = 0; i < cipherText.Length; i++)
            {
                int c   = Alphabet.IndexOf(cipherText[i]);
                if (c < 0) continue;
                int ki  = Alphabet.IndexOf(k[i % k.Length]);
                int idx = ((c - ki) % N + N) % N;
                sb.Append(Alphabet[idx]);
            }
            return sb.ToString();
        }




        public static string HillTransform(string text, int[] keyValues, bool encrypt)
        {
            int n = (int)Math.Sqrt(keyValues.Length);
            if (n * n != keyValues.Length) return "ERROR: The key must form a square matrix!";


            int[,] matrix = new int[n, n];
            int idx = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    matrix[i, j] = keyValues[idx++];

            string cleanText = PrepareText(text);

            while (cleanText.Length % n != 0) cleanText += "A";

            int[,] workingMatrix = matrix;
            if (!encrypt)
            {
                workingMatrix = InvertMatrixMod(matrix, 29);
                if (workingMatrix == null) return "ERROR: The matrix has no inverse modulo 29!";
            }

            string result = "";
            for (int i = 0; i < cleanText.Length; i += n)
            {
                int[] blockVector = new int[n];
                for (int j = 0; j < n; j++) blockVector[j] = Alphabet.IndexOf(cleanText[i + j]);

                for (int column = 0; column < n; column++)
                {
                    long sum = 0;

                    for (int row = 0; row < n; row++)
                    {
                        sum += (long)blockVector[row] * workingMatrix[row, column];
                    }

                    int modResult = (int)(sum % 29);
                    if (modResult < 0) modResult += 29;

                    result += Alphabet[modResult];
                }
            }
            return result;
        }

        public static int[,] InvertMatrixMod(int[,] matrix, int mod)
        {
            int n = matrix.GetLength(0);
            if (n == 2)
            {
                int det = (matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0]) % mod;
                if (det < 0) det += mod;
                int inverseDeterminant = ModularInverse(det, mod);
                if (inverseDeterminant == -1) return null;
                return new int[2, 2] {
                    { (matrix[1, 1] * inverseDeterminant) % mod, ((-matrix[0, 1] + mod) * inverseDeterminant) % mod },
                    { ((-matrix[1, 0] + mod) * inverseDeterminant) % mod, (matrix[0, 0] * inverseDeterminant) % mod }
                };
            }
            else if (n == 3) return InvertMatrix3x3Mod(matrix, mod);
            return null;
        }

        public static int[,] InvertMatrix3x3Mod(int[,] matrix, int mod)
        {
            long det = (long)matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1])
                     - (long)matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])
                     + (long)matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);

            int detInt = (int)(det % mod);
            if (detInt < 0) detInt += mod;

            int inverseDeterminant = ModularInverse(detInt, mod);
            if (inverseDeterminant == -1) return null;

            int[,] inverse = new int[3, 3];

            inverse[0, 0] = (int)(((matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1]) * (long)inverseDeterminant) % mod);
            inverse[0, 1] = (int)(((-(matrix[0, 1] * matrix[2, 2] - matrix[0, 2] * matrix[2, 1])) * (long)inverseDeterminant) % mod);
            inverse[0, 2] = (int)(((matrix[0, 1] * matrix[1, 2] - matrix[0, 2] * matrix[1, 1]) * (long)inverseDeterminant) % mod);

            inverse[1, 0] = (int)(((-(matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])) * (long)inverseDeterminant) % mod);
            inverse[1, 1] = (int)(((matrix[0, 0] * matrix[2, 2] - matrix[0, 2] * matrix[2, 0]) * (long)inverseDeterminant) % mod);
            inverse[1, 2] = (int)(((-(matrix[0, 0] * matrix[1, 2] - matrix[0, 2] * matrix[1, 0])) * (long)inverseDeterminant) % mod);

            inverse[2, 0] = (int)(((matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]) * (long)inverseDeterminant) % mod);
            inverse[2, 1] = (int)(((-(matrix[0, 0] * matrix[2, 1] - matrix[0, 1] * matrix[2, 0])) * (long)inverseDeterminant) % mod);
            inverse[2, 2] = (int)(((matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0]) * (long)inverseDeterminant) % mod);

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (inverse[i, j] < 0) inverse[i, j] += mod;

            return inverse;
        }

        public static int ModularInverse(int a, int m)
        {
            a %= m; if (a < 0) a += m;
            for (int x = 1; x < m; x++) if ((a * x) % m == 1) return x;
            return -1;
        }









        public static string FourSquareEncrypt(string plainText, string key1, string key2)
        {
            string m1 = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZX";
            string m2 = string.IsNullOrEmpty(key1) ? "MPJŞVÜXYRGZUDNCSÖOKEIHATĞBLFİÇ" : key1.ToUpper();
            string m3 = string.IsNullOrEmpty(key2) ? "HTFNJUÜSLBVPOIEÇYAÖCZGŞMĞRXDİK" : key2.ToUpper();
            string m4 = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZX";

            int cols = 5;


            string input = "";
            if (!string.IsNullOrEmpty(plainText))
            {
                foreach (char c in plainText)
                {
                    char upper = TurkishUpper(c);
                    if (m1.IndexOf(upper) >= 0)
                        input += upper;
                }
            }
            if (input.Length % 2 != 0) input += "X";

            string result = "";

            for (int i = 0; i < input.Length; i += 2)
            {
                char a = input[i];
                char b = input[i + 1];

                int i1 = m1.IndexOf(a);
                int i2 = m4.IndexOf(b);

                if (i1 == -1 || i2 == -1) continue;

                int r1 = i1 / cols;
                int c1 = i1 % cols;
                int r2 = i2 / cols;
                int c2 = i2 % cols;

                result += m2[r1 * cols + c2];
                result += m3[r2 * cols + c1];
            }
            return result;
        }

        public static string FourSquareDecrypt(string cipherText, string key1, string key2)
        {
            string m1 = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZX";
            string m2 = string.IsNullOrEmpty(key1) ? "MPJŞVÜXYRGZUDNCSÖOKEIHATĞBLFİÇ" : key1.ToUpper();
            string m3 = string.IsNullOrEmpty(key2) ? "HTFNJUÜSLBVPOIEÇYAÖCZGŞMĞRXDİK" : key2.ToUpper();
            string m4 = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZX";

            int cols = 5;


            string input = "";
            if (!string.IsNullOrEmpty(cipherText))
            {
                foreach (char c in cipherText)
                {
                    char upper = TurkishUpper(c);
                    if (m1.IndexOf(upper) >= 0)
                        input += upper;
                }
            }

            string result = "";

            for (int i = 0; i < input.Length; i += 2)
            {
                if (i + 1 >= input.Length) break;
                char a = input[i];
                char b = input[i + 1];

                int i1 = m2.IndexOf(a);
                int i2 = m3.IndexOf(b);

                if (i1 == -1 || i2 == -1) continue;

                int r1 = i1 / cols;
                int c1 = i1 % cols;
                int r2 = i2 / cols;
                int c2 = i2 % cols;

                result += m1[r1 * cols + c2];
                result += m4[r2 * cols + c1];
            }


            return result.TrimEnd('X');
        }
    }
}
