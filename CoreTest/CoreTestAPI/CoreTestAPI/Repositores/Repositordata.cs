using CoreTestAPI.Model;
using CoreTestAPI.DBContexts;
using Dapper;
using System.Data;

namespace CoreTestAPI.Repositores
{
    public class Repositordata : IEmp
    {
        private readonly DBAccess _dBAccess;

        public Repositordata(DBAccess dBAccess)
        {
            _dBAccess = dBAccess;
        }
              
        //public async Task<IEnumerable<Employees>> Get(Employees model, int empid)
        //{
        //    var query = $@"select id,name,phone,dob from emp";

        //    using var con = _dBAccess.CreateConnection();
        //    return await con.QueryAsync<Employees>(query);
        //}

        public async Task<Employees> Find(int id)
        {
            var sql = $@"Select id,name,phone from emp where id=@id";
            using var con = _dBAccess.CreateConnection();
            var parametrs = new DynamicParameters();
            parametrs.Add("@id", id);
            return await con.QueryFirstOrDefaultAsync<Employees>(sql, parametrs);
        }

    }
}

