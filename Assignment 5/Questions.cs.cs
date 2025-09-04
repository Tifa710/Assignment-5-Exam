using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5
{
    internal abstract class Questions
    {
       public string QHeader {  get; set; }
       public string QBody {  get; set; }
       public string QLevel { get; set; }
       public int QMark {  get; set; }
        protected Questions(string qHeader, string qBody, string qLevel, int qMark)
        {
            QHeader = qHeader;
            QBody = qBody;
            QLevel = qLevel;
            QMark = qMark;
        }
        public abstract void Display();
        public abstract string GetCorrectAnswer();
    }
}
