using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using SSS.Repo.AdminDTO;

namespace SSS.Repo
{
    public class SalaryRepository
    {
        private readonly string _salaryConnection;
        public SalaryRepository()
        {
            _salaryConnection = ConfigurationManager.AppSettings["connectionString"].ToString();
        }

        public Int32 InsertSalaryHead(SalaryHeadDto salaryHead)
        {
            using (IDbConnection db = new SqlConnection(_salaryConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SalaryMonth", salaryHead.SalaryMonth, DbType.String);
                parameters.Add("@SalaryYear", salaryHead.SalaryYear, DbType.Int32);
                parameters.Add("@CreatedDate", salaryHead.CreatedDate, DbType.DateTime);
                parameters.Add("@CreatedBy", salaryHead.CreatedBy, DbType.Int64);
                parameters.Add("@Organization_ID", salaryHead.OrganizationId, DbType.Int32);
                parameters.Add("@Branch_ID", salaryHead.BranchId, DbType.Int32);
                parameters.Add("@SalaryDateFrom", salaryHead.SalaryDateFrom, DbType.DateTime);
                parameters.Add("@SalaryDateTo", salaryHead.SalaryDateTo, DbType.DateTime);
                parameters.Add("@NewSalaryHeadId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                db.Execute("InsertSalaryHead", parameters, commandType: CommandType.StoredProcedure);

                Int32 newSalaryHeadId = parameters.Get<Int32>("@NewSalaryHeadId");
                return newSalaryHeadId;
            }
        }

        public int GetGuardShiftCount(DateTime fromDate, DateTime toDate, long guardId)
        {
            using (IDbConnection connection = new SqlConnection(_salaryConnection))
            {
                return connection.Query<int>("SELECT COUNT(ShiftTypeId) FROM ScheduleDetail where Cast(CreatedDate AS Date) >= CAST(@fromDate AS Date) AND Cast(CreatedDate AS Date) <= CAST(@toDate AS Date) AND GuardId = @guardId", new { fromDate = fromDate, toDate = toDate, guardId = guardId }, commandType: CommandType.Text).FirstOrDefault();
            }
        }

        public List<GuardsPayInfo> GetGuardsListWithPayInfo(int OrganizationID, int BranchID)
        {
            using (IDbConnection connection = new SqlConnection(_salaryConnection))
            {
                var parameters = new { OrganizationID = OrganizationID, BranchID = BranchID };

                return connection.Query<GuardsPayInfo>("GuardsListWithPayInfo", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public List<SalaryListDatewise> GetSalaryListDatewise(int OrganizationID, int BranchID)
        {
            using (IDbConnection connection = new SqlConnection(_salaryConnection))
            {
                var parameters = new { OrganizationID = OrganizationID, BranchID = BranchID };

                return connection.Query<SalaryListDatewise>("SalaryListDatewise", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public SalaryPrintDatewise GetSalaryPrintDatewise(int id, int OrganizationID, int BranchID)
        {
            using (IDbConnection connection = new SqlConnection(_salaryConnection))
            {
                var parameters = new { SalaryDetailID = id, OrganizationID = OrganizationID, BranchID = BranchID };
                return connection.Query<SalaryPrintDatewise>("SalaryPrintDatewise", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
        }
    }
}
