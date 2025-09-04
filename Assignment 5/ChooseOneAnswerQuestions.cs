using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5
{
    internal class ChooseOneAnswerQuestions : Questions
    {
        int QAnswer;
        List<string> Choices ;

        public ChooseOneAnswerQuestions(string qHeader, string qBody, string qLevel, int qMark, List<string> choices, int qAnswer) : base(qHeader, qBody, qLevel, qMark)
        {
            QAnswer = qAnswer;
            Choices = choices;
        }

        public override void Display()
        {
            Console.WriteLine($"{QHeader} ({QMark} Marks)");
            Console.WriteLine(QBody);
            for (int i = 0; i < Choices.Count; i++)
                Console.WriteLine($"{i + 1}. {Choices[i]}");
        }
        public override string GetCorrectAnswer()
        {
            return Choices[QAnswer];
        }
    }
}
