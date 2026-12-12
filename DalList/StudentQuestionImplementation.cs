using DalFacade.DO;
using DalFacade.DalApi;
using Tools;
using System.Reflection;
namespace Dal
{
    internal class StudentQuestionImplementation : IStudentQuestion
    {


        // Create a student-question association and add it to the data source
        public int Create(StudentQuestion item)
        {
            StudentQuestion newStudentQuestion = item with { StudentQuestionId = DataSource.Config.NextStudentQuestionId };
            DataSource.StudentQuestions.Add(newStudentQuestion);
            return newStudentQuestion.StudentQuestionId;
        }




        // Delete a student-question association from the data source

        public void Delete(int id)
        {
        foreach (var studentQuestion in DataSource.StudentQuestions)
            {
                if (studentQuestion?.StudentQuestionId == id)
                {
                    DataSource.StudentQuestions.Remove(studentQuestion);
                    return;
                }
            }       
            throw new DalDoesNotExistException($"קשר תלמיד-שאלה עם מזהה {id} לא קיים.");
        }
        



        // Read a student-question association from the data source by its ID
        public StudentQuestion? Read(int id)
        {
            
            return null;
        }








        public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
        {
            if (filter == null)
                return new List<StudentQuestion?>(DataSource.StudentQuestions);

            return DataSource.StudentQuestions.Where(filter).ToList();
        }


      
        public void Update(StudentQuestion item)
        {
            var existing = Read(item.StudentQuestionId);
            if (existing == null)
                throw new DalDoesNotExistException($"קשר תלמיד-שאלה עם מזהה {item.StudentQuestionId} לא קיים.");

            DataSource.StudentQuestions.Remove(existing);
            DataSource.StudentQuestions.Add(item);
        }
    }

    }


