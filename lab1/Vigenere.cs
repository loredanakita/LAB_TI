using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab1
{
    internal class Vigenere
    {
        private string key;
        private string text;
        private string result;
        private const string Alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const int N = 33;
        public Vigenere(string text, string key)
        {
            this.text = text;
            this.key = key;
        }

        private char ChangeRegister(char ch)
        {
            if (ch == 'ё')
                return 'Ё';
            return (char)(ch - 'а' + 'А');
        }

        private string ChangeWordRegister(string text)
        {
            string correctText = "";
            for (int i = 0; i < text.Length; i++)
                if (text[i] >= 'А' && text[i] <= 'Я' || text[i] == 'Ё')
                    correctText += text[i];
                else if (text[i] >= 'а' && text[i] <= 'я' || text[i] == 'ё')
                    correctText += ChangeRegister(text[i]);

            return correctText;
        }

        //Сдвигает каждую букву ключа на k позиций для создания прогрессивного ключа
        private string CaesarRot(string text, int k)
        {
            char[] newText = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == 'Я')
                    newText[i] = 'А';
                else
                    for (int j = 0; j < Alphabet.Length; j++)
                    {
                        if (text[i] == Alphabet[j])
                            newText[i] = Alphabet[j + 1];
                    }
            }
            string result = new string(newText);
            return result;
        }

        private string ModifyKey(string key)
        {
            int length = text.Length;
            char[] newKey = new char[length];
            int i = 0;
            while (i < length)
            {
                for (int j = 0; j < key.Length && i < length; j++)
                {
                    newKey[i] += key[j];
                    i++;
                }
                if (i != length)
                    key = CaesarRot(key, 1);
            }

            string result = new string(newKey);
            return result;
        }

        private string Encrypt()
        {
            char[] cipherText = new char[text.Length];
            for (int i = 0; i < cipherText.Length; i++)
            {
                int m = FindAlphabetPosition(text[i]);
                int k = FindAlphabetPosition(key[i]);

                int index = (m + k) % N;

                cipherText[i] = Alphabet[index];
            }
            string result = new string(cipherText);
            return result;
        }

        public string Encode()
        {
            text = ChangeWordRegister(text);
            key = ChangeWordRegister(key);
            key = ModifyKey(key);

            return Encrypt();
        }

        private int FindAlphabetPosition(char ch)
        {
            int index = 0;
            for (int i = 0; i < Alphabet.Length; i++)
            {
                if (ch == Alphabet[i])
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        private string Decrypt()
        {
            char[] plainText = new char[text.Length];
            for (int i = 0; i < plainText.Length; i++)
            {
                int c = FindAlphabetPosition(text[i]);
                int k = FindAlphabetPosition(key[i]);

                int index = (c - k + N) % N;

                plainText[i] = Alphabet[index];
            }
            string result = new string(plainText);
            return result;
        }

        public string Decode()
        {
            text = ChangeWordRegister(text);
            key = ChangeWordRegister(key);
            key = ModifyKey(key);

            return Decrypt();
        }

        public static bool CheckCorrect(string text)
        {
            bool correct = false;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= 'а' && text[i] <= 'я' || text[i] >= 'А' && text[i] <= 'Я'
                    || text[i] == 'Ё' || text[i] == 'ё')
                {
                    correct = true;
                    break;
                }
            }
            return correct;
        }
    }
}
