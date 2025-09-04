namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Create Exam ===");

         
            Console.WriteLine("\nAdd True/False Question:");
            Console.Write("Header: ");
            string header1 = Console.ReadLine();
            Console.Write("Body: ");
            string body1 = Console.ReadLine();
            Console.Write("Level: ");
            string level1 = Console.ReadLine();
            Console.Write("Mark: ");
            int mark1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Correct Answer (true/false): ");
            bool answer1 = Convert.ToBoolean(Console.ReadLine());

            Questions q1 = new TrueORFalseQuestions(header1, body1, level1, mark1, answer1);

         
            Console.WriteLine("\nAdd Choose One Question:");
            Console.Write("Header: ");
            string header2 = Console.ReadLine();
            Console.Write("Body: ");
            string body2 = Console.ReadLine();
            Console.Write("Level: ");
            string level2 = Console.ReadLine();
            Console.Write("Mark: ");
            int mark2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("How many choices? ");
            int choiceCount = Convert.ToInt32(Console.ReadLine());
            List<string> choices2 = new List<string>();
            for (int i = 0; i < choiceCount; i++)
            {
                Console.Write($"Choice {i + 1}: ");
                choices2.Add(Console.ReadLine());
            }
            Console.Write("Correct Answer : ");
            int correctIndex2 = Convert.ToInt32(Console.ReadLine()) - 1;

            Questions q2 = new ChooseOneAnswerQuestions(header2, body2, level2, mark2, choices2, correctIndex2);

       
            Console.WriteLine("\nAdd Multiple Choice Question:");
            Console.Write("Header: ");
            string header3 = Console.ReadLine();
            Console.Write("Body: ");
            string body3 = Console.ReadLine();
            Console.Write("Level: ");
            string level3 = Console.ReadLine();
            Console.Write("Mark: ");
            int mark3 = Convert.ToInt32(Console.ReadLine());

            Console.Write("How many choices? ");
            int choiceCount3 = Convert.ToInt32(Console.ReadLine());
            List<string> choices3 = new List<string>();
            for (int i = 0; i < choiceCount3; i++)
            {
                Console.Write($"Choice {i + 1}: ");
                choices3.Add(Console.ReadLine());
            }

            Console.Write("Correct Answer : ");
            string[] parts = Console.ReadLine().Split(',');
            List<int> correctIndexes3 = new List<int>();
            foreach (string p in parts)
                correctIndexes3.Add(Convert.ToInt32(p.Trim()));

            Questions q3 = new MultipaleChoiceQuestions(correctIndexes3, choices3, header3, body3, level3, mark3);

        
            Console.WriteLine("\n=== Student Exam ===");

            int totalMarks = 0;
            int Marks = 0;


            q1.Display();
            Console.Write("Your Answer: ");
            string studentAnswer1 = Console.ReadLine();
            if (studentAnswer1.ToLower() == q1.GetCorrectAnswer().ToLower())
            {
                Console.WriteLine("Correct!\n");
                Marks += q1.QMark;
            }
            else
            {
                Console.WriteLine($"Wrong - Correct Answer: {q1.GetCorrectAnswer()}\n");
            }
            totalMarks += q1.QMark;

            
            q2.Display();
            Console.Write("Your Answer: ");
            string studentAnswer2 = Console.ReadLine();
            if (studentAnswer2.ToLower() == q2.GetCorrectAnswer().ToLower())
            {
                Console.WriteLine("Correct!\n");
                Marks += q2.QMark;
            }
            else
            {
                Console.WriteLine($"Wrong - Correct Answer: {q2.GetCorrectAnswer()}\n");
            }
            totalMarks += q2.QMark;

            q3.Display();
            Console.Write("Your Answer: ");
            string studentAnswer3 = Console.ReadLine();
            if (studentAnswer3.ToLower() == q3.GetCorrectAnswer().ToLower())
            {
                Console.WriteLine("Correct\n");
                Marks += q3.QMark;
            }
            else
            {
                Console.WriteLine($"Wrong - Correct Answer: {q3.GetCorrectAnswer()}\n");
            }
            totalMarks += q3.QMark;

            Console.WriteLine("=== Exam Finished ===");
            Console.WriteLine($"Your Score: {Marks}/{totalMarks}");
        }
    }
}
