using SSS.Common;
using SSS.Repo;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class PatrolsController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();

        [HttpPost]
        public ApiResponse SystemPatrols(int GuardId, int OrganizationId, int BranchId)
        {
            ApiResponse ar = new ApiResponse();
            #region logic for Patrols
            try

            {
                if (OrganizationId > 0 && BranchId > 0 && GuardId > 0)
                {
                    // Fetch patrol information for the specified guard
                    var patrolInfoList = _connection.GetPatrolWithGuardInfoList(BranchId, OrganizationId)
                                                    .Where(a => a.GuardID == GuardId)
                                                    .ToList();

                    if (patrolInfoList.Any())
                    {
                        ar.Content = patrolInfoList;
                        ar.IsSuccess = true;
                    }

                    else

                    {
                        ar.Message = "No patrol record found for the specified guard.";
                        ar.IsSuccess = false;
                    }
                }
                else
                {
                    ar.Message = "Invalid parameters provided.";
                    ar.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ar.Message = $"An error occurred: {ex.Message}";
                ar.IsSuccess = false;
            }
            #endregion
            return ar;
        }
    }

}
