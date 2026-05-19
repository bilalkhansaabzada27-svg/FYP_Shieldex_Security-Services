using SSS.Common;
using SSS.Repo.Model;
using SSS.Repo;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class GuardStockAssignedController : ApiController
    {
        private readonly MyRepository _connection = new MyRepository();
        [HttpGet]
        public ApiResponse MyAssignendItems(int GuardId)
        {
            ApiResponse ar = new ApiResponse();

            try
            {
                #region API Logic for getting assigned items by GaurdID
                var d = _connection.StockAssignmentListForGuard(GuardId);
                ar.Content = d;
                ar.IsSuccess = true;
                ar.Message = "My Assigned Items Fetched Successfully!";
                #endregion
            }
            catch (Exception ex)
            {
                ar.IsSuccess = false;
                ar.Message = $"An error occurred: {ex.Message}";
                ar.Content = null;
            }

            return ar;
        }
    }
}
