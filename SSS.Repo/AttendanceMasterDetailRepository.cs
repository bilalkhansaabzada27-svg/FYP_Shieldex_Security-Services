using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using SSS.Repo.AdminDTO;
using System;
using SSS.Common.DTO;
using SSS.Repo.Model;

namespace SSS.Repo
{
    public class AttendanceMasterDetailRepository
    {
        private readonly string _attendanceConnection;

        public AttendanceMasterDetailRepository()
        {
            _attendanceConnection = ConfigurationManager.AppSettings["connectionString"].ToString();
        }

        public AttendanceDetailDTO AttendanceDetailGetById(long id)
        {
            using (IDbConnection db = new SqlConnection(_attendanceConnection))
            {
                string sql = @"SELECT * FROM AttendanceDetail WHERE AttendanceDetail_ID = @Id";
                return db.QueryFirstOrDefault<AttendanceDetailDTO>(sql, new { Id = id });
            }
        }

        public List<AttendanceDetailDTO> GetAttendanceDetailUpdateData(int organizationId, int branchId, int attMasterId)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { OrganizationID = organizationId, BranchID = branchId, AttendanceMasterID = attMasterId };

                return connection.Query<AttendanceDetailDTO>("usp_AttendanceDetailUpdateData", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public bool UpdateAttendanceDetail(AttendanceDetailDTO detail)
        {
            using (IDbConnection db = new SqlConnection(_attendanceConnection))
            {
                var parameters = new
                {
                    detail.AttendanceDetail_ID,
                    detail.AttendanceMaster_ID,
                    detail.AttendanceStatus_ID,
                    detail.AssignmentType_ID,
                    detail.Guards_ID,
                    detail.Clients_ID,
                    detail.Remarks,
                    detail.CashDaily,
                    detail.CashOT,
                    detail.RateDaily,
                    detail.RateOT,
                    detail.OTHours,
                    detail.WalkingGuard,
                    detail.ReplacedGuard_ID,
                    detail.ReplacedCashPaid,
                    detail.ReplacedCashPaidAgree,
                    detail.ReplacementRemarks,
                    detail.LocationIP,
                    detail.CheckInTime,
                    detail.CheckOutTime,
                    detail.HoursWorked,
                    detail.Latitude,
                    detail.Longitude
                };

                int rowsAffected = db.Execute("usp_UpdateAttendanceDetail", parameters, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
        }

        public List<AttendanceMasterDTO> GetAttendanceMastersAndDetails(int organizationId, int branchId, long userProfileId)
        {
            var param = new DynamicParameters();
            param.Add("@Organization_ID", organizationId, DbType.Int32);
            param.Add("@Branch_ID", branchId, DbType.Int32);
            param.Add("@UsersProfile_ID", userProfileId, DbType.Int64);

            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Open();
                var masterDictionary = new Dictionary<long, AttendanceMasterDTO>();

                var result = connection.Query<AttendanceMasterDTO, AttendanceDetailDTO, AttendanceMasterDTO>(
                    "usp_GetAttendanceMastersAndDetails",
                    (master, detail) =>
                    {
                        AttendanceMasterDTO masterEntry;

                        if (!masterDictionary.TryGetValue(master.AttendanceMaster_ID, out masterEntry))
                        {
                            masterEntry = master;
                            masterEntry.AttendanceDetails = new List<AttendanceDetailDTO>();
                            masterDictionary.Add(masterEntry.AttendanceMaster_ID, masterEntry);
                        }

                        // Ensure detail is not null (it could be due to LEFT JOIN)
                        if (detail != null && detail.AttendanceDetail_ID != 0)
                        {
                            masterEntry.AttendanceDetails.Add(detail);
                        }

                        return masterEntry;
                    },
                    param,
                    splitOn: "AttendanceDetail_ID",
                    commandType: CommandType.StoredProcedure);

                return new List<AttendanceMasterDTO>(masterDictionary.Values);
            }
        }

        public List<AttendanceMasterDTO> GetAttendanceDetailsForClients(int organizationId, int branchId, int clientId)
        {
            var param = new DynamicParameters();
            param.Add("@Organization_ID", organizationId, DbType.Int32);
            param.Add("@Branch_ID", branchId, DbType.Int32);
            param.Add("@Clients_ID", clientId, DbType.Int32);

            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Open();
                var masterDictionary = new Dictionary<long, AttendanceMasterDTO>();

                var result = connection.Query<AttendanceMasterDTO, AttendanceDetailDTO, AttendanceMasterDTO>(
                    "GetAttendanceDetailforClients",
                    (master, detail) =>
                    {
                        AttendanceMasterDTO masterEntry;

                        if (!masterDictionary.TryGetValue(master.AttendanceMaster_ID, out masterEntry))
                        {
                            masterEntry = master;
                            masterEntry.AttendanceDetails = new List<AttendanceDetailDTO>();
                            masterDictionary.Add(masterEntry.AttendanceMaster_ID, masterEntry);
                        }

                // Ensure detail is not null (it could be due to LEFT JOIN)
                if (detail != null && detail.AttendanceDetail_ID != 0)
                        {
                            masterEntry.AttendanceDetails.Add(detail);
                        }

                        return masterEntry;
                    },
                    param,
                    splitOn: "AttendanceDetail_ID",
                    commandType: CommandType.StoredProcedure);

                return new List<AttendanceMasterDTO>(masterDictionary.Values);
            }
        }

        //public AttendanceMasterDTO CheckAttendanceCheckInOut(int? Organization_ID, int? Branch_ID, long UsersProfileID, DateTime todayDate)
        //{
        //    using (IDbConnection connection = new SqlConnection(_attendanceConnection))
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@Organization_ID", Organization_ID, DbType.Int32);
        //        parameters.Add("@Branch_ID", Branch_ID, DbType.Int32);
        //        parameters.Add("@UsersProfile_ID", UsersProfileID, DbType.Int64);
        //        parameters.Add("@Date", todayDate, DbType.DateTime);

        //        var attendanceDict = new Dictionary<long, AttendanceMasterDTO>();

        //        var result = connection.Query<AttendanceMasterDTO, AttendanceDetailDTO, AttendanceMasterDTO>(
        //            "usp_CheckAttendanceStatus",
        //            (master, detail) =>
        //            {
        //                AttendanceMasterDTO masterEntry;

        //                if (!attendanceDict.TryGetValue(master.AttendanceMaster_ID, out masterEntry))
        //                {
        //                    masterEntry = master;
        //                    masterEntry.AttendanceDetails = new List<AttendanceDetailDTO>();
        //                    attendanceDict.Add(masterEntry.AttendanceMaster_ID, masterEntry);
        //                }

        //                masterEntry.AttendanceDetails.Add(detail);
        //                return masterEntry;
        //            },
        //            parameters,
        //            splitOn: "AttendanceDetail_ID",
        //            commandType: CommandType.StoredProcedure);

        //        // Assuming that there's only one unique AttendanceMaster for the given parameters
        //        return result.FirstOrDefault();
        //    }
        //}

        public List<AttendanceMasterDTO> CheckAttendanceCheckInOut(int? Organization_ID, int? Branch_ID, long UsersProfileID, DateTime todayDate)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Organization_ID", Organization_ID, DbType.Int32);
                parameters.Add("@Branch_ID", Branch_ID, DbType.Int32);
                parameters.Add("@UsersProfile_ID", UsersProfileID, DbType.Int64);
                parameters.Add("@Date", todayDate, DbType.DateTime);

                var attendanceDict = new Dictionary<long, AttendanceMasterDTO>();

                var result = connection.Query<AttendanceMasterDTO, AttendanceDetailDTO, AttendanceMasterDTO>(
                    "usp_CheckAttendanceStatus",
                    (master, detail) =>
                    {
                        AttendanceMasterDTO masterEntry;

                        if (!attendanceDict.TryGetValue(master.AttendanceMaster_ID, out masterEntry))
                        {
                            masterEntry = master;
                            masterEntry.AttendanceDetails = new List<AttendanceDetailDTO>();
                            attendanceDict.Add(masterEntry.AttendanceMaster_ID, masterEntry);
                        }

                        masterEntry.AttendanceDetails.Add(detail);
                        return masterEntry;
                    },
                    parameters,
                    splitOn: "AttendanceDetail_ID",
                    commandType: CommandType.StoredProcedure);

                // Assuming that there's only one unique AttendanceMaster for the given parameters
                //return result.FirstOrDefault();
                return new List<AttendanceMasterDTO>(attendanceDict.Values);
            }
        }

