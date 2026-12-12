using DalFacade.DO;
using DalFacade.DalApi;
using Tools;
using System.Reflection;

namespace Dal
{
    internal class TestImplementation : ITest
    {

        public int Create(Test item)
        {
            Test newTest = item with { Id = DataSource.Config.NextTestId };
            DataSource.Tests.Add(newTest);
            return newTest.Id;
        }

        public void Delete(int id)
        {
            var existing = Read(id);
            if (existing == null)
                throw new DalDoesNotExistException($"מבחן עם מזהה {id} לא קיים.");

            DataSource.Tests.Remove(existing);
        }


        public Test? Read(int id)
        {
            foreach (var test in DataSource.Tests)
            {
                if (test?.Id == id)
                {
                    return test;
                }
            }
            return null;

        }

        public List<Test?> ReadAll(Func<Test, bool>? filter = null)
        {
            if (filter == null)
                return new List<Test?>(DataSource.Tests);

            return DataSource.Tests.Where(filter).ToList();
        }




        public void Update(Test item)
        {
            var existing = Read(item.Id);
            if (existing == null)
                throw new DalDoesNotExistException($"מבחן עם מזהה {item.Id} לא קיים.");



            DataSource.Tests.Remove(existing);
            DataSource.Tests.Add(item);



        }
    }
}