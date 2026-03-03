using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class RailFence
    {
        private string text;
        private int key;
        private string result;
        public RailFence(string text, int key)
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

        private string EncodingSymbols()
        {
            if (key <= 1) return text;

            text = text.Replace(" ", "");

            // Создаем массив строк для каждого ряда
            string[] rails = new string[key];

            int rail = 0;
            int direction = 1; // 1 - вниз, -1 - вверх


            foreach (char c in text)
            {
                rails[rail] += c;

                // Меняем направление при достижении края
                rail += direction;
                if (rail == key - 1 || rail == 0)
                {
                    direction = -direction;
                }
            }

            // Объединяем все ряды
            string result = "";
            for (int i = 0; i < key; i++)
            {
                result += rails[i];
            }

            return result;
        }

        private string EncodeText()
        {
            text = ChangeWordRegister(text);

            return EncodingSymbols();
        }

        private string DecodingSymbols()
        {
            if (key <= 1 || string.IsNullOrEmpty(text)) return text;

            int n = text.Length;

            // Вычисляем длины рельсов
            int[] railLengths = new int[key];
            int rail = 0;
            int dir = 1;

            for (int i = 0; i < n; i++)
            {
                railLengths[rail]++;
                rail += dir;
                if (rail == 0 || rail == key - 1) dir = -dir;
            }

            // Разбиваем текст на части по рельсам
            string[] railStrings = new string[key];
            int start = 0;
            for (int i = 0; i < key; i++)
            {
                railStrings[i] = text.Substring(start, railLengths[i]);
                start += railLengths[i];
            }

            // Собираем результат
            rail = 0;
            dir = 1;
            int[] positions = new int[key];
            char[] result = new char[n];

            for (int i = 0; i < n; i++)
            {
                result[i] = railStrings[rail][positions[rail]++];
                rail += dir;
                if (rail == 0 || rail == key - 1) dir = -dir;
            }

            return new string(result);
        }

        public string GetDecoded()
        {
            text = ChangeWordRegister(text);

            return DecodingSymbols();
        }

        public string GetEncoded()
        {
            result = EncodeText();
            return result;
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
        public static bool CheckCorrectKey(string text)
        {
            bool correct = false;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= '0' && text[i] <= '9') 
                {
                    correct = true;
                    break;
                }
            }
            return correct;
        }
    }
}
