using DalFacade.DO;
using DalFacade.DalApi;
using Tools;
using System.Reflection;
namespace Dal
{
    internal class StudentImplementation : IStudent
    {
        public int Create(Student item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "start");


            Student newStudent = item with { Id = DataSource.Config.NextStudentId };
            DataSource.Students.Add(newStudent);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "end");

            return newStudent.Id;
        }


        public void Delete(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "start");
            foreach (var student in DataSource.Students)
            {
                if (student?.Id == id)
                {
                    DataSource.Students.Remove(student);
                    LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "end");
                    return;
                }
            }
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, $"סטודנט עם מזהה {id} לא קיים.");
            throw new DalDoesNotExistException($"סטודנט עם מזהה {id} לא קיים.");
        }



        public Student? Read(int id)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "start");
           



            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, "end");
            return null;
        }





        public List<Student?> ReadAll(Func<Student, bool>? filter = null)
        {
            if (filter == null)
                return new List<Student?>(DataSource.Students);

            return DataSource.Students.Where(filter).ToList();
        }



        public void Update(Student item)
        {
            foreach (var student in DataSource.Students)
            {
                if (student?.Id == item.Id)
                {
                    DataSource.Students.Remove(student);
                    DataSource.Students.Add(item);
                    return;
                }
            }
            LogManager.WriteToLog(MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name, $"סטודנט עם מזהה {item.Id} לא קיים.");

            throw new DalDoesNotExistException($"סטודנט עם מזהה {item.Id} לא קיים.");
        }




    }
}
