using Dapper;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Repo
{
    public class UserProfileRepository
    {
        private readonly string _attendanceConnection;

        public UserProfileRepository()
        {
            _attendanceConnection = ConfigurationManager.AppSettings["connectionString"].ToString();
        }


        public UserProfile ValidateGuardByUserProfileId(long userprofileid)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@userprofileid", userprofileid);
               

                // Use QueryFirstOrDefault instead of QueryFirstOrDefaultAsync
                var result = connection.QueryFirstOrDefault<UserProfile>(
                    "ValidateGuardByUserProfileId",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                return result;
            }
        }

        public UserProfile ValidateUserProfile(string email, string password)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@email", email);
                parameters.Add("@password", password);

                // Use QueryFirstOrDefault instead of QueryFirstOrDefaultAsync
                var result = connection.QueryFirstOrDefault<UserProfile>(
                    "UserProfileValidate",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                return result;
            }
        }

    }
}
