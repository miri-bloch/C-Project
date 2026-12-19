using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BO
{
    public class Test
    {
        public int Id { get; init; }
        public ExamTopic ExamTopic { get; set; }
        public DateTime Date { get; set; }
        public int NumOfQuestions { get; set; }


        public override string ToString() => this.ToStringProperty();
    }

}
