using DalFacade.DO;
using DalFacade.DalApi;
using Tools;
using System.Reflection;



namespace Dal
{
    internal class QuestionImplementation : IQuestion
    {


        // Create a new question and add it to the data source
        public int Create(Question item)
        {
            Question newQuestion = item with { Id = DataSource.Config.NextQuestionId };
            DataSource.Questions.Add(newQuestion);
            return newQuestion.Id;
        }



        // Delete an existing question from the data source
        public void Delete(int id)
        {
            foreach (var question in DataSource.Questions)
            {
                if (question?.Id == id)
                {
                    DataSource.Questions.Remove(question);
                    return;
                }
            }

            throw new DalDoesNotExistException($"שאלה עם מזהה {id} לא קיימת.");
        }


        // Read a question from the data source by its ID
        public Question? Read(int id)
        {

            return null;
        }

        // Read all questions from the data source
        public List<Question?> ReadAll(Func<Question, bool>? filter = null)
        {
            if (filter == null)
                return new List<Question?>(DataSource.Questions);

            return DataSource.Questions.Where(filter).ToList();
        }
 
        
        // Update an existing question in the data source
        public void Update(Question item)
        {
            var existing = Read(item.Id);
            if (existing == null)
                throw new DalDoesNotExistException($"שאלה עם מזהה {item.Id} לא קיימת.");

            DataSource.Questions.Remove(existing);
            DataSource.Questions.Add(item);
        }
    }
}