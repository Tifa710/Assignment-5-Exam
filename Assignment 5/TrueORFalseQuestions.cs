using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5
{
    internal class TrueORFalseQuestions : Questions
    {
        bool QAnswer;

        public TrueORFalseQuestions( string qHeader, string qBody, string qLevel, int qMark , bool qAnswer) : base ( qHeader,qBody,  qLevel,  qMark)
        {
            QAnswer = qAnswer;
        }
        public override void Display()
        {
            Console.WriteLine($"{QHeader} ({QMark} Marks)");
            Console.WriteLine(QBody);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
        public override string GetCorrectAnswer()
        {
            if (QAnswer)
            {
                return "True";
            }
            return "False";
        }
    }
}
