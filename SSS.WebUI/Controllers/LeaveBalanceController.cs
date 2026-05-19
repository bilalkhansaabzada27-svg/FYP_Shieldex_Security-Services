using SSS.Common;
using SSS.Repo;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class LeaveBalanceController : ApiController
    {
      
        private readonly MyRepository _connection = new MyRepository();
        //private readonly GuardsRepository _guardsRepo = new GuardsRepository();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        [HttpGet]
        public ApiResponse SystemLeaveBalance(int GuardId)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic

                if (GuardId > 0)
                {
                   
                    var leaveBalances = _GuardsRepo.GetGuardLeaveBalancesById(GuardId);

                    if (leaveBalances != null && leaveBalances.Any())

                    {
                        ar.Content = leaveBalances;
                        ar.Message = "Leave balances retrieved successfully.";
                     
                    }

                    else
                    {
                        ar.Message = "No leave balances found for the given Guard ID.";
                       
                    }
                }
                else
                {
                    ar.Message = "Invalid Guard ID provided.";
                  
                }

                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
               
            }

            return ar;
        }

        [HttpGet]
        public ApiResponse MyLeaves(int OrganizationID, int BranchID, long loginUserId)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic

                if (loginUserId > 0)
                {

                    var leaveBalances = _GuardsRepo.GetGuardBookedLeaves(OrganizationID,BranchID,loginUserId);

                    if (leaveBalances != null && leaveBalances.Any())

                    {
                        ar.Content = leaveBalances;
                        ar.Message = "Leave balances retrieved successfully.";
                        ar.IsSuccess = true;

                    }

                    else
                    {
                        ar.Message = "No record to display.";

                    }
                }
                else
                {
                    ar.Message = "Invalid Guard ID provided.";

                }

                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";

            }

            return ar;
        }


        [HttpGet]
        public ApiResponse LeaveTypes()
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic           

                    var GetLeaveTypes = _GuardsRepo.GetLeaveTypes();

                    if (GetLeaveTypes != null && GetLeaveTypes.Any())
                    {
                        ar.Content = GetLeaveTypes;                      
                        ar.IsSuccess = true;
                    }
                    else
                    {
                        ar.Message = "No record to display.";
                    }
                
               

                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";

            }

            return ar;
        }

    }
}
