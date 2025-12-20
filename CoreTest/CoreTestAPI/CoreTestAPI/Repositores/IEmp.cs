using CoreTestAPI.Model;
namespace CoreTestAPI.Repositores
{
           public interface IEmp
        {
            Task<IEnumerable<Employees>> Get()
            {
                throw new NotImplementedException();
            }
            Task<Employees> Find(int id)
            {
                throw new NotImplementedException();
            }
            Task<Employees> Add(Employees model)
            {

                throw new NotImplementedException();

            }
            Task<Employees> Update(Employees model, int id)
            {

                throw new NotImplementedException();
            }
            Task<int> Remove(int id)
            {
                throw new NotImplementedException();
            }
        }
    }

