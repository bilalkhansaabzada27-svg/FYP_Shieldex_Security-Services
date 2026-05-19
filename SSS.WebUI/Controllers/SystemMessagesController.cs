using Microsoft.Ajax.Utilities;
using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using static SSS.WebUI.Controllers.LoginController;

namespace SSS.WebUI.Controllers
{
    public class SystemMessagesController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();

      

        [HttpGet]
        public ApiResponse MyMessages(int GuardId)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic for Sending Messages
                var d = _connection.GetMySystemAlerts(GuardId);
               ar.Content = d;
                ar.IsSuccess=true;
                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
            }

            return ar;
        }
        [HttpPost]
        public ApiResponse SystemSendMessages([FromBody] AlertRequest request)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic for Sending Messages

                if (string.IsNullOrWhiteSpace(request.alertMessage))

                {
                    ar.Message = "Alert message cannot be empty.";
                    return ar;
                }

                
        

                // Fetch only 2 Shift Supervisors and 3 Field Supervisors
                var relevantGuardTypes = new[] { 2, 3 };
                var guards = _connection.GetAllGuards()
                    .Where(a => a.Organization_ID == request.organizationId
                                && a.Branch_ID == request.branchId
                                && relevantGuardTypes.Contains(a.GuardsType_ID));

                if (guards.Any()) 

                {
                    foreach (var guard in guards)
                    {
                        GetSystemAlerts newAlert = new GetSystemAlerts
                        {
                            AlertDateTime = DateTime.Now,
                            BranchID = request.branchId,
                            OrganizationID = request.organizationId,
                            CreatedByUserId = request.loginUserId,
                            GuardID = guard.Guards_ID,
                            GuardsType_ID = guard.GuardsType_ID,
                            AlertMessage = request.alertMessage,
                            AlertType="High Alert"
                        };
                        _connection.InsertSystemAlerts(newAlert);
                    }
                }
                
                ar.IsSuccess=true;
                ar.Message = "Message(s) sent successfully.";
                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
            }

            return ar;
        }

        [HttpPost]
        public ApiResponse Sendnow([FromBody] HelpRequest request)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic for Sending Messages

             



                // Fetch only 2 Shift Supervisors and 3 Field Supervisors
                //var relevantGuardTypes = new[] { 2, 3 };
                var relevantGuardTypes = new[] {1, 2, 3,4,5,6 };
                var guards = _connection.GetAllGuards()
                    .Where(a => a.Organization_ID == request.organizationId
                                && a.Branch_ID == request.branchId
                                && relevantGuardTypes.Contains(a.GuardsType_ID));

                if (guards.Any())

                {
                    foreach (var guard in guards)
                    {
                        GetSystemAlerts newAlert = new GetSystemAlerts
                        {
                            AlertDateTime = DateTime.Now,
                            BranchID = request.branchId,
                            OrganizationID = request.organizationId,
                            CreatedByUserId = request.loginUserId,
                            GuardID = guard.Guards_ID,
                            GuardsType_ID = guard.GuardsType_ID,
                            AlertMessage ="I am in trouble on this address "+ request.adresss +"Latitude: "+ request.lati + request.longi,
                            AlertType = "Help"
                        };
                        _connection.InsertSystemAlerts(newAlert);
                    }
                }

                ar.IsSuccess = true;
                ar.Message = "Message(s) sent successfully.";
                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
            }

            return ar;
        }
    }

    public class AlertRequest
    {
        public int organizationId { get; set; }
        public int branchId { get; set; }
        public int loginUserId { get; set; }
        public string alertMessage { get; set; }

    }
}