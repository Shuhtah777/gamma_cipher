using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        // ===== ПАРАМЕТРИ (приклад для варіанту 1: адитивний) =====
        string sourceFile = "Source.txt";
        string codedFile = "Coded.txt";
        string decodedFile = "DeCoded.txt";

        int variant = 1; // змінюй тут: 1..20

        // Вибираємо генератор згідно з варіантом
        IEnumerator<int> gamma1, gamma2;
        switch (variant)
        {
            case 1: // адитивний
            case 2:
                gamma1 = AdditiveGen(4096, 4003, 59).GetEnumerator();
                gamma2 = AdditiveGen(4096, 4003, 59).GetEnumerator();
                break;

            case 3: // LCG
            case 4:
                gamma1 = LcgGen(4096, 5, 7, 4003).GetEnumerator();
                gamma2 = LcgGen(4096, 5, 7, 4003).GetEnumerator();
                break;

            case 5: // мультиплікативний
            case 6:
                gamma1 = MultiplicativeGen(4096, 7, 502).GetEnumerator();
                gamma2 = MultiplicativeGen(4096, 7, 502).GetEnumerator();
                break;

            default:
                // За замовчуванням візьмемо LCG з повним періодом (7–12)
                gamma1 = LcgGen(4096, 5, 1, 1).GetEnumerator();
                gamma2 = LcgGen(4096, 5, 1, 1).GetEnumerator();
                break;
        }

        Console.WriteLine("Encrypting...");
        StreamXorFile(sourceFile, codedFile, gamma1);
        Console.WriteLine("Decrypting...");
        StreamXorFile(codedFile, decodedFile, gamma2);

        Console.WriteLine("Готово! Перевір файл DeCoded.txt — він має співпадати з Source.txt.");
    }

    // ====== Генератори ======
    static IEnumerable<int> AdditiveGen(int m, int y0, int y1)
    {
        int a = y0 % m;
        int b = y1 % m;
        yield return a;
        yield return b;
        while (true)
        {
            int c = (a + b) % m;
            yield return c;
            a = b;
            b = c;
        }
    }

    static IEnumerable<int> LcgGen(int m, int a, int b, int y0)
    {
        int y = y0 % m;
        while (true)
        {
            yield return y;
            y = (a * y + b) % m;
        }
    }

    static IEnumerable<int> MultiplicativeGen(int m, int a, int y0)
    {
        int y = y0 % m;
        while (true)
        {
            yield return y;
            y = (a * y) % m;
        }
    }

    // ====== Шифрування/дешифрування (XOR з гаммою) ======
    static void StreamXorFile(string inputFile, string outputFile, IEnumerator<int> gamma)
    {
        using FileStream fin = new FileStream(inputFile, FileMode.Open, FileAccess.Read);
        using FileStream fout = new FileStream(outputFile, FileMode.Create, FileAccess.Write);

        int b;
        while ((b = fin.ReadByte()) != -1)
        {
            gamma.MoveNext();
            int g = gamma.Current & 0xFF; // беремо лише нижні 8 біт
            fout.WriteByte((byte)(b ^ g));
        }
    }
}
