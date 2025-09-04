using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5
{
    internal class MultipaleChoiceQuestions : Questions
    {
        List<int> QAnswer;
        List<string> Choices;

        public MultipaleChoiceQuestions(List<int> qAnswer, List<string> choices , string qHeader, string qBody, string qLevel, int qMark) : base(qHeader, qBody, qLevel, qMark)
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
            List<string> answers = new List<string>();
            foreach (int i in QAnswer)
                answers.Add(Choices[i]);
            return string.Join(", ", answers);
        }
    }
}