        public List<GuardScheduleDetail> GetGuardSchedulesByUsersProfileId(long usersProfileId, DateTime dateFrom, DateTime dateTo)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { UsersProfile_ID = usersProfileId, DateFrom = dateFrom, DateTo = dateTo };

                return connection.Query<GuardScheduleDetail>("usp_GuardScheduleDetailANDShiftByUsersProfileId", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public void InsertAttendanceCheckInAndCheckOutRecords2(AttendanceMasterDTO master, List<AttendanceDetailDTO> details)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@UsersProfile_ID", master.UsersProfile_ID, DbType.Int64);
                        parameters.Add("@ShiftType_ID", master.ShiftType_ID, DbType.Byte);
                        parameters.Add("@AttendanceDate", master.AttendanceDate, DbType.DateTime);
                        parameters.Add("@Remarks", master.Remarks, DbType.String);
                        parameters.Add("@Branch_ID", master.Branch_ID, DbType.Int32);
                        parameters.Add("@Organization_ID", master.Organization_ID, DbType.Int32);
                        parameters.Add("@CreatedDate", master.CreatedDate, DbType.DateTime);

                        var attendanceDetailsTable = new DataTable();
                        attendanceDetailsTable.Columns.Add("AttendanceStatus_ID", typeof(int));
                        attendanceDetailsTable.Columns.Add("AssignmentType_ID", typeof(int));
                        attendanceDetailsTable.Columns.Add("Guards_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("Clients_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("Remarks", typeof(string));
                        attendanceDetailsTable.Columns.Add("CashDaily", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("CashOT", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("RateDaily", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("RateOT", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("OTHours", typeof(int));
                        attendanceDetailsTable.Columns.Add("WalkingGuard", typeof(string));
                        attendanceDetailsTable.Columns.Add("ReplacedGuard_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("ReplacedCashPaid", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("ReplacedCashPaidAgree", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("ReplacementRemarks", typeof(string));
                        attendanceDetailsTable.Columns.Add("LocationIP", typeof(string));
                        attendanceDetailsTable.Columns.Add("CheckInTime", typeof(DateTime));
                        attendanceDetailsTable.Columns.Add("CheckOutTime", typeof(DateTime));
                        attendanceDetailsTable.Columns.Add("HoursWorked", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("Latitude", typeof(string));
                        attendanceDetailsTable.Columns.Add("Longitude", typeof(string));

                        foreach (var detail in details)
                        {
                            attendanceDetailsTable.Rows.Add(
                                detail.AttendanceStatus_ID,
                                detail.AssignmentType_ID,
                                detail.Guards_ID,
                                detail.Clients_ID,
                                detail.Remarks,
                                detail.CashDaily,
                                detail.CashOT,
                                detail.RateDaily,
                                detail.RateOT,
                                detail.OTHours,
                                detail.WalkingGuard,
                                detail.ReplacedGuard_ID,
                                detail.ReplacedCashPaid,
                                detail.ReplacedCashPaidAgree,
                                detail.ReplacementRemarks,
                                detail.LocationIP,
                                detail.CheckInTime,
                                detail.CheckOutTime,
                                detail.HoursWorked,
                                detail.Latitude,
                                detail.Longitude
                            );
                        }

                        parameters.Add("@AttendanceDetails", attendanceDetailsTable.AsTableValuedParameter("AttendanceDetailType"));

                        connection.Execute("usp_CheckInCheckOutTimeAndHoursWorked", parameters, transaction: transaction, commandType: CommandType.StoredProcedure);

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void InsertAttendanceCheckInOutRecords(AttendanceMasterDTO master, List<AttendanceDetailDTO> details)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@UsersProfile_ID", master.UsersProfile_ID, DbType.Int64);
                        parameters.Add("@ShiftType_ID", master.ShiftType_ID, DbType.Byte);
                        parameters.Add("@AttendanceDate", master.AttendanceDate, DbType.DateTime);
                        parameters.Add("@Remarks", master.Remarks, DbType.String);
                        parameters.Add("@Branch_ID", master.Branch_ID, DbType.Int32);
                        parameters.Add("@Organization_ID", master.Organization_ID, DbType.Int32);
                        parameters.Add("@CreatedDate", master.CreatedDate, DbType.DateTime);

                        var attendanceDetailsTable = new DataTable();
                        attendanceDetailsTable.Columns.Add("AttendanceStatus_ID", typeof(int));
                        attendanceDetailsTable.Columns.Add("AssignmentType_ID", typeof(int));
                        attendanceDetailsTable.Columns.Add("Guards_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("Clients_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("Remarks", typeof(string));
                        attendanceDetailsTable.Columns.Add("CashDaily", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("CashOT", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("RateDaily", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("RateOT", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("OTHours", typeof(int));
                        attendanceDetailsTable.Columns.Add("WalkingGuard", typeof(string));
                        attendanceDetailsTable.Columns.Add("ReplacedGuard_ID", typeof(long));
                        attendanceDetailsTable.Columns.Add("ReplacedCashPaid", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("ReplacedCashPaidAgree", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("ReplacementRemarks", typeof(string));
                        attendanceDetailsTable.Columns.Add("LocationIP", typeof(string));
                        attendanceDetailsTable.Columns.Add("CheckInTime", typeof(DateTime));
                        attendanceDetailsTable.Columns.Add("CheckOutTime", typeof(DateTime));
                        attendanceDetailsTable.Columns.Add("HoursWorked", typeof(decimal));
                        attendanceDetailsTable.Columns.Add("Latitude", typeof(string));
                        attendanceDetailsTable.Columns.Add("Longitude", typeof(string));

                        foreach (var detail in details)
                        {
                            attendanceDetailsTable.Rows.Add(
                                detail.AttendanceStatus_ID,
                                detail.AssignmentType_ID,
                                detail.Guards_ID,
                                detail.Clients_ID,
                                detail.Remarks,
                                detail.CashDaily,
                                detail.CashOT,
                                detail.RateDaily,
                                detail.RateOT,
                                detail.OTHours,
                                detail.WalkingGuard,
                                detail.ReplacedGuard_ID,
                                detail.ReplacedCashPaid,
                                detail.ReplacedCashPaidAgree,
                                detail.ReplacementRemarks,
                                detail.LocationIP,
                                detail.CheckInTime,
                                detail.CheckOutTime,
                                detail.HoursWorked,
                                detail.Latitude,
                                detail.Longitude
                            );
                        }

                        parameters.Add("@AttendanceDetails", attendanceDetailsTable.AsTableValuedParameter("AttendanceDetailType"));

                        connection.Execute("usp_InsertAttendanceRecords", parameters, transaction: transaction, commandType: CommandType.StoredProcedure);

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateAttendanceCheckout(int? organizationId, int? branchId, long userProfileId, DateTime checkOutDateTime)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UsersProfile_ID", userProfileId, DbType.Int64);
                parameters.Add("@Branch_ID", branchId, DbType.Int32);
                parameters.Add("@Organization_ID", organizationId, DbType.Int32);
                parameters.Add("@CheckOutDateTime", checkOutDateTime, DbType.DateTime);

                connection.Open();
                var affectedRows = connection.Execute("usp_UpdateCheckOutTimeAndHoursWorked", parameters, commandType: CommandType.StoredProcedure);

                if (affectedRows == 0)
                {
                    throw new Exception("No attendance records were updated.");
                }
            }
        }

        //public void UpdateAttendanceCheckout(int? Organization_ID, int? Branch_ID, long UsersProfileID, DateTime todayDate)
        //{
        //    using (IDbConnection connection = new SqlConnection(_attendanceConnection))
        //    {
        //        var parameters = new
        //        {
        //            UsersProfile_ID = UsersProfileID,
        //            Branch_ID = Branch_ID,
        //            Organization_ID = Organization_ID,
        //            CheckOutDateTime = todayDate
        //        };

        //        connection.Execute("usp_UpdateCheckOutTimeAndHoursWorked", parameters, commandType: CommandType.StoredProcedure);
        //    }
        //}

        public void AutoCheckoutGuardsByShiftEnd(DateTime currentDateTime)
        {
            using (IDbConnection db = new SqlConnection(_attendanceConnection))
            {
                // Call the stored procedure using Dapper
                db.Execute("AutoCheckoutGuardsByShiftEnd", new { CurrentDateTime = currentDateTime }, commandType: CommandType.StoredProcedure);
            }
        }

        public ShiftTypeDTO GetShiftById(long id)
        {
            using (IDbConnection db = new SqlConnection(_attendanceConnection))
            {
                string sql = @"SELECT * FROM ShiftType WHERE ShiftType_ID = @Id";
                return db.QueryFirstOrDefault<ShiftTypeDTO>(sql, new { Id = id });
            }
        }

        public GuardLeaveDTO GetGuardsLeaveById(long id)
        {
            using (IDbConnection db = new SqlConnection(_attendanceConnection))
            {
                string sql = @"SELECT * FROM GuardsLeave WHERE GuardsLeave_ID = @Id";
                return db.QueryFirstOrDefault<GuardLeaveDTO>(sql, new { Id = id });
            }
        }

        public List<GuardsLeaveBalanceDTO> GetGuardLeaveBalances(int organizationId, int branchId)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { Organization_ID = organizationId, Branch_ID = branchId };

                return connection.Query<GuardsLeaveBalanceDTO>("GetGuardLeaveBalances", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public GuardLeaveBalanceDTO GetLeaveBalanceById(int id)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                return connection.QueryFirstOrDefault<GuardLeaveBalanceDTO>("SELECT * FROM GuardLeaveBalance WHERE LeaveBalance_ID = @Id", new { Id = id });
            }
        }

        public void InsertLeaveBalance(GuardLeaveBalanceDTO guardLeaveBalance)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Execute(@"INSERT INTO GuardLeaveBalance (Guard_ID, CreatedBy_UserID, CreatedDateTime, AnnualLeaveBalance, SickLeaveBalance, FuneralLeaveBalance)
                                 VALUES (@Guard_ID, @CreatedBy_UserID, @CreatedDateTime, @AnnualLeaveBalance, @SickLeaveBalance, @FuneralLeaveBalance)",
                                     guardLeaveBalance);
            }
        }

        public void UpdateLeaveBalance(GuardLeaveBalanceDTO guardLeaveBalance)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Execute(@"UPDATE GuardLeaveBalance
                                 SET Guard_ID = @Guard_ID, 
                                     CreatedBy_UserID = @CreatedBy_UserID, 
                                     CreatedDateTime = @CreatedDateTime, 
                                     AnnualLeaveBalance = @AnnualLeaveBalance, 
                                     SickLeaveBalance = @SickLeaveBalance, 
                                     FuneralLeaveBalance = @FuneralLeaveBalance
                                 WHERE LeaveBalance_ID = @LeaveBalance_ID",
                                     guardLeaveBalance);
            }
        }

        public List<ShiftTypeDTO> GetGuardShifts()
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                return connection.Query<ShiftTypeDTO>("GetAllShiftTypes", commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public void InsertGuardShift(ShiftTypeDTO shiftType)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Query<byte>("dbo.InsertShiftType", new
                {
                    shiftType.Title,
                    shiftType.ShiftStartTime,
                    shiftType.ShiftEndTime
                }, commandType: CommandType.StoredProcedure);
            }
        }

        public void UpdateGuardShift(ShiftTypeDTO shiftType)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                connection.Execute("dbo.UpdateShiftType", new
                {
                    shiftType.ShiftType_ID,
                    shiftType.Title,
                    shiftType.ShiftStartTime,
                    shiftType.ShiftEndTime
                }, commandType: CommandType.StoredProcedure);
            }
        }

        public List<GuardsLeaveBalanceDTO> GetGuardLeaveBalancesById(int LoginUserID)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { UsersProfile_ID = LoginUserID };

                return connection.Query<GuardsLeaveBalanceDTO>("GetGuardLeaveBalancesById", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public GuardLeaveDTO GetGuardByUsersProfileId(long id)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                return connection.QueryFirstOrDefault<GuardLeaveDTO>("SELECT G.Guards_ID, G.GuardsType_ID, G.GuardsStatus_ID, G.GuardName, G.GuardCode, G.Branch_ID, G.Organization_ID, G.UsersProfile_ID, GL.LeaveBalance_ID, GL.AnnualLeaveBalance, GL.SickLeaveBalance, GL.FuneralLeaveBalance FROM Guards G, GuardLeaveBalance GL WHERE G.Guards_ID = GL.Guard_ID AND G.Guards_ID = @Id", new { Id = id });
            }
        }

        public List<GuardLeaveDTO> GetGuardBookedLeaves(int OrganizationID, int BranchID, long loginUserId)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { OrganizationID = OrganizationID, BranchID = BranchID, UsersProfileId = loginUserId };

                return connection.Query<GuardLeaveDTO>("GetGuardBookedLeaves", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public List<LeaveTypeDTO> GetLeaveTypes()
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                //return connection.QueryFirstOrDefault<GuardLeaveDTO>("SELECT * FROM leave_Types");
                return connection.Query<LeaveTypeDTO>("SELECT * FROM leave_Types", commandType: CommandType.Text).AsList();
            }
        }

        public List<GuardDropDTO> GetGuardDropList(int OrganizationID, int BranchID)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                //return connection.Query<GuardDropDTO>("SELECT Guards_ID, GuardName FROM Guards where Organization_ID = @OrgId AND Branch_ID = @BranchID", new { OrgId = OrganizationID, BranchID = BranchID }, commandType: CommandType.Text).AsList();
                return connection.Query<GuardDropDTO>("SELECT g.Guards_ID, g.GuardName  FROM Guards  g inner join UsersProfile up on up.UsersProfile_ID=g.UsersProfile_ID   where  up.Branch_ID = @BranchID", new { OrgId = OrganizationID, BranchID = BranchID }, commandType: CommandType.Text).AsList();
            }
        }

        public void UpdateGuardLeaveBalance(long guardId, string leaveType, int newBalance)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Guard_ID", guardId, DbType.Int32);
                parameters.Add("@LeaveType", leaveType, DbType.String);
                parameters.Add("@NewBalance", newBalance, DbType.Int32);

                connection.Execute("UpdateGuardLeaveBalance", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public List<ScheduleDetailGuardAndClientDTO> GetScheduleDetailGuardAndClient2( long GuardId)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { Guards_ID = GuardId }; //GuardId  

                return connection.Query<ScheduleDetailGuardAndClientDTO>("ScheduleDetailGuardAndClientByGuard2", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public List<ScheduleDetailGuardAndClientDTO> GetScheduleDetailGuardAndClient(int OrganizationID, int BranchID, long GuardId, long UserId, int UserTypeId)
        {
            using (IDbConnection connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new { OrgId = OrganizationID, BranchId = BranchID, GuardId = GuardId, UserProfileId = UserId, GuardTypeId = UserTypeId }; //GuardId  

                return connection.Query<ScheduleDetailGuardAndClientDTO>("ScheduleDetailGuardAndClientByGuard", parameters, commandType: CommandType.StoredProcedure).AsList();
            }
        }

        public long InsertGuardsLeave(GuardLeaveDTO model)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Branch_ID", model.Branch_ID);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedDate", model.CreatedDate);
                parameters.Add("@Guards_ID", model.Guards_ID);
                parameters.Add("@FromDate", Convert.ToDateTime(model.FromDate));
                parameters.Add("@ToDate", Convert.ToDateTime(model.ToDate));
                parameters.Add("@ReasonOfLeave", model.ReasonOfLeave);
                parameters.Add("@Organization_ID", model.Organization_ID);
                parameters.Add("@ShiftType_ID", model.ShiftType_ID);
                parameters.Add("@ClinetID", model.ClinetID);
                parameters.Add("@leave_type_id", model.leave_type_id);

                var newId = connection.QuerySingle<long>(
                    "InsertGuardsLeave",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return newId;
            }
        }

        public void UpdateGuardsLeave(GuardLeaveDTO model)
        {
            using (var connection = new SqlConnection(_attendanceConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@GuardsLeave_ID", model.GuardsLeave_ID);
                parameters.Add("@Guards_ID", model.Guards_ID);
                parameters.Add("@FromDate", Convert.ToDateTime(model.FromDate));
                parameters.Add("@ToDate", Convert.ToDateTime(model.ToDate));
                parameters.Add("@ReasonOfLeave", model.ReasonOfLeave);
                parameters.Add("@CreatedBy", model.CreatedBy);
                parameters.Add("@CreatedDate", model.CreatedDate);
                parameters.Add("@Organization_ID", model.Organization_ID);
                parameters.Add("@Branch_ID", model.Branch_ID);
                parameters.Add("@ShiftType_ID", model.ShiftType_ID);
                parameters.Add("@ClinetID", model.ClinetID);
                parameters.Add("@leave_type_id", model.leave_type_id);

                connection.Execute(
                    "UpdateGuardsLeave",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
        }



    }
}
