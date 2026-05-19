using Dapper;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo
{
    public class ServiceImageRepository
    {
        IDbConnection _connection;

        public ServiceImageRepository(IDbConnection connection)
        {
            _connection = connection;
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
        }
        
    }
}
