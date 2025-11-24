using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Chương trình đoán số ===");

        int targetNumber;

        // KỊCH BẢN 1: THUA CUỘC (Hình bên trái)
        targetNumber = 123;

        // KỊCH BẢN 2: THẮNG CUỘC (Hình bên phải)
         //targetNumber = 107; 

        string targetString = targetNumber.ToString();

        int attempt = 1;
        const int MAX_GUESS = 7;
        string guess;
        string feedback = "";

        while (feedback != "+++" && attempt <= MAX_GUESS)
        {
            Console.Write($"Lần đoán thứ {attempt}: ");
            guess = Console.ReadLine();

            if (guess == null || guess.Length != 3 || !int.TryParse(guess, out _))
            {
                Console.WriteLine("⚠️ Vui lòng nhập đúng 3 chữ số.");
                continue;
            }

            feedback = GetFeedback(targetString, guess);
            Console.WriteLine($"Phản hồi từ máy tính: {feedback}");
            attempt++;
        }

        Console.WriteLine("-------------------------------------");
        int finalAttempt = attempt - 1;
        Console.WriteLine($"Người chơi đã đoán {finalAttempt} Lần. Trò chơi kết thúc!");

        if (feedback == "+++")
        {
            Console.WriteLine($"Người chơi thắng cuộc sau {finalAttempt} lần đoán!");
        }
        else
        {
            Console.WriteLine("Người chơi thua cuộc.");
            Console.WriteLine($"Số cần đoán là: {targetNumber}");
        }

        Console.ReadLine();
    }

    static string GetFeedback(string target, string guess)
    {
        string feedback = "";

        for (int i = 0; i < target.Length; i++)
        {
            if (target[i] == guess[i])
            {
                feedback += "+";
            }
            else if (target.Contains(guess[i].ToString()))
            {
                feedback += "?";
            }
        }

        return feedback;
    }
}