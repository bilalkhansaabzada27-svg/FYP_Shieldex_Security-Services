using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class HelpMeController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();



      

        [HttpPost]
        public ApiResponse Sendnow([FromBody] HelpRequest request)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic for Sending Messages





                // Fetch only 2 Shift Supervisors and 3 Field Supervisors
                //var relevantGuardTypes = new[] { 2, 3 };
                var relevantGuardTypes = new[] { 1, 2, 3, 4, 5, 6 };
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
                            AlertMessage = "I am in trouble on this address " + request.adresss + "Latitude: " + request.lati + request.longi,
                            AlertType = "Help"
                        };
                        _connection.InsertSystemAlerts(newAlert);
                    }
                }

                ar.IsSuccess = true;
                ar.Message = "Help Notification(s) sent successfully.";
                #endregion
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
            }

            return ar;
        }
    }

    public class HelpRequest
    {
        public long lati { get; set; }
        public long longi { get; set; }

        public int organizationId { get; set; }
        public int branchId { get; set; }
        public int loginUserId { get; set; }
        public string adresss { get; set; }


    }
   
    
}

