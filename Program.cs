using System.ComponentModel.Design;

namespace _03_practice_work
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Вставити в задану позицію рядка інший рядок.
            //string message = "Hello World";
            //Console.WriteLine($"after before:: {message}");
            //Console.WriteLine("введи- позицію куди додати рядок");
            //int index = int.Parse(Console.ReadLine()!);
            //Console.WriteLine("Введи текст який ти хочеш додати");
            //string text = Console.ReadLine();
            //string newmessage = message.Insert(index, text);
            //Console.WriteLine($"after message:: {newmessage}");





            //Визначити, чи є рядок паліндромом. Паліндром – це число, слово або фраза, яка однаково читається в обох напрямках.
            //string Word = Console.ReadLine();
            //string reverse = "";
            //for (int i = Word.Length - 1; i >= 0; i--)
            //{
            //    reverse += Word[i];
            //}
            //Console.WriteLine(Word);
            //Console.WriteLine(reverse);
            //if (Word == reverse)
            //{
            //    Console.WriteLine("Word is palindrom ");
            //}
            //else
            //{
            //    Console.WriteLine("Word is not palindrom ");
            //}



            //Дано текст. Визначте відсоткове відношення малих і великих літер до загальної кількості символів в ньому.
            string str = "Дано текст. Визначте відсоткове відношення малих і великих літер до загальної кількості символів в ньому.";
            int lowercount = 0;
            int uppercount = 0;
            foreach (char letter in str)
            {
                if (Char.IsLower(letter))
                {
                    lowercount++;
                }
                if (Char.IsUpper(letter))
                {
                    uppercount++;
                }
            }
            Console.WriteLine(lowercount);
            int coutall = str.Length;
            Console.WriteLine(coutall);
            Console.WriteLine(uppercount);

        }
    }
}
