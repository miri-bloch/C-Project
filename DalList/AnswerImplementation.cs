
using DalFacade.DalApi;
using DalFacade.DO;
using Tools;
using System.Reflection;
using System.Linq;
namespace Dal
{
    internal class AnswerImplementation : IAnswer
    {
        // Create a new answer and add it to the data source
        public int Create(Answer item)
        {
            Answer newanswer = item with { Id = DataSource.Config.NextAnswerId };
            DataSource.Answers.Add(newanswer);
            return newanswer.Id;                                                                       
        }

        // Delete an existing answer from the data source
        public void Delete(int id)
        {
            var answer = DataSource.Answers.FirstOrDefault(a => a?.Id == id);
            if (answer == null)
                throw new DalDoesNotExistException($"תשובה עם מזהה {id} לא קיימת.");
            DataSource.Answers.Remove(answer);
        }

        // Read an answer from the data source by its ID

        public Answer? Read(int id)
        {
            return DataSource.Answers.FirstOrDefault(a => a?.Id == id);
        }




        // Read all answers from the data source

        public List<Answer?> ReadAll(Func<Answer, bool>? filter = null)
        {
            if (filter == null)
                return new List<Answer?>(DataSource.Answers);

            return DataSource.Answers.Where(filter).ToList();
        }


        // Update an existing answer in the data source
        public void Update(Answer item)
        {
            var existing = Read(item.Id);
            if (existing == null)
                throw new DalDoesNotExistException($"תשובה עם מזהה {item.Id} לא קיימת.");



            DataSource.Answers.Remove(existing);
            DataSource.Answers.Add(item);
        }




    }
}
