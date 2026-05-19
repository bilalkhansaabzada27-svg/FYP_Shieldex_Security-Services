using Dapper;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo
{
    public class ShiftProofRepository
    {
        
    private readonly IDbConnection _dbConnection;

        public ShiftProofRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        // **Create**
       
    }

   
}
