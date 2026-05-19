using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Dapper;
using SSS.Repo.Model;
using System.Data.Common;
using SSS.Repo.AdminDTO;

namespace SSS.Repo
{
    public class AdminRepository:IDisposable
    {
        IDbConnection _connection;

    public AdminRepository(IDbConnection connection)
    {
        _connection = connection;
        if (_connection.State != ConnectionState.Open)
            _connection.Open();
    }
    public AdminRepository(string ConnectionString) : this(new SqlConnection(ConnectionString)) { }

    public AdminRepository() : this(ConfigurationManager.AppSettings["connectionString"]) { }


        public void UpdateScheduleMaster(ScheduleMaster scheduleMaster)
        {
          
                var parameters = new DynamicParameters();
                parameters.Add("@ScheduleMasterId", scheduleMaster.ScheduleMasterId);
                parameters.Add("@ClientId", scheduleMaster.ClientId);
                parameters.Add("@BranchID", scheduleMaster.BranchID);
                parameters.Add("@OrganizationID", scheduleMaster.OrganizationID);
                parameters.Add("@DateFrom", scheduleMaster.DateFrom);
                parameters.Add("@DateTo", scheduleMaster.DateTo);
                parameters.Add("@ShiftsTypeId", scheduleMaster.ShiftsTypeId);
                parameters.Add("@Remarks", scheduleMaster.Remarks);
                parameters.Add("@ClientsLocationId", scheduleMaster.ClientsLocationId);

                _connection.Execute("UpdateScheduleMaster", parameters, commandType: CommandType.StoredProcedure);
            
        }

        public ScheduleMaster GetScheduleMasterById(long scheduleMasterId)
        {
           
                var parameters = new DynamicParameters();
                parameters.Add("@ScheduleMasterId", scheduleMasterId);

                return _connection.QueryFirstOrDefault<ScheduleMaster>("GetScheduleMasterById", parameters, commandType: CommandType.StoredProcedure);
            
        }
        public long InsertScheduleMaster(ScheduleMaster scheduleMaster)
        {
            
                var parameters = new DynamicParameters();
                parameters.Add("@ClientId", scheduleMaster.ClientId);
                parameters.Add("@BranchID", scheduleMaster.BranchID);
                parameters.Add("@OrganizationID", scheduleMaster.OrganizationID);
                parameters.Add("@DateFrom", scheduleMaster.DateFrom);
                parameters.Add("@DateTo", scheduleMaster.DateTo);
                parameters.Add("@ShiftsTypeId", scheduleMaster.ShiftsTypeId);
                parameters.Add("@Remarks", scheduleMaster.Remarks);
                parameters.Add("@CreatedDate", scheduleMaster.CreatedDate);
                parameters.Add("@CreatedBy", scheduleMaster.CreatedBy);
                parameters.Add("@ClientsLocationId", scheduleMaster.ClientsLocationId);

                return _connection.ExecuteScalar<long>("InsertScheduleMaster", parameters, commandType: CommandType.StoredProcedure);
            
        }
        public ValidateGuardAttendanceLocationDTO ValidateGuardAttendanceLocation(int GuardId)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@GuardId", GuardId, DbType.Int32);
          

            var result = _connection.QueryFirstOrDefault<ValidateGuardAttendanceLocationDTO>(
                "ValidateGuardAttendanceLocation",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }













        public void Dispose()
    {
        if (_connection != null)
        {
            if (_connection.State != ConnectionState.Closed)
                _connection.Close();
            _connection.Dispose();
        }
    }

}
}
