using System;
using System.Collections.Generic;
using System.Text;
using DalFacade.DalApi;

namespace Dal
{
    internal sealed class DalList : IDal
    {
        private static readonly DalList instance = new DalList();
    public static DalList Instance
    {
        get
        {
            return  instance;
        }
    }

    public IQuestion Questions => new QuestionImplementation();

        public ITest Tests => new TestImplementation();
        public IAnswer Answers => new AnswerImplementation();

        public IStudent Students => new StudentImplementation();
		public IStudentQuestion StudentQuestions => new StudentQuestionImplementation();

		private DalList() {}
	}
}
