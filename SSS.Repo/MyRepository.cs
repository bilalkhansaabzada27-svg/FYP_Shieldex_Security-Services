using Dapper;
using SSS.Common.DTO;
using SSS.Repo.AdminDTO;
using SSS.Repo.Model;
using SSS.Repo.Model.Billing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace SSS.Repo
{
    public class MyRepository : IDisposable
    {
        IDbConnection _connection;

        public MyRepository(IDbConnection connection)
        {
            _connection = connection;
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
        }
        public MyRepository(string ConnectionString) : this(new SqlConnection(ConnectionString)) { }

        public MyRepository() : this(ConfigurationManager.AppSettings["connectionString"]) { }

        public void Dispose()
        {
            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Closed)
                    _connection.Close();
                _connection.Dispose();
            }
        }

        public IEnumerable<ClientContract> GetClientContractsForBilling(int organizationId, int branchId, DateTime startDate, DateTime endDate)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationID", organizationId, DbType.Int32);
            parameters.Add("@BranchID", branchId, DbType.Int32);
            parameters.Add("@StartDate", startDate, DbType.DateTime);
            parameters.Add("@EndDate", endDate, DbType.DateTime);

            return _connection.Query<ClientContract>(
                "ClientContratListForBilling",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

        }

        public IEnumerable<UserDetails> GetAllUserLoggedInLoggs()
        {

            var query = "SELECT * FROM UserLoggedInLogg order by 1 desc";
            return _connection.Query<UserDetails>(query);

        }
        public void InsertUserDetails(UserDetails userLoggedInLogg)
        {

            var query = @"
                INSERT INTO UserLoggedInLogg (Email, IPAddress, MachineName, BrowserName, Latitude, Longitude, Branch_ID, Organization_ID, LogginUserID) 
                VALUES (@Email, @IPAddress, @MachineName, @BrowserName, @Latitude, @Longitude, @Branch_ID, @Organization_ID, @LogginUserID)";

            _connection.Execute(query, userLoggedInLogg);

        }
        //public void InsertUserDetails(UserDetails userDetails)
        //{

        //        var query = "INSERT INTO UserDetails (Email, IPAddress, MachineName, BrowserName, Latitude, Longitude,Branch_ID,Organization_ID) VALUES (@Email, @IPAddress, @MachineName, @BrowserName, @Latitude, @Longitude,@Branch_ID,@Organization_ID)";
        //    _connection.Execute(query, userDetails);

        //}

        #region  billing head

        public IEnumerable<BillingDetailViewModel> GetBillingDetailsByClientAndBillingHead(long clientId, long billingHeadId)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Client_ID", clientId);
            parameters.Add("@BillingHead_ID", billingHeadId);

            return _connection.Query<BillingDetailViewModel>("spGetBillingDetailsByClientAndBillingHead", parameters, commandType: CommandType.StoredProcedure);

        }
        public long AddBillingHead(BillingHead billingHead)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@BillingMonth", billingHead.BillingMonth);
            parameters.Add("@BillingYear", billingHead.BillingYear);
            parameters.Add("@DueDate", billingHead.DueDate);
            parameters.Add("@CreatedDate", billingHead.CreatedDate);
            parameters.Add("@CreatedBy", billingHead.CreatedBy);
            parameters.Add("@Organization_ID", billingHead.Organization_ID);
            parameters.Add("@Branch_ID", billingHead.Branch_ID);
            parameters.Add("@BillFromDate", billingHead.BillFromDate);
            parameters.Add("@BillToDate", billingHead.BillToDate);

            return _connection.QuerySingle<long>("spAddBillingHead", parameters, commandType: CommandType.StoredProcedure);

        }

        public long AddBillingDetail(BillingDetail billingDetail)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@BillingHead_ID", billingDetail.BillingHead_ID);
            parameters.Add("@Client_ID", billingDetail.Client_ID);
            parameters.Add("@NetTotal", billingDetail.NetTotal);
            parameters.Add("@GrandTotalWithTax", billingDetail.GrandTotalWithTax);
            parameters.Add("@GST", billingDetail.GST);
            parameters.Add("@WithHoldTax", billingDetail.WithHoldTax);

            parameters.Add("@FederalTax", billingDetail.FederalTax);
            parameters.Add("@StateTax", billingDetail.StateTax);
            parameters.Add("@CityTax", billingDetail.CityTax);

            parameters.Add("@TaxType", billingDetail.TaxType);
            parameters.Add("@GuardTypeId", billingDetail.GuardTypeId);
            parameters.Add("@ShiftTypeId", billingDetail.ShiftTypeId);
            parameters.Add("@NumberofGuards", billingDetail.NumberofGuards);
            parameters.Add("@Gender", billingDetail.Gender);
            parameters.Add("@HourlyRate", billingDetail.HourlyRate);

            return _connection.QuerySingle<long>("spAddBillingDetail", parameters, commandType: CommandType.StoredProcedure);

        }

        public IEnumerable<BillingHead> GetBillingHeads(int OrganizationID, int BranchID)
        {

            var list = _connection.Query<BillingHead>("spGetBillingHeads", commandType: CommandType.StoredProcedure);
            list = list.Where(w => w.Branch_ID == BranchID && w.Organization_ID == OrganizationID).ToList();

            return list;

        }

        #endregion


        #region     ginfo


        public int AddContractDetails(ClientsContractDetail detail)
        {

            var sql = "spAddClientContractDetail";
            return _connection.QuerySingle<int>(sql, new
            {
                detail.ContractId,
                detail.GuardTypeId,
                detail.ShiftTypeId,
                detail.NumberofGuards,
                detail.Gender,
                detail.HourlyRate,
                detail.WHTAmount
            }, commandType: CommandType.StoredProcedure);

        }

        public IEnumerable<ClientsContractDetail> GetAllContactsDetails(long ContractId)
        {

            var sql = "spGetClientContractDetails";
            var list = _connection.Query<ClientsContractDetail>(sql, commandType: CommandType.StoredProcedure);

            list = list.Where(w => w.ContractId == ContractId).OrderByDescending(w => w.ClientsContractDetailId).ToList();
            return list;

        }

        public void UpdateContactDetails(ClientsContractDetail detail)
        {

            var sql = "spUpdateClientContractDetail";
            _connection.Execute(sql, new
            {
                detail.ClientsContractDetailId,
                detail.ContractId,
                detail.GuardTypeId,
                detail.ShiftTypeId,
                detail.NumberofGuards,
                detail.Gender,
                detail.HourlyRate
            }, commandType: CommandType.StoredProcedure);

        }

        public void DeleteContractDEtails(long ContractId)
        {

            var sql = "spDeleteClientContractDetail";
            _connection.Execute(sql, new { ContractId = ContractId }, commandType: CommandType.StoredProcedure);

        }



        #endregion

        public long SaveGuardsAttachment(GuardsAttachment attachment)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Guards_ID", attachment.Guards_ID);
            parameters.Add("@Title", attachment.Title);
            parameters.Add("@Attached", attachment.Attached);
            parameters.Add("@Comments", attachment.Comments);
            parameters.Add("@ExpiryDate", attachment.ExpiryDate);

            return _connection.Query<long>("spSaveGuardsAttachment", parameters, commandType: CommandType.StoredProcedure).Single();

        }

        public IEnumerable<GuardsAttachment> GetGuardsAttachments(long guardid)
        {

            var d = _connection.Query<GuardsAttachment>("spGetGuardsAttachments", commandType: CommandType.StoredProcedure).ToList();
            d = d.Where(w => w.Guards_ID == guardid).ToList();

            return d;

        }




        public List<ShiftTypesDTO> getShiftTypes(int OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("OrganizationID", OrganizationID);
            prams.Add("BranchID", BranchID);

            return _connection.Query<ShiftTypesDTO>("[GetClientShiftsWithTime]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        public List<ClientContractDropdownDTO> GetClientContractDropdownDTOs(int OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("OrganizationID", OrganizationID);
            prams.Add("BranchID", BranchID);

            return _connection.Query<ClientContractDropdownDTO>("[ClientContractClientDropDowsV2]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ClientLocationDropDow> GetClientLocationDropdown(int OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("OrganizationID", OrganizationID);
            prams.Add("BranchID", BranchID);

            return _connection.Query<ClientLocationDropDow>("[ClientLocationDropDow]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        public void UpdatePatorlStatus(int PatrolID, string PatrolStatus)
        {


            _connection.Execute("UpdatePatrolStatus", new { PatrolID = PatrolID, PatrolStatus = PatrolStatus }, commandType: CommandType.StoredProcedure);
        }
        public IEnumerable<ClientShiftWithLocation> GetClientShiftsWithLocation(int organizationID, int branchID, DateTime fromDate, DateTime toDate)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationID", organizationID, DbType.Int32);
            parameters.Add("@BranchID", branchID, DbType.Int32);
            parameters.Add("@FromDate", fromDate, DbType.DateTime);
            parameters.Add("@ToDate", toDate, DbType.DateTime);

            return _connection.Query<ClientShiftWithLocation>("dbo.GetClientShiftsWithLocation", parameters, commandType: CommandType.StoredProcedure);

        }

        public IEnumerable<GuardsOnDutyDto> PersonIntheSystem(int BranchID)
        {

            var parameters = new DynamicParameters();
            parameters.Add("BranchID", BranchID, DbType.Int32);

            var result = _connection.Query<GuardsOnDutyDto>(
                "GetGuardTypesCountByBranch",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }

        public GuardsOnDutyDto GetGuardsOnDuty(int organizationId, int branchId, DateTime date)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationID", organizationId, DbType.Int32);
            parameters.Add("@BranchID", branchId, DbType.Int32);
            parameters.Add("@Date", date, DbType.DateTime);

            var result = _connection.QuerySingle<GuardsOnDutyDto>(
                "[dbo].[GuardsOnDuty]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }

        public void InsertGuardRecord(SSS.Repo.AdminDTO.GuardDTO guard)
        {
            guard.DateOfBirth = DateTime.Now;
            guard.JoiningDate = DateTime.Now;
            guard.CreatedDate = DateTime.Now;
            guard.DateOfBirth = DateTime.Now;


            try
            {
                _connection.Execute("InsertGuardRecordv4",
                   guard,
                   commandType: CommandType.StoredProcedure);
            }
            catch (Exception e)
            {
                string aaa = e.ToString();
                throw;
            }

        }


        public IEnumerable<ShiftContractDto> GetShiftContracts(DateTime dateFrom, DateTime dateTo, int orgId, int branchId)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@datefrom", dateFrom, DbType.DateTime);
            parameters.Add("@dateto", dateTo, DbType.DateTime);
            parameters.Add("@OrgID", orgId, DbType.Int32);
            parameters.Add("@BranchID", branchId, DbType.Int32);

            var result = _connection.Query<ShiftContractDto>(
                "[dbo].[usp_shiftContracts]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }

        #region alerts
        // Get all alerts
        public IEnumerable<SystemAlert> GetAll()
        {
            return _connection.Query<SystemAlert>("GetSystemAlerts", commandType: CommandType.StoredProcedure);
        }

        // Get alert by id
        public SystemAlert GetById(int id)
        {
            return _connection.Query<SystemAlert>("GetSystemAlertById", new { AlertId = id }, commandType: CommandType.StoredProcedure).SingleOrDefault();
        }

        // Insert alert
        public void Insert(SystemAlert alert)
        {
            _connection.Execute("InsertSystemAlert", alert, commandType: CommandType.StoredProcedure);
        }

        // Update alert
        public void Update(SystemAlert alert)
        {
            _connection.Execute("UpdateSystemAlert", alert, commandType: CommandType.StoredProcedure);
        }

        // Delete alert
        public void Delete(int id)
        {
            _connection.Execute("DeleteSystemAlert", new { AlertId = id }, commandType: CommandType.StoredProcedure);
        }

        #endregion

        #region Demo_Inquiry
        public IEnumerable<Demo_Inquiry> GetDemo_Inquiry()
        {
            return _connection.Query<Demo_Inquiry>("SELECT * FROM Demo_Inquiry");
        }

        public Demo_Inquiry GetDemoInquiryByID(int id)
        {
            return _connection.QueryFirstOrDefault<Demo_Inquiry>("SELECT * FROM Demo_Inquiry WHERE Inquiry_ID = @Id", new { Demo_Inquiry = id });
        }

        public void InsertDemo_Inquiry(Demo_Inquiry demo_inquiry)
        {
            demo_inquiry.CreatedDateTime = DateTime.Now;
            string query = "INSERT INTO Demo_Inquiry (Name, Email, Phone, Whatsapp_number, Description, CreatedDateTime) VALUES (@Name, @Email, @Phone, @Whatsapp_number, @Description, @CreatedDateTime)";
            _connection.Execute(query, demo_inquiry);
        }

        public void UpdateDemo_Inquiry(Demo_Inquiry demo_inquiry)
        {
            string query = "UPDATE Demo_Inquiry SET Name = @Name, Email = @Email, Phone = @Phone, Whatsapp_number = @Whatsapp_number, Description=@Description WHERE Inquiry_ID = @Inquiry_ID";
            _connection.Execute(query, demo_inquiry);
        }
        #endregion

        #region category
        public IEnumerable<BlogCategory> GetBlogCategorylist()
        {
            return _connection.Query<BlogCategory>("SELECT * FROM BlogCategory");
        }

        public BlogCategory GetBlogCategorybyId(int Id)
        {
            return _connection.QueryFirstOrDefault<BlogCategory>("SELECT * FROM BlogCategory WHERE Id = @Id", new { Id = Id });
        }

        public void InsertBlogCategory(BlogCategory blogcategory)
        {
            string query = "INSERT INTO BlogCategory (Title, Description, ParentId, SNO, ImageURL, PageTitle, PageKeyWords, PageDescription ) VALUES (@Title, @Description, @ParentId, @SNO, @ImageURL, @PageTitle, @PageKeyWords, @PageDescription)";
            _connection.Execute(query, blogcategory);
        }

        public void UpdateBlogCategory(BlogCategory blogcategory)
        {
            string query = "UPDATE BlogCategory SET Title = @Title, Description = @Description, ParentId = @ParentId, SNO = @SNO, ImageURL = @ImageURL, PageTitle=@PageTitle, PageKeyWords=@PageKeyWords, PageDescription=@PageDescription WHERE Id = @Id";
            _connection.Execute(query, blogcategory);
        }
        #endregion

        #region Blog

        public IEnumerable<Blog> GetBlogsWithCommentCount()
        {

            return _connection.Query<Blog>(
                "[GetBlogsWithCommentCount]",
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure
            ).ToList();
        }



        public Blog GetBlogByIdWithCommentCount(int ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BlogId", ID);

            return _connection.Query<Blog>(
                "[GetBlogByIdWithCommentCount]",
                prams,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure
            ).FirstOrDefault();
        }


        public IEnumerable<Blog> GetBloglist()
        {
            return _connection.Query<Blog>("SELECT * FROM Blog");
        }


        public Blog GetBlogbyId(int Id)
        {
            return _connection.QueryFirstOrDefault<Blog>("SELECT * FROM Blog WHERE Id = @Id", new { Id = Id });
        }

        public void InsertBlogs(Blog blog)
        {
            blog.CreatedDateTime = DateTime.Now;
            string query = "INSERT INTO Blog (Title, Description, SNO, ImageURL, PageTitle, PageKeyWords, PageDescription, BlogCategoryId, CreatedDateTime ) VALUES (@Title, @Description, @SNO, @ImageURL, @PageTitle, @PageKeyWords, @PageDescription, @BlogCategoryId, @CreatedDateTime)";
            _connection.Execute(query, blog);
        }

        public void UpdateBlogs(Blog blog)
        {
            blog.CreatedDateTime = DateTime.Now;
            string query = "UPDATE Blog SET Title = @Title, Description = @Description, SNO = @SNO, ImageURL = @ImageURL, PageTitle=@PageTitle, PageKeyWords=@PageKeyWords, PageDescription=@PageDescription, BlogCategoryId=@BlogCategoryId, CreatedDateTime=@CreatedDateTime  WHERE Id = @Id";
            _connection.Execute(query, blog);
        }



        public void DeleteBlog(long id)
        {
            // Step 1: Get ImageURL (filename only, e.g. "abc123photo.jpg")
            string getImageQuery = "SELECT ImageURL FROM Blog WHERE Id = @Id";
            string imageFileName = _connection.QuerySingleOrDefault<string>(getImageQuery, new { Id = id });

            // Step 2: Delete DB row
            string deleteQuery = "DELETE FROM Blog WHERE Id = @Id";
            _connection.Execute(deleteQuery, new { Id = id });

            // Step 3: Delete file from server (add folder path manually)
            if (!string.IsNullOrEmpty(imageFileName))
            {
                string folderPath = HttpContext.Current.Server.MapPath("~/Uploads/GuardPhoto/");
                string fullPath = Path.Combine(folderPath, imageFileName);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
        }




        #endregion

        #region Blog Comments
        public IEnumerable<BlogComments> GetBlogCommentslist()
        {
            return _connection.Query<BlogComments>("SELECT * FROM BlogComments");
        }

        public BlogComments GetBlogCommentsbyId(int Id)
        {
            return _connection.QueryFirstOrDefault<BlogComments>("SELECT * FROM BlogComments WHERE Id = @Id", new { Id = Id });
        }

        public void InsertBlogComments(BlogComments blogcomment)
        {
            blogcomment.CreatedDate = DateTime.Now;
            string query = "INSERT INTO BlogComments (BlogId, Comments, CreatedDate, UserId, Name, Email, Website, IsApproved ) VALUES (@BlogId, @Comments, @CreatedDate, @UserId, @Name, @Email, @Website, @IsApproved)";
            _connection.Execute(query, blogcomment);
        }

        public void UpdateBlogComments(BlogComments blogcomment)
        {
            string query = "UPDATE BlogComments SET BlogId = @BlogId, Comments = @Comments, CreatedDate = @CreatedDate, UserId = @UserId, Name = @Name, Email=@Email, Website=@Website, IsApproved=@IsApproved WHERE Id = @Id";
            _connection.Execute(query, blogcomment);
        }
        #endregion

        #region OurServices

        public IEnumerable<OurServices> GetOurServicesList()
        {
            return _connection.Query<OurServices>("SELECT * FROM OurServices");
        }

        public OurServices GetOurServicesByID(int Id)
        {
            return _connection.QueryFirstOrDefault<OurServices>("SELECT * FROM OurServices WHERE Id = @Id", new { Id = Id });
        }

        public void InsertOurServices(OurServices ourservice)
        {

            string query = "INSERT INTO OurServices (Title , Description , ParentId , SNO , ImageURL , PageTitle, PageKeyWords, PageDescription, ServicesCategoryId) VALUES (@Title , @Description , @ParentId , @SNO , @ImageURL , @PageTitle, @PageKeyWords, @PageDescription, @ServicesCategoryId)";
            _connection.Execute(query, ourservice);
        }

        public void UpdateOurServices(OurServices ourservice)
        {
            string query = "UPDATE OurServices SET Title  = @Title , Description  = @Description , ParentId  = @ParentId , SNO  = @SNO , ImageURL=@ImageURL, PageTitle=@PageTitle ,PageKeyWords=@PageKeyWords , PageDescription=@PageDescription, ServicesCategoryId=@ServicesCategoryId   WHERE Id = @Id";
            _connection.Execute(query, ourservice);
        }

        #endregion

        #region ServicesCategory
        public IEnumerable<ServicesCategory> GetServicesCategoryList()
        {
            return _connection.Query<ServicesCategory>("SELECT * FROM ServicesCategory");
        }

        public ServicesCategory GetServicesCategoryByID(int Id)
        {
            return _connection.QueryFirstOrDefault<ServicesCategory>("SELECT * FROM ServicesCategory WHERE Id = @Id", new { Id = Id });
        }
        public bool DeleteServicesCategoryByID(int id)
        {
            var rowsAffected = _connection.Execute(
                "DELETE FROM ServicesCategory WHERE Id = @Id",
                new { Id = id }
            );

            return rowsAffected > 0;
        }


        public void InsertServicesCategory(ServicesCategory servicescategory)
        {

            string query = "INSERT INTO ServicesCategory (Title , Description , ParentId , SNO , ImageURL , PageTitle, PageKeyWords, PageDescription , Website_URL) VALUES (@Title , @Description , @ParentId , @SNO , @ImageURL , @PageTitle, @PageKeyWords, @PageDescription , @Website_URL )";
            _connection.Execute(query, servicescategory);
        }

        public void UpdateServicesCategory(ServicesCategory servicescategory)
        {
            string query = "UPDATE ServicesCategory SET Title  = @Title , Description  = @Description , ParentId  = @ParentId , SNO  = @SNO , ImageURL=@ImageURL, PageTitle=@PageTitle ,PageKeyWords=@PageKeyWords , PageDescription=@PageDescription , Website_URL=@Website_URL  WHERE Id = @Id";
            _connection.Execute(query, servicescategory);
        }
        public List<ServicesCategory> ServicesForHomeHeader()
        {
            DynamicParameters prams = new DynamicParameters();
            //prams.Add("@catId");
            return _connection.Query<ServicesCategory>("[Sp_Services_For_Home_Header]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        public List<ServicesCategory> ServicesForHomeFooter()
        {
            DynamicParameters prams = new DynamicParameters();
            //prams.Add("@catId");
            return _connection.Query<ServicesCategory>("[Sp_Services_For_Home_Footer]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ServicesCategory> ServicesForQuotations()
        {
            DynamicParameters prams = new DynamicParameters();
            //prams.Add("@catId");
            return _connection.Query<ServicesCategory>("[Sp_Services_For_Quotations]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region MainSlider
        public IEnumerable<MainSlider> GetMainSlider()
        {
            return _connection.Query<MainSlider>("SELECT * FROM MainSlider");
        }

        public MainSlider GetMainSliderByID(int SliderId)
        {
            return _connection.QueryFirstOrDefault<MainSlider>("SELECT * FROM MainSlider WHERE SliderId  = @SliderId ", new { SliderId = SliderId });
        }

        public void InsertMainSlider(MainSlider mainslider)
        {

            string query = "INSERT INTO MainSlider (MainHeading, SubHeading, Description , ImageURL) VALUES (@MainHeading, @SubHeading, @Description, @ImageURL)";
            _connection.Execute(query, mainslider);
        }

        public void UpdateMainSlider(MainSlider mainslider)
        {
            string query = "UPDATE MainSlider SET MainHeading = @MainHeading, SubHeading = @SubHeading, Description = @Description, ImageURL = @ImageURL WHERE SliderId = @SliderId";
            _connection.Execute(query, mainslider);
        }
        #endregion

        #region Quotations

        public IEnumerable<Quotations> GetQuotations()
        {
            return _connection.Query<Quotations>("SELECT * FROM Quotations");
        }

        public void InsertQuotations(Quotations quotation)
        {
            string query = "INSERT INTO Quotations (Name, CompanyName, Email , Phone, ServiceId, FacilityType, WeeklySchedule, ServiceDuration, PropertyAddress) VALUES (@Name, @CompanyName, @Email, @Phone,@ServiceId, @FacilityType, @WeeklySchedule, @ServiceDuration, @PropertyAddress)";
            _connection.Execute(query, quotation);
        }

        #endregion



        #region Web_StaticPage
        public IEnumerable<Web_StaticPage> GetWeb_StaticPageslist()
        {
            return _connection.Query<Web_StaticPage>("SELECT * FROM Web_StaticPage");
        }

        public Web_StaticPage GetWeb_StaticPageById(int StaticPageID)
        {
            return _connection.QueryFirstOrDefault<Web_StaticPage>("SELECT * FROM Web_StaticPage WHERE StaticPageID = @StaticPageId", new { StaticPageID = StaticPageID });
        }

        public void InsertWeb_StaticPage(Web_StaticPage staticPage)
        {
            staticPage.CreatedDate = DateTime.Now;
            string query = "INSERT INTO Web_StaticPage (BranchID, OrganizationID, UserId, Title, Description, Heading, BriefDescription, Photo, PageTitle, PageKeyword, PageDescription, IsDeleted, CreatedDate, Parent_ID, StaicPageImages) VALUES (@BranchID, @OrganizationID, @UserId, @Title, @Description, @Heading, @BriefDescription, @Photo, @PageTitle, @PageKeyword, @PageDescription, @IsDeleted, @CreatedDate, @Parent_ID, @StaicPageImages)";
            _connection.Execute(query, staticPage);
        }

        public void UpdateWeb_StaticPage(Web_StaticPage staticPage)
        {
            string query = "UPDATE Web_StaticPage SET BranchID = @BranchID, OrganizationID = @OrganizationID, UserId = @UserId, Title = @Title, Description = @Description, Heading = @Heading, BriefDescription = @BriefDescription, Photo = @Photo, PageTitle = @PageTitle, PageKeyword = @PageKeyword, PageDescription = @PageDescription, IsDeleted = @IsDeleted, CreatedDate = @CreatedDate, Parent_ID = @Parent_ID, StaicPageImages = @StaicPageImages WHERE StaticPageID = @StaticPageID";
            _connection.Execute(query, staticPage);
        }
        #endregion

        #region Web_Inquiry
        public IEnumerable<Web_Inquiry> GetWebInquiriesList()
        {
            return _connection.Query<Web_Inquiry>("SELECT * FROM Web_Inquiry");
        }

        public Web_Inquiry GetWebInquiryById(long InquiryID)
        {
            return _connection.QueryFirstOrDefault<Web_Inquiry>("SELECT * FROM Web_Inquiry WHERE InquiryID = @InquiryId", new { InquiryID = InquiryID });
        }

        public void InsertWebInquiry(Web_Inquiry webInquiry)
        {
            string query = "INSERT INTO Web_Inquiry (FirstName, SecondName, Email, Phone, Description, Attachment, CreatedDate) VALUES (@FirstName, @SecondName, @Email, @Phone, @Description, @Attachment, @CreatedDate)";
            _connection.Execute(query, webInquiry);
        }

        public void UpdateWebInquiry(Web_Inquiry webInquiry)
        {
            string query = "UPDATE Web_Inquiry SET FirstName = @FirstName, SecondName = @SecondName, Email = @Email, Phone = @Phone, Description = @Description, Attachment = @Attachment, CreatedDate = @CreatedDate WHERE InquiryID = @InquiryID";
            _connection.Execute(query, webInquiry);
        }
        public void DeleteBlogComments(int Id)
        {

            var sql = "DeleteBlogComments";
            _connection.Execute(sql, new { Id = Id }, commandType: CommandType.StoredProcedure);

        }

        public void DeleteWebInquiry(int InquiryId)
        {

            var sql = "DeleteWeb_Inquiry";
            _connection.Execute(sql, new { InquiryId = InquiryId }, commandType: CommandType.StoredProcedure);

        }
        #endregion

        #region Subscribers
        public IEnumerable<Subscribers> GetSubscribersList()
        {
            return _connection.Query<Subscribers>("SELECT * FROM Subscribers");
        }

        public Subscribers GetSubscriberById(long SubscriberId)
        {
            return _connection.QueryFirstOrDefault<Subscribers>("SELECT * FROM Subscribers WHERE SubscriberId = @SubscriberId", new { SubscriberId = SubscriberId });
        }

        public void InsertSubscriber(Subscribers subscriber)
        {
            subscriber.CreateDate = DateTime.Now;
            string query = "INSERT INTO Subscribers (EmailAddress, CreateDate) VALUES (@EmailAddress, @CreateDate)";
            _connection.Execute(query, subscriber);
        }

        public void UpdateSubscriber(Subscribers subscriber)
        {
            string query = "UPDATE Subscribers SET EmailAddress = @EmailAddress, CreateDate = @CreateDate WHERE SubscriberId = @SubscriberId";
            _connection.Execute(query, subscriber);
        }
        #endregion

        #region Quotations
        public List<SP_GetQuotations> SP_GetQuotationsLists()
        {

            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<SP_GetQuotations>("[SP_GetQuotations]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        public void DeleteQuotations(int QuoteId)
        {

            var sql = "DeleteWeb_Quotations";
            _connection.Execute(sql, new { QuoteId = QuoteId }, commandType: CommandType.StoredProcedure);

        }

        public IEnumerable<Quotations> GetQuotationsList()
        {
            return _connection.Query<Quotations>("SELECT * FROM Quotations");
        }

        public Quotations GetQuotationById(long QuoteId)
        {
            return _connection.QueryFirstOrDefault<Quotations>("SELECT * FROM Quotations WHERE QuoteId = @QuoteId", new { QuoteId = QuoteId });
        }

        public void InsertQuotation(Quotations quotation)
        {
            string query = "INSERT INTO Quotations (Name, CompanyName, Email, Phone, ServiceId, FacilityType, WeeklySchedule, ServiceDuration, PropertyAddress) VALUES (@Name, @CompanyName, @Email, @Phone, @ServiceId, @FacilityType, @WeeklySchedule, @ServiceDuration, @PropertyAddress)";
            _connection.Execute(query, quotation);
        }

        public void UpdateQuotation(Quotations quotation)
        {
            string query = "UPDATE Quotations SET Name = @Name, CompanyName = @CompanyName, Email = @Email, Phone = @Phone, ServiceId = @ServiceId, FacilityType = @FacilityType, WeeklySchedule = @WeeklySchedule, ServiceDuration = @ServiceDuration, PropertyAddress = @PropertyAddress WHERE QuoteId = @QuoteId";
            _connection.Execute(query, quotation);
        }
        #endregion

        #region Products
        public IEnumerable<Products> GetProducts()
        {
            return _connection.Query<Products>("SELECT * FROM Products");
        }

        public Products GetProductById(long productId)
        {
            return _connection.QueryFirstOrDefault<Products>("SELECT * FROM Products WHERE ProductId = @ProductId", new { ProductId = productId });
        }

        public void InsertProduct(Products product)
        {
            product.CreatedDate = DateTime.Now;
            string query = "INSERT INTO Products (ProductName, Price, Discount, ProductImage, UserId, CategoryId, IsFeatured, ProductDescription, BriefDescription, PageTitle, PageKeyword, PageDescription, BrandId, IsTrendy, IsActive, IsDeleted, NoOfViews, ShipmentFee, CreatedDate, Delivery, ReturnPolicy, Size_Fit, UpdatedBy, ProductStatusId, YoutubeScript, YoutubeVideoScripts, Dimensions, DiscountPer, PriceVendor) VALUES (@ProductName, @Price, @Discount, @ProductImage, @UserId, @CategoryId, @IsFeatured, @ProductDescription, @BriefDescription, @PageTitle, @PageKeyword, @PageDescription, @BrandId, @IsTrendy, @IsActive, @IsDeleted, @NoOfViews, @ShipmentFee, @CreatedDate, @Delivery, @ReturnPolicy, @Size_Fit, @UpdatedBy, @ProductStatusId, @YoutubeScript, @YoutubeVideoScripts, @Dimensions, @DiscountPer, @PriceVendor)";
            _connection.Execute(query, product);
        }

        public void UpdateProduct(Products product)
        {
            string query = "UPDATE Products SET ProductName = @ProductName, Price = @Price, Discount = @Discount, ProductImage = @ProductImage, UserId = @UserId, CategoryId = @CategoryId, IsFeatured = @IsFeatured, ProductDescription = @ProductDescription, BriefDescription = @BriefDescription, PageTitle = @PageTitle, PageKeyword = @PageKeyword, PageDescription = @PageDescription, BrandId = @BrandId, IsTrendy = @IsTrendy, IsActive = @IsActive, IsDeleted = @IsDeleted, NoOfViews = @NoOfViews, ShipmentFee = @ShipmentFee, CreatedDate = @CreatedDate, Delivery = @Delivery, ReturnPolicy = @ReturnPolicy, Size_Fit = @Size_Fit, UpdatedBy = @UpdatedBy, ProductStatusId = @ProductStatusId, YoutubeScript = @YoutubeScript, YoutubeVideoScripts = @YoutubeVideoScripts, Dimensions = @Dimensions, DiscountPer = @DiscountPer, PriceVendor = @PriceVendor WHERE ProductId = @ProductId";
            _connection.Execute(query, product);
        }
        #endregion

        #region ProductReview
        public IEnumerable<ProductReview> GetProductReviews()
        {
            return _connection.Query<ProductReview>("SELECT * FROM ProductReviews");
        }

        public ProductReview GetProductReviewById(long productReviewId)
        {
            return _connection.QueryFirstOrDefault<ProductReview>("SELECT * FROM ProductReviews WHERE ProductReviewId = @ProductReviewId", new { ProductReviewId = productReviewId });
        }

        public void InsertProductReview(ProductReview productReview)
        {
            productReview.CreatedDate = DateTime.Now;
            string query = "INSERT INTO ProductReviews (ProductId, UserId, Name, ProductReviews, Quality, Price, Value, NickName, SummaryOfReview, IsAproved, CreatedDate) VALUES (@ProductId, @UserId, @Name, @ProductReviews, @Quality, @Price, @Value, @NickName, @SummaryOfReview, @IsAproved, @CreatedDate)";
            _connection.Execute(query, productReview);
        }

        public void UpdateProductReview(ProductReview productReview)
        {
            string query = "UPDATE ProductReviews SET ProductId = @ProductId, UserId = @UserId, Name = @Name, ProductReviews = @ProductReviews, Quality = @Quality, Price = @Price, Value = @Value, NickName = @NickName, SummaryOfReview = @SummaryOfReview, IsAproved = @IsAproved, CreatedDate = @CreatedDate WHERE ProductReviewId = @ProductReviewId";
            _connection.Execute(query, productReview);
        }
        #endregion

        #region ProductStatus
        public IEnumerable<ProductStatus> GetProductStatuses()
        {
            return _connection.Query<ProductStatus>("SELECT * FROM ProductStatus");
        }

        public ProductStatus GetProductStatusById(int id)
        {
            return _connection.QueryFirstOrDefault<ProductStatus>("SELECT * FROM ProductStatus WHERE Id = @Id", new { Id = id });
        }

        public void InsertProductStatus(ProductStatus productStatus)
        {
            string query = "INSERT INTO ProductStatus (Title) VALUES (@Title)";
            _connection.Execute(query, productStatus);
        }

        public void UpdateProductStatus(ProductStatus productStatus)
        {
            string query = "UPDATE ProductStatus SET Title = @Title WHERE Id = @Id";
            _connection.Execute(query, productStatus);
        }
        #endregion

        #region JobApplication

        public IEnumerable<JobApplication> GetJobApplicationList()
        {
            return _connection.Query<JobApplication>("SELECT * FROM JobApplication");
        }

        public JobApplication GetJobApplicationByID(int ApplicationID)
        {
            return _connection.QueryFirstOrDefault<JobApplication>("SELECT * FROM JobApplication WHERE ApplicationID = @ApplicationID", new { ApplicationID = ApplicationID });
        }

        public void InsertJobApplication(JobApplication jobapplication)
        {

            string query = "INSERT INTO JobApplication (FirstName, LastName, EligibleToWorkInUS, ImageUpload, PreferredShifts, FiredFromJob,FiredDetails,WorkExperience,FelonyRecord,CurrentAddress,PhoneNumber,EmailAddress,SecurityGuardLicense,WillingToWorkNightShift,ReasonForSecurityGuardJob,SecuritySkills,LicensesOwned) VALUES (@FirstName, @LastName, @EligibleToWorkInUS, @ImageUpload, @PreferredShifts, @FiredFromJob, @FiredDetails, @WorkExperience, @FelonyRecord, @CurrentAddress, @PhoneNumber, @EmailAddress, @SecurityGuardLicense, @WillingToWorkNightShift, @ReasonForSecurityGuardJob, @SecuritySkills, @LicensesOwned)";
            _connection.Execute(query, jobapplication);
        }

        public void UpdateJobApplication(JobApplication jobapplication)
        {
            string query = "UPDATE JobApplication SET FirstName = @FirstName, LastName = @LastName, EligibleToWorkInUS = @EligibleToWorkInUS, ImageUpload = @ImageUpload, PreferredShifts=@PreferredShifts, FiredFromJob= @FiredFromJob,FiredDetails= @FiredDetails,WorkExperience=@WorkExperience,FelonyRecord=@FelonyRecord,CurrentAddress=@CurrentAddress,PhoneNumber=@PhoneNumber,EmailAddress=@EmailAddress,SecurityGuardLicense=@SecurityGuardLicense,WillingToWorkNightShift=@WillingToWorkNightShift,ReasonForSecurityGuardJob=@ReasonForSecurityGuardJob,SecuritySkills=@SecuritySkills,LicensesOwned=@LicensesOwned WHERE ApplicationID = @ApplicationID";
            _connection.Execute(query, jobapplication);
        }
        #endregion

        #region ShiftType

        public IEnumerable<ShiftType> GetShiftTypeList()
        {
            return _connection.Query<ShiftType>("SELECT * FROM ShiftType");
        }

        public ShiftType GetShiftTypeByID(int ShiftType_ID)
        {
            return _connection.QueryFirstOrDefault<ShiftType>("SELECT * FROM ShiftType WHERE ShiftType_ID = @ShiftType_ID", new { ShiftType_ID = ShiftType_ID });
        }

        public void InsertShiftType(ShiftType shiftType)
        {

            string query = "INSERT INTO ShiftType (Title, ShiftStartTime, ShiftEndTime) VALUES (@Title, @ShiftStartTime, @ShiftEndTime)";
            _connection.Execute(query, shiftType);
        }

        public void UpdateShiftType(ShiftType shiftType)
        {
            string query = "UPDATE ShiftType SET Title = @Title, ShiftStartTime = @ShiftStartTime, ShiftEndTime=@ShiftEndTime WHERE ShiftType_ID = @ShiftType_ID";
            _connection.Execute(query, shiftType);
        }
        #endregion

        #region GuardsType

        public IEnumerable<GuardsType> GetGuardsTypelist()
        {
            return _connection.Query<GuardsType>("SELECT * FROM GuardsType");
        }

        public GuardsType GetGuardsTypebyId(int GuardsType_ID)
        {
            return _connection.QueryFirstOrDefault<GuardsType>("SELECT * FROM GuardsType WHERE GuardsType_ID = @GuardsType_ID", new { GuardsType_ID = GuardsType_ID });
        }

        public void InsertGuardsType(GuardsType guardsType)
        {

            string query = "INSERT INTO GuardsType (TypeTitle) VALUES (@TypeTitle)";
            _connection.Execute(query, guardsType);
        }

        public void UpdateGuardsType(GuardsType guardsType)
        {
            string query = "UPDATE GuardsType SET TypeTitle = @TypeTitle WHERE GuardsType_ID = @GuardsType_ID";
            _connection.Execute(query, guardsType);
        }

        #endregion

        #region Categories
        public IEnumerable<Categories> GetCategories()
        {
            return _connection.Query<Categories>("SELECT * FROM Categories");
        }

        public Categories GetCategoryById(long categoryId)
        {
            return _connection.QueryFirstOrDefault<Categories>("SELECT * FROM Categories WHERE CategoryId = @CategoryId", new { CategoryId = categoryId });
        }


        public void InsertCategory(Categories category)
        {
            string query = "INSERT INTO Categories (CategoryTitle, CategoryDescription, ParentCategoryId, Flag, PageTitle, PageDescription, PageKeyword, UserId, Faicon, Photo, IsFeatured, NoOfViews, SNO, IsActive, IsDeleted, IsShowMenu, VAT, SizeGuide, ShowAtHomePage, Delivery, ReturnPolicy) VALUES (@CategoryTitle, @CategoryDescription, @ParentCategoryId, @Flag, @PageTitle, @PageDescription, @PageKeyword, @UserId, @Faicon, @Photo, @IsFeatured, @NoOfViews, @SNO, @IsActive, @IsDeleted, @IsShowMenu, @VAT, @SizeGuide, @ShowAtHomePage, @Delivery, @ReturnPolicy)";
            _connection.Execute(query, category);
        }


        public void UpdateCategory(Categories category)
        {
            string query = "UPDATE Categories SET CategoryTitle = @CategoryTitle, CategoryDescription = @CategoryDescription, ParentCategoryId = @ParentCategoryId, Flag = @Flag, PageTitle = @PageTitle, PageDescription = @PageDescription, PageKeyword = @PageKeyword, UserId = @UserId, Faicon = @Faicon, Photo = @Photo, IsFeatured = @IsFeatured, NoOfViews = @NoOfViews, SNO = @SNO, IsActive = @IsActive, IsDeleted = @IsDeleted, IsShowMenu = @IsShowMenu, VAT = @VAT, SizeGuide = @SizeGuide, ShowAtHomePage = @ShowAtHomePage, Delivery = @Delivery, ReturnPolicy = @ReturnPolicy WHERE CategoryId = @CategoryId";
            _connection.Execute(query, category);
        }
        #endregion

        #region FieldSupervisorReport

        public IEnumerable<FieldSupervisorReport> GetFieldSupervisorReport()
        {
            return _connection.Query<FieldSupervisorReport>("SELECT * FROM FieldSupervisorReport");
        }
        public FieldSupervisorReport GetFieldSupervisorReportById(int reportId)
        {
            return _connection.QueryFirstOrDefault<FieldSupervisorReport>(
                "SELECT * FROM FieldSupervisorReport WHERE FieldSupervisorReportID = @FieldSupervisorReportID",
                new { FieldSupervisorReportID = reportId });
        }

        public void InsertFieldSupervisorReport(FieldSupervisorReport report)
        {
            string query = @"
            INSERT INTO FieldSupervisorReport 
            (SupervisorName, SupervisorSignature, CreatedDate, ShiftFrom, ShiftTo, GuardName, Location, 
             UniformAppearance, PostAppearance, EquipmentCondition, PaperKnowledge, PerformsDuty, 
             TimeIn, TimeOut, RadioNumber, GuardSignature, Comments, ReviewedBy,Guards_ID,Supervisor_Id,BranchId ,OrganizationId) 
            VALUES 
            (@SupervisorName, @SupervisorSignature, @CreatedDate, @ShiftFrom, @ShiftTo, @GuardName, @Location, 
             @UniformAppearance, @PostAppearance, @EquipmentCondition, @PaperKnowledge, @PerformsDuty, 
             @TimeIn, @TimeOut, @RadioNumber, @GuardSignature, @Comments, @ReviewedBy,@Guards_ID,@Supervisor_Id,@BranchId, @OrganizationId)";
            _connection.Execute(query, report);
        }

        public void UpdateFieldSupervisorReport(FieldSupervisorReport report)
        {
            report.CreatedDate = DateTime.Now;

            string query = @"UPDATE FieldSupervisorReport SET 
                SupervisorName = @SupervisorName, 
                SupervisorSignature = @SupervisorSignature, 
                CreatedDate = @CreatedDate, 
                ShiftFrom = @ShiftFrom, 
                ShiftTo = @ShiftTo, 
                GuardName = @GuardName, 
                Location = @Location, 
                UniformAppearance = @UniformAppearance, 
                PostAppearance = @PostAppearance, 
                EquipmentCondition = @EquipmentCondition, 
                PaperKnowledge = @PaperKnowledge, 
                PerformsDuty = @PerformsDuty, 
                TimeIn = @TimeIn, 
                TimeOut = @TimeOut, 
                RadioNumber = @RadioNumber, 
                GuardSignature = @GuardSignature, 
                Comments = @Comments, 
                ReviewedBy = @ReviewedBy,
                Guards_ID =@Guards_ID,
                Supervisor_Id = @Supervisor_Id,
                BranchId = @BranchId ,
                OrganizationId = @OrganizationId

            WHERE FieldSupervisorReportID = @FieldSupervisorReportID";
            _connection.Execute(query, report);
        }

        #endregion

        #region VehicleInspectionReport

        public IEnumerable<VehicleInspectionReport> GetVehicleInspectionReportlist()
        {
            return _connection.Query<VehicleInspectionReport>("SELECT * FROM VehicleInspectionReport");
        }

        public VehicleInspectionReport GetVehicleInspectionReportbyId(int VehicleInspectionReportID)
        {
            return _connection.QueryFirstOrDefault<VehicleInspectionReport>("SELECT * FROM VehicleInspectionReport WHERE VehicleInspectionReportID = @VehicleInspectionReportID", new { VehicleInspectionReportID = VehicleInspectionReportID });
        }

        //public void InsertVehicleInspectionReport(VehicleInspectionReport vehicleInspectionReport)
        //{
        //    vehicleInspectionReport.CreatedDate = DateTime.Now;
        //    vehicleInspectionReport.Date = DateTime.Now;
        //    string query = "INSERT INTO VehicleInspectionReport (OrganizationID, BranchID, CreatedByUserProfileID, CreatedDate, Date, Tour, PlateNo, BeginningMileage, EndingMileage, DriverSignature, DriverName, SupervisorSignature, SupervisorName, EmployeeName  ) VALUES (@OrganizationID, @BranchID, @CreatedByUserProfileID, @CreatedDate, @Date, @Tour, @PlateNo, @BeginningMileage, @EndingMileage, @DriverSignature, @DriverName, @SupervisorSignature, @SupervisorName, @EmployeeName)";
        //    _connection.Execute(query, vehicleInspectionReport);
        //}


        public int InsertVehicleInspectionReport(VehicleInspectionReport vehicleInspectionReport)
        {
            vehicleInspectionReport.CreatedDate = DateTime.Now;
            vehicleInspectionReport.Date = DateTime.Now;
            string query = @"INSERT INTO VehicleInspectionReport 
                    (OrganizationID, BranchID, CreatedByUserProfileID, CreatedDate, Date, Tour, PlateNo, BeginningMileage, EndingMileage, DriverSignature, DriverName, SupervisorSignature, SupervisorName, EmployeeName, Guards_ID,Supervisor_Id) 
                    VALUES 
                    (@OrganizationID, @BranchID, @CreatedByUserProfileID, @CreatedDate, @Date, @Tour, @PlateNo, @BeginningMileage, @EndingMileage, @DriverSignature, @DriverName, @SupervisorSignature, @SupervisorName, @EmployeeName, @Guards_ID,@Supervisor_Id);
                    SELECT SCOPE_IDENTITY()";

            // Execute the query and retrieve the primary key
            int primaryKey = _connection.QuerySingleOrDefault<int>(query, vehicleInspectionReport);

            return primaryKey;
        }


        public void UpdateVehicleInspectionReport(VehicleInspectionReport vehicleInspectionReport)
        {
            string query = "UPDATE VehicleInspectionReport SET OrganizationID = @OrganizationID, BranchID = @BranchID, CreatedByUserProfileID = @CreatedByUserProfileID, CreatedDate = @CreatedDate, Date = @Date, Tour = @Tour, PlateNo = @PlateNo, BeginningMileage = @BeginningMileage, EndingMileage = @EndingMileage, DriverSignature = @DriverSignature, DriverName = @DriverName, SupervisorSignature = @SupervisorSignature, SupervisorName = @SupervisorName, EmployeeName = @EmployeeName, Guards_ID = @Guards_ID , Supervisor_Id=@Supervisor_Id    WHERE VehicleInspectionReportID = @VehicleInspectionReportID";
            _connection.Execute(query, vehicleInspectionReport);
        }


        #endregion

        #region VehicleInspectionItem
        public IEnumerable<VehicleInspectionItem> GetVehicleInspectionItemlist()
        {
            return _connection.Query<VehicleInspectionItem>("SELECT * FROM VehicleInspectionItem");
        }

        public VehicleInspectionItem GetVehicleInspectionItembyId(int VehicleInspectionItemID)
        {
            return _connection.QueryFirstOrDefault<VehicleInspectionItem>("SELECT * FROM VehicleInspectionItem WHERE VehicleInspectionItemID = @VehicleInspectionItemID", new { VehicleInspectionItemID = VehicleInspectionItemID });
        }

        public void InsertVehicleInspectionItem(VehicleInspectionItem vehicleInspectionItem)
        {

            string query = "INSERT INTO VehicleInspectionItem (VehicleInspectionReportID,Headlights, DirectionalSignals, TailLights, Tires, Battery, Windshield, Wipers, AirConditioner, Horn, Overheating, Oil, VehicleLeakage, FuelLevel, ExteriorCondition, InteriorCondition, VehicleBodyCondition, LocationVehicle, CurrentFuelLevel, Comments  ) VALUES (@VehicleInspectionReportID,@Headlights, @DirectionalSignals, @TailLights, @Tires, @Battery, @Windshield, @Wipers, @AirConditioner, @Horn, @Overheating, @Oil, @VehicleLeakage, @FuelLevel, @ExteriorCondition, @InteriorCondition, @VehicleBodyCondition, @LocationVehicle, @CurrentFuelLevel, @Comments )";
            _connection.Execute(query, vehicleInspectionItem);
        }

        public void UpdateVehicleInspectionItem(VehicleInspectionItem vehicleInspectionItem)
        {
            string query = "UPDATE VehicleInspectionItem SET VehicleInspectionReportID = @VehicleInspectionReportID, Headlights = @Headlights, DirectionalSignals = @DirectionalSignals, TailLights = @TailLights, Tires = @Tires, Battery = @Battery, Windshield = @Windshield, Wipers = @Wipers, AirConditioner = @AirConditioner, Horn = @Horn, Overheating = @Overheating, Oil = @Oil, VehicleLeakage = @VehicleLeakage, FuelLevel = @FuelLevel, ExteriorCondition = @ExteriorCondition, InteriorCondition = @InteriorCondition, VehicleBodyCondition = @VehicleBodyCondition, LocationVehicle = @LocationVehicle, CurrentFuelLevel = @CurrentFuelLevel, Comments = @Comments   WHERE VehicleInspectionItemID = @VehicleInspectionItemID";
            _connection.Execute(query, vehicleInspectionItem);
        }
        #endregion

        #region SystemAlerts
        public IEnumerable<GetSystemAlerts> GetSystemAlertsList(int CreatedByUserId)
        {
            return _connection.Query<GetSystemAlerts>("SELECT * FROM SystemAlerts where CreatedByUserId=@CreatedByUserId", new { CreatedByUserId = CreatedByUserId });
        }
        public IEnumerable<GetSystemAlerts> MySystemAlerts(int GuardID)
        {
            return _connection.Query<GetSystemAlerts>("SELECT * FROM SystemAlerts where GuardID=@GuardID", new { GuardID = GuardID });
        }
        public IEnumerable<GetSystemAlerts> MySystemAlertsforclients(long ClientID)
        {
            return _connection.Query<GetSystemAlerts>("SELECT * FROM SystemAlerts where Clients_ID=@Clients_ID", new { Clients_ID = ClientID });
        }
        public GetSystemAlerts GetSystemAlertsByID(int AlertID)
        {
            return _connection.QueryFirstOrDefault<GetSystemAlerts>("SELECT * FROM SystemAlerts WHERE AlertID = @AlertID", new { AlertID = AlertID });
        }

        public void InsertSystemAlerts(GetSystemAlerts systemalerts)
        {

            string query = "INSERT INTO SystemAlerts (OrganizationID, BranchID, CreatedByUserId, GuardID, GuardsType_ID,AlertMessage, AlertType,AlertDateTime) VALUES (@OrganizationID, @BranchID, @CreatedByUserId, @GuardID,@GuardsType_ID, @AlertMessage, @AlertType, @AlertDateTime)";
            _connection.Execute(query, systemalerts);
        }

        public void UpdateSystemAlerts(GetSystemAlerts systemalerts)
        {
            string query = "UPDATE SystemAlerts SET OrganizationID = @OrganizationID, BranchID = @BranchID, CreatedByUserId = @CreatedByUserId, GuardID = @GuardID, AlertMessage=@AlertMessage, AlertType= @AlertType,AlertDateTime= @AlertDateTime WHERE AlertID = @AlertID";
            _connection.Execute(query, systemalerts);
        }

        public void InsertSystemAlertsV2(GetSystemAlerts systemalerts)
        {

            string query = "INSERT INTO SystemAlerts (OrganizationID, BranchID, CreatedByUserId, GuardID, GuardsType_ID,AlertMessage, AlertType,AlertDateTime, Clients_ID) VALUES (@OrganizationID, @BranchID, @CreatedByUserId, @GuardID,@GuardsType_ID, @AlertMessage, @AlertType, @AlertDateTime, @Clients_ID)";
            _connection.Execute(query, systemalerts);
        }
        public void UpdateSystemAlertsV2(GetSystemAlerts systemalerts)
        {
            string query = "UPDATE SystemAlerts SET OrganizationID = @OrganizationID, BranchID = @BranchID, CreatedByUserId = @CreatedByUserId, GuardID = @GuardID, AlertMessage=@AlertMessage, AlertType= @AlertType,AlertDateTime= @AlertDateTime, Clients_ID = @Clients_ID WHERE AlertID = @AlertID";
            _connection.Execute(query, systemalerts);
        }
        #endregion

        #region StockAssignmentList
        public List<StockAssignmentListWithGuardID> GetStockAssignmentListWithGuardID(int @OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            return _connection.Query<StockAssignmentListWithGuardID>("[StockAssignmentListWithGuardID]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region MySystemAlerts
        public List<MySystemAlerts> GetMySystemAlerts(int Guards_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardID", Guards_ID);

            return _connection.Query<MySystemAlerts>("[MySystemAlerts]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region IncidentReport
        public IEnumerable<IncidentReport> GetIncidentReports()
        {
            return _connection.Query<IncidentReport>("SELECT * FROM IncidentReport");
        }

        // Get an incident report by ID
        public IncidentReport GetIncidentReportById(int IncidentReportID)
        {
            return _connection.QueryFirstOrDefault<IncidentReport>(
                "SELECT * FROM IncidentReport WHERE IncidentReportID = @IncidentReportID",
                new { IncidentReportID = IncidentReportID }
            );
        }

        // Insert a new incident report
        public void InsertIncidentReport(IncidentReport incidentReport)
        {
            string query = @"INSERT INTO IncidentReport 
                         (PriorityCode, FacilityType, Branch_ID, Organization_ID, CreatedByUserId, Date,Date_footer, DayOfTheWeek, Time, 
                          Facility, Post, TypeOfIncident, ReportPreparedBy, Title, Signature, PagesInReport, PageNumber, 
                          PersonsInvolved, BriefDescriptionInformationOnAdditionalPage, EmergencyInformationOnAdditionalPage, 
                          InjuriesInformationOnAdditionalPage, ReportReviewedByPrint, SecurityDirectorPeaceOfficerCorporateOfficer, 
                          CreatedDateTime, BriefDescription, EmergencyResponders, Discription_CorporateOfficerOnly, Guards_ID, InjuriesDescription) 
                         VALUES (@PriorityCode, @FacilityType, @Branch_ID, @Organization_ID, @CreatedByUserId, @Date,@Date_footer, @DayOfTheWeek, @Time, 
                                 @Facility, @Post, @TypeOfIncident, @ReportPreparedBy, @Title, @Signature, @PagesInReport, @PageNumber, 
                                 @PersonsInvolved, @BriefDescriptionInformationOnAdditionalPage, @EmergencyInformationOnAdditionalPage, 
                                 @InjuriesInformationOnAdditionalPage, @ReportReviewedByPrint, @SecurityDirectorPeaceOfficerCorporateOfficer, 
                                 @CreatedDateTime, @BriefDescription, @EmergencyResponders, @Discription_CorporateOfficerOnly, @Guards_ID, @InjuriesDescription)";
            _connection.Execute(query, incidentReport);
        }

        // Update an existing incident report
        public void UpdateIncidentReport(IncidentReport incidentReport)
        {
            string query = @"UPDATE IncidentReport SET 
                         PriorityCode = @PriorityCode, FacilityType = @FacilityType, Branch_ID = @Branch_ID, Organization_ID = @Organization_ID, 
                         CreatedByUserId = @CreatedByUserId, Date = @Date,Date_footer=@Date_footer, DayOfTheWeek = @DayOfTheWeek, Time = @Time, Facility = @Facility, 
                         Post = @Post, TypeOfIncident = @TypeOfIncident, ReportPreparedBy = @ReportPreparedBy, Title = @Title, Signature = @Signature, 
                         PagesInReport = @PagesInReport, PageNumber = @PageNumber, PersonsInvolved = @PersonsInvolved, 
                         BriefDescriptionInformationOnAdditionalPage = @BriefDescriptionInformationOnAdditionalPage, 
                         EmergencyInformationOnAdditionalPage = @EmergencyInformationOnAdditionalPage, InjuriesInformationOnAdditionalPage = @InjuriesInformationOnAdditionalPage, 
                         ReportReviewedByPrint = @ReportReviewedByPrint, SecurityDirectorPeaceOfficerCorporateOfficer = @SecurityDirectorPeaceOfficerCorporateOfficer, 
                         CreatedDateTime = @CreatedDateTime, BriefDescription = @BriefDescription, EmergencyResponders = @EmergencyResponders, 
                         Discription_CorporateOfficerOnly = @Discription_CorporateOfficerOnly, Guards_ID = @Guards_ID, InjuriesDescription=@InjuriesDescription 
                         WHERE IncidentReportID = @IncidentReportID";
            _connection.Execute(query, incidentReport);
        }

        public List<IncidentReport> GetIncidentReportbyGuardIdList()
        {
            DynamicParameters prams = new DynamicParameters();

            return _connection.Query<IncidentReport>("[SP_IncidentReportbyGuardId]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }


        #endregion

        #region EmployeeViolation
        public IEnumerable<EmployeeViolations> GetEmployeeViolation()
        {
            return _connection.Query<EmployeeViolations>("SELECT * FROM EmployeeViolations");
        }

        public EmployeeViolations GetEmployeeViolationById(int EmployeeViolationID)
        {
            return _connection.QueryFirstOrDefault<EmployeeViolations>("SELECT * FROM EmployeeViolations WHERE EmployeeViolationID = @EmployeeViolationID", new { EmployeeViolationID = EmployeeViolationID });
        }

        public void InsertEmployeeViolation(EmployeeViolations violation)
        {
            string query = "INSERT INTO EmployeeViolations (BranchId, OrganizationId,CreatedByUserProfileId,CreatedDate,GuardId,EmployeeName,Date,Site,Shift,Time,Priority_One, Priority_Two, Priority_Three,Description,SupervisorName,Signature,EmployeeSignature,clientNameWithShift,ClientId,ShiftTypeId) VALUES (@BranchId, @OrganizationId,@CreatedByUserProfileId,@CreatedDate,@GuardId,@EmployeeName,@Date,@Site,@Shift,@Time,@Priority_One,@Priority_Two,@Priority_Three,@Description,@SupervisorName,@Signature,@EmployeeSignature,@clientNameWithShift,@ClientId,@ShiftTypeId)";
            _connection.Execute(query, violation);
        }

        public void UpdateEmployeeViolation(EmployeeViolations violation)
        {
            string query = "UPDATE EmployeeViolations SET BranchId = @BranchId, OrganizationId = @OrganizationId, CreatedByUserProfileId = @CreatedByUserProfileId, CreatedDate = @CreatedDate, GuardId = @GuardId, EmployeeName = @EmployeeName, Date = @Date, Shift = @Shift, Time = @Time,Priority_One = @Priority_One, Priority_Two = @Priority_Two, Priority_Three= @Priority_Three, Description = @Description,SupervisorName = @SupervisorName, Signature = @Signature, EmployeeSignature = @EmployeeSignature ,clientNameWithShift = @clientNameWithShift,ClientId = @ClientId,ShiftTypeId = @ShiftTypeId  WHERE EmployeeViolationID = @EmployeeViolationID";
            _connection.Execute(query, violation);
        }

        #endregion

        #region ShiftTypeModel
        public List<ShiftTypeModel> GetShiftTypeModel()
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("");

            return _connection.Query<ShiftTypeModel>("[GetAllShiftTypesbyname]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion


        //#region SP_EmployeeViolationsList
        //public List<EmployeeViolationDTO> GetSP_EmployeeViolations(int @BranchID)
        //{
        //    DynamicParameters prams = new DynamicParameters();            
        //    prams.Add("@BranchID", BranchID);
        //    return _connection.Query<EmployeeViolationDTO>("[SP_EmployeeViolations]",
        //                                                prams,
        //                                                commandTimeout: 0,
        //                                                commandType: CommandType.StoredProcedure).ToList();
        //}
        //#endregion

        #region SP_vehicleInspectionList
        public List<SP_vehicleInspectionList> GetvehicleInspectionList(int @OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@Id", null);
            return _connection.Query<SP_vehicleInspectionList>("[SP_vehicleInspectionList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        public List<SP_vehicleInspectionList> GetvehicleInspectionbyId(int @OrganizationID, int @BranchID, int @Id)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@Id", null);
            return _connection.Query<SP_vehicleInspectionList>("[SP_vehicleInspectionList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region SP_EmployeeViolationsList
        public List<SP_EmployeeViolations> GetSP_EmployeeViolations(int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchID", BranchID);
            return _connection.Query<SP_EmployeeViolations>("[SP_EmployeeViolations]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetSP_GuardViolations
        public List<SP_GuardViolations> GetSP_GuardViolations(int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchID", BranchID);
            return _connection.Query<SP_GuardViolations>("[SP_GuardViolationsDropdown]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        // SP_vehicleInspectionList
        public List<SP_vehicleInspectionList> GetvehicleInspectionList(int @OrganizationID, int @BranchID, int @Id)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@Id", Id);
            return _connection.Query<SP_vehicleInspectionList>("[SP_vehicleInspectionList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        #region Clients
        public List<ClientsV1> GetAllClientsList(int @OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);

            return _connection.Query<ClientsV1>("[SP_ClientsList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }


        public IEnumerable<Clients> GetClientsList()
        {
            return _connection.Query<Clients>("SELECT * FROM Clients");
        }

        public Clients GetClientById(long Clients_ID)
        {
            return _connection.QueryFirstOrDefault<Clients>("SELECT * FROM Clients WHERE Clients_ID = @Clients_ID", new { Clients_ID = Clients_ID });
        }

        public void InsertClient(Clients client)
        {
            string query = @"INSERT INTO Clients (ClientsType_ID, Title, Email, Phone, ClientCode, City, Address, IsActive, IsDeleted, CNIC, Branch_ID, Organization_ID, AccountID, CreatedBy, CreatedDate, ContactPerson, ContactPersonMobile, Latitude, Longitude,DistanceInMeters,UsersProfile_ID, ClientLogo,ClientNumber,ZipCode,Country,State)
                     VALUES (@ClientsType_ID, @Title, @Email, @Phone, @ClientCode, @City, @Address, @IsActive, @IsDeleted, @CNIC, @Branch_ID, @Organization_ID, @AccountID, @CreatedBy, @CreatedDate, @ContactPerson, @ContactPersonMobile, @Latitude, @Longitude,@DistanceInMeters,@UsersProfile_ID ,@ClientLogo,@ClientNumber,@ZipCode,@Country,@State)";
            _connection.Execute(query, client);
        }

        public void UpdateClient(Clients client)
        {
            string query = @"UPDATE Clients SET 
                        ClientsType_ID = @ClientsType_ID,
                        Title = @Title,
                        Email = @Email,
                        Phone = @Phone,
                        ClientCode = @ClientCode,
                        City = @City,
                        Address = @Address,
                        IsActive = @IsActive,
                        IsDeleted = @IsDeleted,
                        CNIC = @CNIC,
                        Branch_ID = @Branch_ID,
                        Organization_ID = @Organization_ID,
                        AccountID = @AccountID,
                        CreatedBy = @CreatedBy,
                        CreatedDate = @CreatedDate,
                        ContactPerson = @ContactPerson,
                        ContactPersonMobile = @ContactPersonMobile,
                        Latitude = @Latitude,
                        Longitude = @Longitude,
                        DistanceInMeters=@DistanceInMeters,
                        ClientLogo=@ClientLogo,
                        ClientNumber = @ClientNumber,
                        ZipCode=@ZipCode,
                        Country=@Country,
                        State=@State
                    WHERE Clients_ID = @Clients_ID";
            _connection.Execute(query, client);
        }
        #endregion
        #region Patrol
        public IEnumerable<Patrol> GetPatrolList()
        {
            return _connection.Query<Patrol>("SELECT * FROM Patrol");
        }

        public Patrol GetPatrolById(int PatrolID)
        {
            return _connection.QueryFirstOrDefault<Patrol>("SELECT * FROM Patrol WHERE PatrolID = @PatrolID", new { PatrolID = PatrolID });
        }

        public void InsertPatrol(Patrol patrol)
        {
            string query = "INSERT INTO Patrol (GuardID,ClientId,Location,PatrolStartTime,PatrolEndTime,PatrolStatus,Remarks,CreatedAt,UpdatedAt,OrganizationId,BranchId,ClientLocationId,ClientLocationShiftTypeId) VALUES (@GuardID,@ClientId,@Location,@PatrolStartTime,@PatrolEndTime,@PatrolStatus,@Remarks,@CreatedAt,@UpdatedAt,@OrganizationId,@BranchId,@ClientLocationId,@ClientLocationShiftTypeId)";
            _connection.Execute(query, patrol);
        }

        public void UpdatePatrol(Patrol patrol)
        {
            string query = "UPDATE Patrol SET GuardID = @GuardID, ClientId = @ClientId, Location = @Location, PatrolStartTime = @PatrolStartTime, PatrolEndTime = @PatrolEndTime, PatrolStatus = @PatrolStatus, Remarks = @Remarks, CreatedAt = @CreatedAt, UpdatedAt = @UpdatedAt ,OrganizationId=@OrganizationId,BranchId=@BranchId , ClientLocationId=@ClientLocationId , ClientLocationShiftTypeId=@ClientLocationShiftTypeId WHERE PatrolID = @PatrolID";
            _connection.Execute(query, patrol);
        }

        #endregion
        #region PatrolDropdown
        public IEnumerable<PatorlStatus> GetPatrolStatusList()
        {
            return _connection.Query<PatorlStatus>("SELECT * FROM PatorlStatus");
        }
        #endregion
        #region PatrolMovement
        public IEnumerable<PatrolMovement> GetPatrolMovementList()
        {
            return _connection.Query<PatrolMovement>("SELECT * FROM PatrolMovement");
        }

        public PatrolMovement GetPatrolMovementById(int MovementID)
        {
            return _connection.QueryFirstOrDefault<PatrolMovement>("SELECT * FROM PatrolMovement WHERE MovementID = @MovementID", new { MovementID = MovementID });
        }

        public void InsertPatrolMovement(PatrolMovement patrolMovement)
        {
            string query = "INSERT INTO PatrolMovement (PatrolID,GuardID,Timestamp,Latitude,Longitude,Remarks) VALUES (@PatrolID,@GuardID,@Timestamp,@Latitude,@Longitude,@Remarks)";
            _connection.Execute(query, patrolMovement);
        }

        #endregion

        public List<sp_getSupervisorsByOrgandBranch> sp_getSupervisorsByOrgandBranch(int @OrganizationID, int @BranchID, int @GuardsType_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@Organization_ID", OrganizationID);
            prams.Add("@Branch_ID", BranchID);
            prams.Add("@@GuardsType_ID ", @GuardsType_ID);
            return _connection.Query<sp_getSupervisorsByOrgandBranch>("[sp_getSupervisorsByOrgandBranch]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        #region PatrolWithGuardInfoList
        public List<PatrolWithGuardInfo> GetPatrolWithGuardInfoList(int BranchId, int OrganizationId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchId", BranchId);
            prams.Add("@OrganizationId", OrganizationId);
            return _connection.Query<PatrolWithGuardInfo>(
                        "[PatrolWithGuardInfo]",
                        prams,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
        }
        #endregion

        //#region
        //public List<SupervisorRouteSheet> GetAttendanceReportList(int @OrganizationID, int @BranchID, int assignmentType, int shiftType, DateTime dateTo, DateTime dateFrom)
        //{
        //    DynamicParameters prams = new DynamicParameters();
        //    prams.Add("@OrganizationID", OrganizationID);
        //    prams.Add("@BranchID", BranchID);
        //    prams.Add("@assignmentType", assignmentType);
        //    prams.Add("@shiftType", shiftType);
        //    prams.Add("@dateTo", dateTo);
        //    prams.Add("@dateFrom", dateFrom);
        //    return _connection.Query<SupervisorRouteSheet>("[AttendanceReportV2]",
        //                                                prams,
        //                                                commandTimeout: 0,
        //                                                commandType: CommandType.StoredProcedure).ToList();
        //}
        //#endregion

        #region SP_funeral_leave


        public SP_funeral_leave GetSP_Funeral_Leaves(int GuardsLeave_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardsLeave_ID", GuardsLeave_ID);

            return _connection.QueryFirstOrDefault<SP_funeral_leave>("[SP_funeral_leave]",
                                                                     prams,
                                                                     commandTimeout: 0,
                                                                     commandType: CommandType.StoredProcedure);
        }

        #endregion

        public List<SupervisorRouteSheetReport> GetSupervisorRouteSheet(DateTime dateFrom, DateTime dateTo, int shiftType, int assignmentType, int organizationID, int branchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@dateFrom", dateFrom);
            prams.Add("@dateTo", dateTo);
            prams.Add("@shiftType", shiftType);
            prams.Add("@assignmentType", assignmentType);
            prams.Add("@OrganizationID", organizationID);
            prams.Add("@BranchID", branchID);

            return _connection.Query<SupervisorRouteSheetReport>("[sp_GetSupervisorRouteSheet]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ClientShiftLocation_Dropdown> GetClientShiftLocation_Dropdown(int ClientsID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientsID", ClientsID);


            return _connection.Query<ClientShiftLocation_Dropdown>("[usp_ClientLocationShiftType]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }

        #region GetSP_PatrolWithMovementList
        public List<SP_PatrolWithMovement> GetSP_PatrolWithMovementList(int @PatrolID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@PatrolID", PatrolID);
            return _connection.Query<SP_PatrolWithMovement>("[SP_PatrolWithMovement]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region UpdateMyInformation
        public void UpdateMyInformation(int clientId, decimal latitude, decimal longitude, float distanceInMeters, string address, string phone)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientID", clientId);
            prams.Add("@Latitude", latitude);
            prams.Add("@Longitude", longitude);
            prams.Add("@DistanceInMeters", distanceInMeters);
            prams.Add("@Address", address);
            prams.Add("@Phone", phone);

            _connection.Execute("SP_UpdateMyInformation", prams, commandType: CommandType.StoredProcedure);
        }
        #endregion

        #region Departments

        public IEnumerable<SSS.Repo.Model.DepartmentDTO> GetDepartmentsList()
        {
            return _connection.Query<SSS.Repo.Model.DepartmentDTO>("SELECT * FROM Departments");
        }

        public SSS.Repo.Model.DepartmentDTO GetDepartmentsByID(int Department_ID)
        {
            return _connection.QueryFirstOrDefault<SSS.Repo.Model.DepartmentDTO>("SELECT * FROM Departments WHERE Department_ID = @Department_ID", new { Department_ID = Department_ID });
        }

        public void InsertDepartments(SSS.Repo.Model.DepartmentDTO departments)
        {

            string query = "INSERT INTO Departments (Name, OrganizationID, BranchID,PolicyID) VALUES (@Name, @OrganizationID, @BranchID,@PolicyID)";
            _connection.Execute(query, departments);
        }

        public void UpdateDepartments(SSS.Repo.Model.DepartmentDTO departments)
        {
            string query = "UPDATE Departments SET Name = @Name  WHERE Department_ID =@Department_ID";
            _connection.Execute(query, departments);
        }
        #endregion

        #region GetUserProfileStaffList
        public List<UserProfileStaffList> GetUserProfileStaffList(int @OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            return _connection.Query<UserProfileStaffList>("[UserProfileStaffList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region UsersProfileV1
        public IEnumerable<UsersProfileV1> GetUsersProfileList()
        {
            return _connection.Query<UsersProfileV1>("SELECT * FROM UsersProfile");
        }

        public UsersProfileV1 GetUsersProfileById(int UsersProfile_ID)
        {
            return _connection.QueryFirstOrDefault<UsersProfileV1>("SELECT * FROM UsersProfile WHERE UsersProfile_ID = @UsersProfile_ID", new { UsersProfile_ID = UsersProfile_ID });
        }

        public void InsertUsersProfile(UsersProfileV1 users)
        {
            string query = "INSERT INTO UsersProfile (UsersProfileType_ID,UsersProfileStatus_ID,UserName,FatherName,ProfileCode,Email,Password,Gender,Address,City,Phone,MobileNumber,DateOfBirth,ProfilePhoto,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,Note,IsDeleted,Branch_ID,Organization_ID,Account_ID,DepartmentId) " + "VALUES (@UsersProfileType_ID,@UsersProfileStatus_ID,@UserName,@FatherName,@ProfileCode,@Email,@Password,@Gender,@Address,@City,@Phone,@MobileNumber,@DateOfBirth,@ProfilePhoto,@CreatedDate,@CreatedBy,@ModifiedDate,@ModifiedBy,@Note,@IsDeleted,@Branch_ID,@Organization_ID,@Account_ID,@DepartmentId)";
            _connection.Execute(query, users);
        }

        public void UpdateUsersProfile(UsersProfileV1 users)
        {
            string query = "UPDATE UsersProfile SET UsersProfileType_ID = @UsersProfileType_ID, UsersProfileStatus_ID = @UsersProfileStatus_ID, UserName = @UserName, FatherName = @FatherName, ProfileCode = @ProfileCode, Email = @Email, Password = @Password, Gender = @Gender, Address = @Address, City = @City, Phone = @Phone, MobileNumber = @MobileNumber, DateOfBirth = @DateOfBirth, ProfilePhoto = @ProfilePhoto, CreatedDate = @CreatedDate, CreatedBy = @CreatedBy, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, Note = @Note, IsDeleted = @IsDeleted, Branch_ID = @Branch_ID, Organization_ID = @Organization_ID, Account_ID = @Account_ID, DepartmentId = @DepartmentId  WHERE UsersProfile_ID = @UsersProfile_ID";
            _connection.Execute(query, users);
        }

        #endregion

        #region ClientsLocations
        public IEnumerable<ClientsLocations> GetClientsLocationsList(int Organization_ID, int Branch_ID)
        {
            return _connection.Query<ClientsLocations>(" SELECT c.Clients_ID,cl.ClientsLocationId, c.Title as ClientName,cl.Name,cl.Latitude,cl.Longitude,cl.DistanceInMeters,c.Organization_ID as OrganizationID,c.Branch_ID as BranchID , cl.FirstName, cl.LastName ,cl.Email , cl.Phone, cl.Whatsapp,cl.MobileNumber,cl.PoliceStationId    FROM ClientsLocations cl inner join Clients c on c.Clients_ID=cl.Clients_ID where c.Organization_ID=@Organization_ID and c.Branch_ID=@Branch_ID  ", new { Organization_ID = Organization_ID, Branch_ID = Branch_ID });
        }

        public ClientsLocations GetClientsLocationsById(int ClientsLocationId)
        {
            return _connection.QueryFirstOrDefault<ClientsLocations>("SELECT * FROM ClientsLocations WHERE ClientsLocationId = @ClientsLocationId", new { ClientsLocationId = ClientsLocationId });
        }

        public void InsertClientsLocations(ClientsLocations clients)
        {
            string query = "INSERT INTO ClientsLocations (Clients_ID,Name,StartTime,EndTime,Latitude,Longitude,DistanceInMeters,OrganizationID,BranchID,FirstName,LastName,Email,Phone,Whatsapp,MobileNumber,PoliceStationId) " + "VALUES (@Clients_ID,@Name,@StartTime,@EndTime,@Latitude,@Longitude,@DistanceInMeters,@OrganizationID,@BranchID,@FirstName,@LastName,@Email,@Phone,@Whatsapp,@MobileNumber,@PoliceStationId)";
            _connection.Execute(query, clients);
        }

        public void UpdateClientsLocations(ClientsLocations clients)
        {
            string query = "UPDATE ClientsLocations SET Clients_ID = @Clients_ID, Name = @Name, StartTime=@StartTime, EndTime=@EndTime, Latitude = @Latitude , Longitude = @Longitude , DistanceInMeters = @DistanceInMeters , FirstName = @FirstName, LastName = @LastName , Email = @Email , Phone=@Phone , Whatsapp = @Whatsapp , MobileNumber = @MobileNumber, PoliceStationId = @PoliceStationId  WHERE ClientsLocationId = @ClientsLocationId";
            _connection.Execute(query, clients);
        }




        public long UpsertClientsLocation(ClientsLocations clientsLocation)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@ClientsLocationId", clientsLocation.ClientsLocationId, DbType.Int64);
            parameters.Add("@Clients_ID", clientsLocation.Clients_ID, DbType.Int64);
            parameters.Add("@Name", clientsLocation.Name, DbType.String);
            parameters.Add("@Latitude", clientsLocation.Latitude, DbType.Decimal);
            parameters.Add("@Longitude", clientsLocation.Longitude, DbType.Decimal);
            parameters.Add("@DistanceInMeters", clientsLocation.DistanceInMeters, DbType.Single);
            parameters.Add("@OrganizationID", clientsLocation.OrganizationID, DbType.Int32);
            parameters.Add("@BranchID", clientsLocation.BranchID, DbType.Int32);
            parameters.Add("@FirstName", clientsLocation.FirstName, DbType.String);
            parameters.Add("@LastName", clientsLocation.LastName, DbType.String);
            parameters.Add("@Email", clientsLocation.Email, DbType.String);
            parameters.Add("@Phone", clientsLocation.Phone, DbType.String);
            parameters.Add("@Whatsapp", clientsLocation.Whatsapp, DbType.String);
            parameters.Add("@MobileNumber", clientsLocation.MobileNumber, DbType.String);
            parameters.Add("@PoliceStationId", clientsLocation.PoliceStationId, DbType.Int32);
            return _connection.QuerySingle<long>(
                "[dbo].[UpsertClientsLocation]",
                parameters,
                commandType: CommandType.StoredProcedure
            );

        }




        #endregion

        #region SP_funeral_leave


        public SP_funeral_leave Get_Funeral_Leave(int GuardsLeave_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardsLeave_ID", GuardsLeave_ID);

            return _connection.QueryFirstOrDefault<SP_funeral_leave>("[SP_funeral_leave]",
                                                                     prams,
                                                                     commandTimeout: 0,
                                                                     commandType: CommandType.StoredProcedure);
        }

        #endregion

        #region SP_GuardDetailbyId

        public long InsertGuardAndReturnID(SP_GuardDetailbyId guard)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@GuardsType_ID", guard.GuardsType_ID);
            parameters.Add("@GuardsStatus_ID", guard.GuardsStatus_ID);
            parameters.Add("@GuardName", guard.GuardName);
            parameters.Add("@IdCardNumber", guard.IdCardNumber);
            parameters.Add("@FatherName", guard.FatherName);
            parameters.Add("@Phone", guard.Phone);
            parameters.Add("@Gender", guard.Gender);
            parameters.Add("@GuardCode", guard.GuardCode);
            parameters.Add("@Pay", guard.Pay);
            parameters.Add("@JoiningDate", ParseNullableDate(guard.JoiningDate)); // Ensure only date part is passed
            parameters.Add("@PostOffice", guard.PostOffice);
            parameters.Add("@Tehsil", guard.Tehsil);
            parameters.Add("@District", guard.District);
            parameters.Add("@PoliceStation", guard.PoliceStation);
            parameters.Add("@LambardarVerification", guard.LambardarVerification);
            parameters.Add("@PoliceStationVerification", guard.PoliceStationVerification);
            parameters.Add("@SupervisorReport", guard.SupervisorReport);
            parameters.Add("@Photo", guard.Photo);
            //   parameters.Add("@CreatedDate", guard.CreatedDate);
            parameters.Add("@SupervisorName", guard.SupervisorName);
            parameters.Add("@NameOfWitness", guard.NameOfWitness);
            parameters.Add("@WitnessCNIC", guard.WitnessCNIC);
            parameters.Add("@WitnessContactNo", guard.WitnessContactNo);
            parameters.Add("@IsDeleted", guard.IsDeleted);
            parameters.Add("@Branch_ID", guard.Branch_ID);
            parameters.Add("@Organization_ID", guard.Organization_ID);
            parameters.Add("@EubiRate", guard.EubiRate);
            parameters.Add("@PessiRate", guard.PessiRate);
            parameters.Add("@Account_ID", guard.Account_ID);
            parameters.Add("@DateOfBirth", guard.DateOfBirth); // Ensure only date part is passed
            parameters.Add("@CreatedBy", guard.CreatedBy);
            parameters.Add("@ModifiedBy", 1);
            //     parameters.Add("@ModifiedDate", DateTime.Now);
            parameters.Add("@CurrentAddress", guard.CurrentAddress);
            parameters.Add("@PermanentAddress", guard.PermanentAddress);
            parameters.Add("@Religion", guard.Religion);
            //   parameters.Add("@ExitDate", guard.ExitDate?.Date); // Ensure only date part is passed
            parameters.Add("@IsExit", guard.IsExit);
            parameters.Add("@UsersProfile_ID", guard.UsersProfile_ID);
            parameters.Add("@SecurityLicenseExpiry", guard.SecurityLicenseExpiry); // Ensure only date part is passed
            parameters.Add("@SocialSecurityNumber", guard.SocialSecurityNumber);
            parameters.Add("@Form_I9", guard.Form_I9);
            parameters.Add("@Form_W4", guard.Form_W4);
            parameters.Add("@SalaryType", guard.SalaryType);
            parameters.Add("@FirstName", guard.FirstName);
            parameters.Add("@LastName", guard.LastName);
            parameters.Add("@IsSupervisor ", guard.IsSupervisor);
            parameters.Add("@LeavePolicyId", guard.LeavePolicyId);
            parameters.Add("@Designation", guard.Designation);
            parameters.Add("@Department", guard.Department);
            parameters.Add("@NewGuards_ID", dbType: DbType.Int64, direction: ParameterDirection.Output);

            _connection.Execute("InsertGuardAndReturnID", parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<long>("@NewGuards_ID");

        }
        public void UpdateGuardDetails(SP_GuardDetailbyId guard)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Guards_ID", guard.Guards_ID);
            parameters.Add("@GuardsType_ID", guard.GuardsType_ID);
            parameters.Add("@GuardsStatus_ID", guard.GuardsStatus_ID);
            parameters.Add("@GuardName", guard.GuardName);
            parameters.Add("@IdCardNumber", guard.IdCardNumber);
            parameters.Add("@FatherName", guard.FatherName);
            parameters.Add("@Phone", guard.Phone);
            parameters.Add("@Gender", guard.Gender);
            parameters.Add("@GuardCode", guard.GuardCode);
            parameters.Add("@Pay", guard.Pay);

            parameters.Add("@PostOffice", guard.PostOffice);
            parameters.Add("@Tehsil", guard.Tehsil);
            parameters.Add("@District", guard.District);
            parameters.Add("@PoliceStation", guard.PoliceStation);
            parameters.Add("@LambardarVerification", guard.LambardarVerification);
            parameters.Add("@PoliceStationVerification", guard.PoliceStationVerification);
            parameters.Add("@SupervisorReport", guard.SupervisorReport);
            parameters.Add("@Photo", guard.Photo);
            parameters.Add("@SupervisorName", guard.SupervisorName);
            parameters.Add("@NameOfWitness", guard.NameOfWitness);
            parameters.Add("@WitnessCNIC", guard.WitnessCNIC);
            parameters.Add("@WitnessContactNo", guard.WitnessContactNo);
            parameters.Add("@IsDeleted", guard.IsDeleted);
            parameters.Add("@Branch_ID", guard.Branch_ID);
            parameters.Add("@Organization_ID", guard.Organization_ID);
            parameters.Add("@EubiRate", guard.EubiRate);
            parameters.Add("@PessiRate", guard.PessiRate);
            parameters.Add("@Account_ID", guard.Account_ID);
            parameters.Add("@DateOfBirth", guard.DateOfBirth);
            parameters.Add("@ModifiedBy", "28");
            //    parameters.Add("@ModifiedDate", DateTime.Now);
            parameters.Add("@CurrentAddress", guard.CurrentAddress);
            parameters.Add("@PermanentAddress", guard.PermanentAddress);
            parameters.Add("@Religion", guard.Religion);
            //     parameters.Add("@ExitDate", guard.ExitDate);
            parameters.Add("@IsExit", guard.IsExit);
            parameters.Add("@UsersProfile_ID", guard.UsersProfile_ID);
            parameters.Add("@SecurityLicenseExpiry", guard.SecurityLicenseExpiry);
            parameters.Add("@SocialSecurityNumber", guard.SocialSecurityNumber);

            parameters.Add("@Form_I9", guard.Form_I9);

            parameters.Add("@Form_W4", guard.Form_W4);
            parameters.Add("@SalaryType", guard.SalaryType);
            parameters.Add("@FirstName", guard.FirstName);
            parameters.Add("@LastName", guard.LastName);
            parameters.Add("@IsSupervisor ", guard.IsSupervisor);
            parameters.Add("@LeavePolicyId", guard.LeavePolicyId);
            parameters.Add("@Designation", guard.Designation);
            parameters.Add("@Department", guard.Department);



            _connection.Execute("dbo.UpdateGuardDetails", parameters, commandType: CommandType.StoredProcedure);

        }
        public IEnumerable<GetSystemAlerts> GetGuardMessges(int Guards_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardID", Guards_ID);
            return _connection.Query<GetSystemAlerts>("GetSystemAlertsByClient",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure);
        }

        public SP_GuardDetailbyId GetGuardDetailbyIds(int Guards_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardID", Guards_ID);
            return _connection.QueryFirstOrDefault<SP_GuardDetailbyId>("GetGuardDetailsByID",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure);
        }
        #endregion

        #region Client Leave List
        public List<ClientLeaveList> GetClientLeaveList(int UsersProfile_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@UsersProfile_ID", UsersProfile_ID);


            var result = _connection.Query<ClientLeaveList>("GetClientLeaveList",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();

            return result;
        }
        #endregion

        #region
        public List<ClientScheduledMasterAndDetailList> GetClientScheduledMasterAndDetailList(long UsersProfile_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@UsersProfile_ID", UsersProfile_ID);
            return _connection.Query<ClientScheduledMasterAndDetailList>("[ClientScheduledMasterAndDetailList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }


        public ScheduledDetailByID  ScheduleDetailsByScheduleDetailId(int ScheduleDetailId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ScheduleDetailId", ScheduleDetailId);
            return _connection.Query<ScheduledDetailByID>("[ScheduleDetailsByScheduleDetailId]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).FirstOrDefault();
        }
        public List<ClientScheduledDetail> GetScheduledDetailList(long Clients_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@Clients_ID", Clients_ID);
            return _connection.Query<ClientScheduledDetail>("[ClientScheduledDetailList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        public List<ClientScheduledDetail> GetClientScheduledDetailList(long Clients_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@Clients_ID", Clients_ID);
            return _connection.Query<ClientScheduledDetail>("[ClientScheduledDetailList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        //public List<usp_AttendanceMastersAndDetails> GetAttendanceMastersAndDetails(int organizationId, int branchId, long userProfileId)
        //{
        //    var prams = new DynamicParameters();
        //    prams.Add("@Organization_ID", organizationId, DbType.Int32);
        //    prams.Add("@Branch_ID", branchId, DbType.Int32);
        //    prams.Add("@UsersProfile_ID", userProfileId, DbType.Int64);
        //    return _connection.Query<usp_AttendanceMastersAndDetails>("[usp_AttendanceMastersAndDetails]",
        //                                                        prams,
        //                                                        commandTimeout: 0,
        //                                                        commandType: CommandType.StoredProcedure).ToList();
        //}

        #endregion

        #region Clients Locations
        public IEnumerable<ClientsLocation> GetAllClientsLocations(int loginUserID)
        {

            string sql = "SELECT * FROM ClientsLocations";
            return _connection.Query<ClientsLocation>(sql);

        }

        public ClientsLocation GetClientsLocationById(long clientsLocationId)
        {

            string sql = "SELECT * FROM ClientsLocations WHERE ClientsLocationId = @Id";
            return _connection.QuerySingleOrDefault<ClientsLocation>(sql, new { Id = clientsLocationId });

        }

        public void InsertClientsLocation(ClientsLocation location)
        {

            string sql = @"INSERT INTO ClientsLocations (Clients_ID, Name,StartTime,EndTime, Latitude, Longitude, DistanceInMeters, OrganizationID, BranchID)
                       VALUES (@Clients_ID, @Name,@StartTime,@EndTime, @Latitude, @Longitude, @DistanceInMeters, @OrganizationID, @BranchID)";
            _connection.Execute(sql, location);

        }

        public void UpdateClientsLocation(ClientsLocation location)
        {

            string sql = @"UPDATE ClientsLocations
                       SET Clients_ID = @Clients_ID,
                           Name = @Name,
                           StartTime=@StartTime,
                           EndTime=@EndTime,
                           Latitude = @Latitude,
                           Longitude = @Longitude,
                           DistanceInMeters = @DistanceInMeters,
                           OrganizationID = @OrganizationID,
                           BranchID = @BranchID
                       WHERE ClientsLocationId = @ClientsLocationId";
            _connection.Execute(sql, location);

        }

        #endregion

        #region
        public List<ClientsLocation> GetClientsLocations(int organizationID, int branchID, int ClientId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", organizationID);
            prams.Add("@BranchID", branchID);
            prams.Add("@ClientId", ClientId);

            return _connection.Query<ClientsLocation>("[GetClientsLocations]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region Guards Emai,Phone Validation
        public bool CheckIfFieldExists(string field, string value)
        {
            bool isFieldUsed = false;

            // Ensure _connection is initialized and opened if necessary
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            using (var command = new SqlCommand("CheckIfFieldExists", (SqlConnection)_connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Field", field);
                command.Parameters.AddWithValue("@Value", value);

                isFieldUsed = (bool)command.ExecuteScalar();
            }

            return isFieldUsed;
        }


        #endregion

        #region Client Emai,Phone Validation
        public bool ClientCheckIfFieldExists(string field, string value)
        {
            bool isFieldUsed = false;

            // Ensure _connection is initialized and opened if necessary
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            using (var command = new SqlCommand("CLientCheckIfFieldExists", (SqlConnection)_connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Field", field);
                command.Parameters.AddWithValue("@Value", value);

                isFieldUsed = (bool)command.ExecuteScalar();
            }

            return isFieldUsed;
        }


        public bool UsersCheckIfFieldExists(string field, string value)
        {
            bool isFieldUsed = false;

            // Ensure _connection is initialized and opened if necessary
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            using (var command = new SqlCommand("UserCheckIfFieldExists", (SqlConnection)_connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Field", field);
                command.Parameters.AddWithValue("@Value", value);

                isFieldUsed = (bool)command.ExecuteScalar();
            }

            return isFieldUsed;
        }


        #endregion

        #region Clients Contract
        public IEnumerable<Repo.Model.ClientsContract> GetAllClientsContracts()
        {

            string query = "SELECT * FROM ClientsContract";
            return _connection.Query<Repo.Model.ClientsContract>(query).ToList();

        }

        public Repo.Model.ClientsContract GetClientsContractById(int id)
        {

            string query = "SELECT * FROM ClientsContract WHERE Clients_Contract_ID = @Id";
            return _connection.QuerySingleOrDefault<Repo.Model.ClientsContract>(query, new { Id = id });

        }

        public int CreateClientsContract(Repo.Model.ClientsContract contract)
        {

            string query = @"INSERT INTO ClientsContract
                        ([UsersProfile_ID], [Clients_ID], [ContractStatus_ID], [StartingDate], [EndingDate], [CreatedDate], [HoursRequired], [UploadCopy], [NumberOfGuardsInNight], [NumberOfGuardsInDay], [Remarks], [CivilMaleGuardRateDay], [NoOfCivilMaleGuardDay], [SupervisorMaleGuardRateDay], [NoOfSupervisorMaleGuardDay], [ArmyMaleGuardRateDay], [NoOfArmyMaleGuardDay], [CivilFemaleGuardRateDay], [NoOfCivilFemaleGuardDay], [SupervisorFemaleGuardRateDay], [NoOfSupervisorFemaleGuardDay], [ArmyFemaleGuardRateDay], [NoOfArmyFemaleGuardDay], [CivilMaleGuardRateNight], [NoOfCivilMaleGuardNight], [SupervisorMaleGuardRateNight], [NoOfSupervisorMaleGuardNight], [ArmyMaleGuardRateNight], [NoOfArmyMaleGuardNight], [CivilFemaleGuardRateNight], [NoOfCivilFemaleGuardNight], [SupervisorFemaleGuardRateNight], [NoOfSupervisorFemaleGuardNight], [ArmyFemaleGuardRateNight], [NoOfArmyFemaleGuardNight], [WithHoldTax], [GST], [OrganizationID], [BranchID], [TaxType], [FederalTax], [StateTax], [CityTax])
                        VALUES
                        (@UsersProfile_ID, @Clients_ID, @ContractStatus_ID, @StartingDate, @EndingDate, @CreatedDate, @HoursRequired, @UploadCopy, @NumberOfGuardsInNight, @NumberOfGuardsInDay, @Remarks, @CivilMaleGuardRateDay, @NoOfCivilMaleGuardDay, @SupervisorMaleGuardRateDay, @NoOfSupervisorMaleGuardDay, @ArmyMaleGuardRateDay, @NoOfArmyMaleGuardDay, @CivilFemaleGuardRateDay, @NoOfCivilFemaleGuardDay, @SupervisorFemaleGuardRateDay, @NoOfSupervisorFemaleGuardDay, @ArmyFemaleGuardRateDay, @NoOfArmyFemaleGuardDay, @CivilMaleGuardRateNight, @NoOfCivilMaleGuardNight, @SupervisorMaleGuardRateNight, @NoOfSupervisorMaleGuardNight, @ArmyMaleGuardRateNight, @NoOfArmyMaleGuardNight, @CivilFemaleGuardRateNight, @NoOfCivilFemaleGuardNight, @SupervisorFemaleGuardRateNight, @NoOfSupervisorFemaleGuardNight, @ArmyFemaleGuardRateNight, @NoOfArmyFemaleGuardNight, @WithHoldTax, @GST, @OrganizationID, @BranchID, @TaxType, @FederalTax, @StateTax, @CityTax); SELECT SCOPE_IDENTITY()";
            //  _connection.Execute(query, contract);


            //vehicleInspectionReport.CreatedDate = DateTime.Now;
            //vehicleInspectionReport.Date = DateTime.Now;
            //string query = @"INSERT INTO VehicleInspectionReport 
            //        (OrganizationID, BranchID, CreatedByUserProfileID, CreatedDate, Date, Tour, PlateNo, BeginningMileage, EndingMileage, DriverSignature, DriverName, SupervisorSignature, SupervisorName, EmployeeName, Guards_ID,Supervisor_Id) 
            //        VALUES 
            //        (@OrganizationID, @BranchID, @CreatedByUserProfileID, @CreatedDate, @Date, @Tour, @PlateNo, @BeginningMileage, @EndingMileage, @DriverSignature, @DriverName, @SupervisorSignature, @SupervisorName, @EmployeeName, @Guards_ID,@Supervisor_Id);
            //        SELECT SCOPE_IDENTITY()";

            //// Execute the query and retrieve the primary key
            int primaryKey = _connection.QuerySingleOrDefault<int>(query, contract);

            return primaryKey;


        }

        public void UpdateClientsContract(Repo.Model.ClientsContract contract)
        {
            //Repo.Model.ClientsContract 

            string query = @"UPDATE ClientsContract
                        SET [UsersProfile_ID] = @UsersProfile_ID,
                            [Clients_ID] = @Clients_ID,
                            [ContractStatus_ID] = @ContractStatus_ID,
                            [StartingDate] = @StartingDate,
                            [EndingDate] = @EndingDate,
                            [CreatedDate] = @CreatedDate,
                            [HoursRequired] = @HoursRequired,
                            [UploadCopy] = @UploadCopy,
                            [NumberOfGuardsInNight] = @NumberOfGuardsInNight,
                            [NumberOfGuardsInDay] = @NumberOfGuardsInDay,
                            [Remarks] = @Remarks,
                            [CivilMaleGuardRateDay] = @CivilMaleGuardRateDay,
                            [NoOfCivilMaleGuardDay] = @NoOfCivilMaleGuardDay,
                            [SupervisorMaleGuardRateDay] = @SupervisorMaleGuardRateDay,
                            [NoOfSupervisorMaleGuardDay] = @NoOfSupervisorMaleGuardDay,
                            [ArmyMaleGuardRateDay] = @ArmyMaleGuardRateDay,
                            [NoOfArmyMaleGuardDay] = @NoOfArmyMaleGuardDay,
                            [CivilFemaleGuardRateDay] = @CivilFemaleGuardRateDay,
                            [NoOfCivilFemaleGuardDay] = @NoOfCivilFemaleGuardDay,
                            [SupervisorFemaleGuardRateDay] = @SupervisorFemaleGuardRateDay,
                            [NoOfSupervisorFemaleGuardDay] = @NoOfSupervisorFemaleGuardDay,
                            [ArmyFemaleGuardRateDay] = @ArmyFemaleGuardRateDay,
                            [NoOfArmyFemaleGuardDay] = @NoOfArmyFemaleGuardDay,
                            [CivilMaleGuardRateNight] = @CivilMaleGuardRateNight,
                            [NoOfCivilMaleGuardNight] = @NoOfCivilMaleGuardNight,
                            [SupervisorMaleGuardRateNight] = @SupervisorMaleGuardRateNight,
                            [NoOfSupervisorMaleGuardNight] = @NoOfSupervisorMaleGuardNight,
                            [ArmyMaleGuardRateNight] = @ArmyMaleGuardRateNight,
                            [NoOfArmyMaleGuardNight] = @NoOfArmyMaleGuardNight,
                            [CivilFemaleGuardRateNight] = @CivilFemaleGuardRateNight,
                            [NoOfCivilFemaleGuardNight] = @NoOfCivilFemaleGuardNight,
                            [SupervisorFemaleGuardRateNight] = @SupervisorFemaleGuardRateNight,
                            [NoOfSupervisorFemaleGuardNight] = @NoOfSupervisorFemaleGuardNight,
                            [ArmyFemaleGuardRateNight] = @ArmyFemaleGuardRateNight,
                            [NoOfArmyFemaleGuardNight] = @NoOfArmyFemaleGuardNight,
                            [WithHoldTax] = @WithHoldTax,
                            [GST] = @GST,
                            [OrganizationID] = @OrganizationID,
                            [BranchID] = @BranchID,
                            [TaxType] = @TaxType,
                            [FederalTax] = @FederalTax,
                            [StateTax] = @StateTax,
                            [CityTax] = @CityTax                            
                        WHERE [Clients_Contract_ID] = @Clients_Contract_ID";
            _connection.Execute(query, contract);

        }

        #endregion

        #region Clients Location ShiftType

        public IEnumerable<ClientsLocationShiftType> GetAllClientsLocationShiftType()
        {
            string query = "SELECT * FROM ClientsLocationShiftTypes";
            return _connection.Query<ClientsLocationShiftType>(query).ToList();

        }

        public ClientsLocationShiftType GetClientsLocationShiftTypeById(byte ClientsLocationShiftType_ID)
        {
            string query = "SELECT * FROM ClientsLocationShiftTypes WHERE ClientsLocationShiftType_ID = @ClientsLocationShiftType_ID";
            return _connection.Query<ClientsLocationShiftType>(query, new { ClientsLocationShiftType_ID = ClientsLocationShiftType_ID }).FirstOrDefault();

        }
        public ClientsLocationShiftType ClientShiftsTypeById(int ClientsLocationShiftType_ID)
        {

            string query = "SELECT * FROM ClientsLocationShiftTypes WHERE ClientsLocationShiftType_ID = @ClientsLocationShiftType_ID";
            return _connection.QuerySingleOrDefault<ClientsLocationShiftType>(query, new { ClientsLocationShiftType_ID = ClientsLocationShiftType_ID });
        }
        public void InsertClientsLocationShiftType(ClientsLocationShiftType shiftType)
        {
            string query = @"INSERT INTO ClientsLocationShiftTypes ( Clients_ID, ClientsLocationId, Title, ShiftStartTime, ShiftEndTime )
                             VALUES( @Clients_ID, @ClientsLocationId, @Title, @ShiftStartTime, @ShiftEndTime)";
            _connection.Execute(query, shiftType);

        }

        public void UpdateClientsLocationShiftType(ClientsLocationShiftType shiftType)
        {
            string query = @"UPDATE ClientsLocationShiftTypes SET 
                             Clients_ID = @Clients_ID, 
                             ClientsLocationId = @ClientsLocationId, 
                             Title = @Title, 
                             ShiftStartTime = @ShiftStartTime, 
                             ShiftEndTime = @ShiftEndTime
                            
                             WHERE ClientsLocationShiftType_ID = @ClientsLocationShiftType_ID";
            _connection.Execute(query, shiftType);
        }




        public List<ClientsLocationShiftDTO> GetShiftTypesList(int BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchID", BranchID);

            return _connection.Query<ClientsLocationShiftDTO>("[GetClientsLocationShiftList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }

        #endregion

        #region User Credential
        public List<UserCredential> GetUserCredentialList(int organizationID, int BranchID)
        {


            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", organizationID);
            prams.Add("@BranchID", BranchID);
            return _connection.Query<UserCredential>("[GetUserCredentials]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();

        }
        #endregion

        #region SystemNotification

        public List<SystemNotificationDTO> GetSystemNotification()
        {
            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<SystemNotificationDTO>("[GetSystemNotification]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }

        public IEnumerable<SystemNotification> SystemNotification()
        {
            return _connection.Query<SystemNotification>("SELECT * FROM SystemNotifications");
        }

        public SystemNotification GetSystemNotificationByID(int ID)
        {
            return _connection.QueryFirstOrDefault<SystemNotification>("SELECT * FROM SystemNotifications WHERE SystemNotificationID = @SystemNotificationID", new { ID = ID });
        }

        public void InsertSystemNotification(SystemNotification systemnotification)
        {

            string query = @"
        INSERT INTO SystemNotifications (
            OrganizationID, BranchID, CreatedByUserId,  AssignedToUserId, Message, NotificationType, CreateDateTime) 
    VALUES (@OrganizationID, @BranchID, @CreatedByUserId, @AssignedToUserId, @Message,   @NotificationType, @CreateDateTime)";
            _connection.Execute(query, systemnotification);
        }

        public void UpdateSystemNotification(SystemNotification systemnotification)
        {

            string query = @"
        UPDATE SystemNotifications SET 
            OrganizationID = @OrganizationID, BranchID = @BranchID, CreatedByUserId = @CreatedByUserId,
            AssignedToUserId = @AssignedToUserId, Message = @Message, 
            NotificationType = @NotificationType, CreateDateTime = @CreateDateTime 
             WHERE SystemNotificationID = @SystemNotificationID";
            _connection.Execute(query, systemnotification);
        }

        #endregion

        #region Testimonial
        public IEnumerable<Testimonial> GetTestimonialsList()
        {
            return _connection.Query<Testimonial>("SELECT * FROM Testimonial");
        }

        public Testimonial GetTestimonialById(int TestimonialId)
        {
            return _connection.QueryFirstOrDefault<Testimonial>("SELECT * FROM Testimonial WHERE TestimonialId = @TestimonialId", new { TestimonialId = TestimonialId });
        }

        public void InsertTestimonial(Testimonial testimonial)
        {
            string query = "INSERT INTO Testimonial (Name, Role, Message, ImageURL) VALUES (@Name, @Role, @Message, @ImageURL)";
            _connection.Execute(query, testimonial);
        }

        public void UpdateTestimonial(Testimonial testimonial)
        {
            string query = "UPDATE Testimonial SET Name = @Name, Role = @Role, Message = @Message, ImageURL = @ImageURL WHERE TestimonialId = @TestimonialId";
            _connection.Execute(query, testimonial);
        }
        #endregion

        #region TaskType
        public IEnumerable<TaskType> GetTaskTypesList()
        {
            return _connection.Query<TaskType>("Select * From TaskType");
        }
        public TaskType GetTaskTypeById(int ID)
        {
            return _connection.QueryFirstOrDefault<TaskType>("Select * From TaskType Where TaskType =@ID", new { ID = ID });
        }
        public void InsertTaskType(TaskType taskType)
        {
            string query = "Insert Into TaskType (TypeTitle, Description) Values (@TypeTitle, @Description)";
            _connection.Execute(query, taskType);
        }
        public void UpdateTaskType(TaskType taskType)
        {
            string query = "Update TaskType Set TypeTitle=@TypeTitle,  Description=@Description Where ID=@ID";
            _connection.Execute(query, taskType);
        }
        #endregion

        #region TaskStatus
        public IEnumerable<Model.TaskStatus> GetTaskStatusesList()
        {
            return _connection.Query<Model.TaskStatus>("Select * From TaskStatus");
        }
        public Model.TaskStatus GetTaskStatusById(int TaskStatusID)
        {
            return _connection.QueryFirstOrDefault<Model.TaskStatus>("Select * From TaskStatus Where TaskStatusID =@TaskStatusID", new { TaskStatusID = TaskStatusID });
        }

        public void InsertTaskStatus(Model.TaskStatus taskStatus)
        {
            string query = "Insert Into TaskStatus (Title) Values (@Title)";
            _connection.Execute(query, taskStatus);
        }

        public void UpdateTaskStatus(Model.TaskStatus taskStatus)
        {
            string query = "Update TaskStatus Set Title=@Title where TaskStatusId = @TaskStatusID";
            _connection.Execute(query, taskStatus);
        }
        #endregion

        #region TaskPriority
        public IEnumerable<TaskPriority> GetTaskPrioritiesList()
        {
            return _connection.Query<TaskPriority>("Select * From TaskPriority");
        }
        public TaskPriority GetTaskPriorityById(int TaskPriorityID)
        {
            return _connection.QueryFirstOrDefault<TaskPriority>("Select * From TaskPriority Where TaskPriorityId= @TaskPriorityID", new { TaskPriorityID = TaskPriorityID });
        }
        public void InsertTaskPriority(TaskPriority taskPriority)
        {
            string query = "Insert Into TaskPriority (PriorityTitle) Values (@PriorityTitle)";
            _connection.Execute(query, taskPriority);
        }
        public void UpdateTaskPriority(TaskPriority taskPriority)
        {
            string query = "Update TaskPriority Set PriorityTitle=@PriorityTitle where TaskPriorityId=@TaskPriorityID";
            _connection.Execute(query, taskPriority);
        }
        #endregion

        #region AllTasks
        public IEnumerable<AllTasks> GetAllTasksList()
        {
            return _connection.Query<AllTasks>("Select * From AllTasks");
        }
        public AllTasks GetAllTasksById(int TaskID)
        {
            return _connection.QueryFirstOrDefault<AllTasks>("Select * from AllTasks Where TaskID=@TaskID", new { TaskID = TaskID });
        }
        public int InsertAllTasks(AllTasks allTasks)
        {
            string query = @"
        Insert Into AllTasks 
        (TaskTypeID, CreatedBy, CreatedDate, DeadLine, Time, ClosedDate, Description, ClosedBy, ClosingNote, TaskStatus) 
        Values 
        (@TaskTypeID, @CreatedBy, @CreatedDate, @DeadLine, @Time, @ClosedDate, @Description, @ClosedBy, @ClosingNote, @TaskStatus);
        SELECT CAST(SCOPE_IDENTITY() as int)";

            return _connection.QuerySingle<int>(query, allTasks);
        }

        public void UpdateAllTasks(AllTasks allTasks)
        {
            string query = "Update AllTasks Set TaskTypeID=@TaskTypeID, CreatedBy=@CreatedBy,CreatedDate=@CreatedDate, DeadLine=@DeadLine, Time=@Time, ClosedDate=@ClosedDate, Description=@Description, ClosedBy=@ClosedBy, ClosingNote=@ClosingNote, TaskStatus=@TaskStatus where TaskID=@TaskID";
            _connection.Execute(query, allTasks);
        }
        #endregion

        #region TaskAssignments
        public IEnumerable<TaskAssignment> GetTaskAssignmentsList()
        {
            return _connection.Query<TaskAssignment>("Select * from TaskAssignments");
        }
        public TaskAssignment GetTaskAssignmentsById(int TaskAssignments)
        {
            return _connection.QueryFirstOrDefault<TaskAssignment>("Select * from TaskAssignments Where TaskAssignments = @TaskAssignments", new { TaskAssignments = TaskAssignments });
        }
        public void InsertTaskAssignments(TaskAssignment taskAssignments)
        {
            string query = "Insert Into TaskAssignments(TaskID,Assigneto,Assignedby) Values(@TaskID,@Assigneto,@Assignedby)";
            _connection.Execute(query, taskAssignments);
        }
        public void UpdateTaskAssignments(TaskAssignment taskAssignments)
        {
            string query = "Update TaskAssignments Set TaskID= @TaskID,Assigneto= @Assigneto,Assignedby= @Assignedby Where TaskAssignments=@TaskAssignments";
            _connection.Execute(query, taskAssignments);
        }
        #endregion

        #region GetTaskWithAssigments
        public List<GetTaskWithAssigments> GetTaskWithAssigments(int AssigntoUserId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@AssigntoUserId", AssigntoUserId);

            return _connection.Query<GetTaskWithAssigments>("[GetTaskWithAssigments]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetSP_ScheduleDropdown
        public List<SP_ScheduleDropdown> GetSP_ScheduleDropdown(int BranchId, int OrganizationId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchId", BranchId);
            prams.Add("@OrganizationId", OrganizationId);

            return _connection.Query<SP_ScheduleDropdown>("[SP_ScheduleDrodown]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetContractedClients
        public List<GetContractedClients> GetContractedClients(int BranchId, int OrganizationId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchId", BranchId);
            prams.Add("@OrganizationId", OrganizationId);

            return _connection.Query<GetContractedClients>("[GetContractedClients]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region sp_ScheduledClient
        public List<sp_ScheduledClient> sp_ScheduledClient(int BranchId, int OrganizationId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchId", BranchId);
            prams.Add("@OrganizationId", OrganizationId);

            return _connection.Query<sp_ScheduledClient>("[sp_ScheduledClient]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetClientforguardsLeaves
        public List<GetClientforguardsLeaves> GetClientforguardsLeaves(int BranchId, int OrganizationId, int GuardId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchId", BranchId);
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@GuardId", GuardId);

            return _connection.Query<GetClientforguardsLeaves>("[GetClientforguardsLeaves]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetGuardShiftLocationLookup
        public List<usp_get_guards_shift_location_lookup> GetGuardShiftLocationLookup(int guardId, int branchId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardId", guardId);
            prams.Add("@BranchId", branchId);

            return _connection.Query<usp_get_guards_shift_location_lookup>("[usp_get_guards_shift_location_lookup]",
                                                               prams,
                                                               commandTimeout: 0,
                                                               commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region SystemNotificationWithName
        public List<SystemNotificationWithName> GetSystemNotificationWithName(int guardId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardId", guardId, DbType.Int32);

            return _connection.Query<SystemNotificationWithName>(
                "SystemNotificationWithName",
                prams,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        #endregion

        #region SystemMessagesWithName
        public List<SystemMessagesWithName> GetSystemMessagesWithName(int guardId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardId", guardId, DbType.Int32);

            return _connection.Query<SystemMessagesWithName>(
                "SystemMessagesWithName",
                prams,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        public List<SystemMessagesWithName> GetSystemMessagesWithNameV2(long ClientID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientID", ClientID, DbType.Int32);

            return _connection.Query<SystemMessagesWithName>(
                "SystemMessagesWithNameV2",
                prams,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
        #endregion

        #region Email Checker
        public EmailCheckResult CheckEmailExists(string email)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Email", email, DbType.String);

            var result = _connection.QueryFirstOrDefault<EmailCheckResult>(
                "dbo.CheckEmailExists",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }

        #endregion

        #region Check Phone
        public PhoneCheckResult CheckPhoneExists(string phone)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@Phone", phone, DbType.String);

            var result = _connection.QueryFirstOrDefault<PhoneCheckResult>(
                "dbo.CheckPhoneExists",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }
        #endregion

        #region Check ClientNumber
        public PhoneCheckResult CheckClientNumberExists(string ClientNumber)
        {

            var parameters = new DynamicParameters();
            parameters.Add("@ClientNumber", ClientNumber, DbType.String);

            var result = _connection.QueryFirstOrDefault<PhoneCheckResult>(
                "dbo.CheckClientNumberExists",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;

        }
        #endregion

        #region Check Mobile Number
        public MobileNumberCheckResult CheckMobileNumberExists(string MobileNumber)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MobileNumber", MobileNumber, DbType.String);

            var result = _connection.QueryFirstOrDefault<MobileNumberCheckResult>(
                "dbo.CheckMobileNumberExists",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
        #endregion

        #region PaymentReceipt
        public List<PaymentReceiptDTO> GetPaymentReceipt(int BranchID)
        {

            DynamicParameters prams = new DynamicParameters();

            prams.Add("@BranchID", BranchID);
            return _connection.Query<PaymentReceiptDTO>("[GetPaymentReceipt]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();

        }
        public string GetAccountCode(string code)
        {

            DynamicParameters prams = new DynamicParameters();

            prams.Add("@AccountCode", code);
            var cde = _connection.Query<string>("SP_GetAccountCode",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).FirstOrDefault();
            return cde.ToString();
        }
        public void InsertPayment(PaymentReceipt payment)
        {
            string query = @"INSERT INTO [dbo].[PaymentReceipt]
                (
                    [ReceiptNo],
                    [ReceiptDate],
                    [ClientAccountID],
                    [ClientID],
                    [ReceiptAmount],
                    [TransactionType],
                    [Cheque_No],
                    [Cheque_Date],
                    [Remarks],
                    [DepositAccountID],
                    [VoucherID],
                    [ParialFeeVoucherID],
                    [Ref_VoucherID],
                    [OrganizationID],
                    [BranchID],
                    [EntryUserID],
                    [EntryDate],
                    [ModifyUserID],
                    [ModifyDate],
                    [Refrence],
                    [Discountamount],
                    [VucherOfPrevious]
                )
                VALUES
                (
                    @ReceiptNo,
                    @ReceiptDate,
                    @ClientAccountID,
                    @ClientID,
                    @ReceiptAmount,
                    @TransactionType,
                    @Cheque_No,
                    @Cheque_Date,
                    @Remarks,
                    @DepositAccountID,
                    @VoucherID,
                    @ParialFeeVoucherID,
                    @Ref_VoucherID,
                    @OrganizationID,
                    @BranchID,
                    @EntryUserID,
                    @EntryDate,
                    @ModifyUserID,
                    @ModifyDate,
                    @Refrence,
                    @Discountamount,
                    @VucherOfPrevious
                )";
            _connection.Execute(query, payment);
        }

        public void InsertVoucherDetail(VoucherDetails voucher)
        {
            string query = @"INSERT INTO VoucherDetail
                   (
                       VoucherID, 
                       AccountID, 
                       Debit_Amount, 
                       Credit_Amount, 
                       Cheque_No, 
                       Cheque_Date, 
                       Pay_Title, 
                       BankBranch, 
                       ProjectID, 
                       ProcessID, 
                       Remarks, 
                       BranchId
                   ) 
                   VALUES 
                   (
                       @VoucherID, 
                       @AccountID, 
                       @Debit_Amount, 
                       @Credit_Amount, 
                       @Cheque_No, 
                       @Cheque_Date, 
                       @Pay_Title, 
                       @BankBranch, 
                       @ProjectID, 
                       @ProcessID, 
                       @Remarks, 
                       @BranchId
                   )";
            _connection.Execute(query, voucher);
        }
        public List<ProfitLossDTO> GetProfitLoss(int branchId, int organizationId, string fromDate, string toDate)
        {
            DateTime parsedFromDate = DateTime.Parse(fromDate);
            DateTime parsedToDate = DateTime.Parse(toDate);
            string sql = "Proc_ProfitLoss @branchId, @OrganizationId, @FromDate, @ToDate";
            var parameters = new
            {
                branchId = branchId,
                OrganizationId = organizationId,
                FromDate = parsedFromDate.ToString("yyyy-MM-dd"),
                ToDate = parsedToDate.ToString("yyyy-MM-dd"),
            };

            var list = new List<ProfitLossDTO>();

            list = _connection.Query<ProfitLossDTO>(sql, parameters).ToList();
            return list;
        }
        #endregion


        #region GuardsLeave
        public IEnumerable<GuardLeaveV1DTO> GetAllGuardsLeave()
        {

            string query = "SELECT * FROM GuardsLeave";

            return _connection.Query<GuardLeaveV1DTO>(query);

        }

        public GuardLeaveV1DTO GetGuardsLeaveById(int id)
        {

            string query = "SELECT * FROM GuardsLeave WHERE GuardsLeave_ID = @Id";

            return _connection.QuerySingleOrDefault<GuardLeaveV1DTO>(query, new { Id = id });

        }

        public GuardLeaveV1DTO InsertGuardsLeave(GuardLeaveV1DTO guardsLeave)
        {
            guardsLeave.CreatedDate = DateTime.Now;
            string query = @"INSERT INTO GuardsLeave 
                    (Guards_ID, FromDate, ToDate, ReasonOfLeave, CreatedBy, CreatedDate, Organization_ID, Branch_ID,  ClinetID,ClientLocation_ID,ClientLocation_ShfitId, leave_type_id,LeaveStatusId,Remarks,WorkingDays,GuardSignature) 
                    VALUES 
                    (@Guards_ID, @FromDate, @ToDate, @ReasonOfLeave, @CreatedBy, @CreatedDate, @Organization_ID, @Branch_ID,  @ClinetID,@ClientLocation_ID,@ClientLocation_ShfitId, @leave_type_id,@LeaveStatusId,@Remarks,@WorkingDays,@GuardSignature)";

            _connection.Execute(query, guardsLeave);

            return guardsLeave;
        }
        public void DeleteGuardsLeave(int GuardsLeave_ID)
        {

            var sql = "DeleteGuardLeave";
            _connection.Execute(sql, new { GuardsLeave_ID = GuardsLeave_ID }, commandType: CommandType.StoredProcedure);

        }

        public void UpdateGuardsLeave(GuardLeaveV1DTO guardsLeave)
        {

            string query = @"UPDATE GuardsLeave SET 
                             Guards_ID = @Guards_ID,
                             FromDate = @FromDate,
                             ToDate = @ToDate,
                             ReasonOfLeave = @ReasonOfLeave,
                             CreatedBy = @CreatedBy,
                             CreatedDate = @CreatedDate,
                             Organization_ID = @Organization_ID,
                             Branch_ID = @Branch_ID,
                             ClinetID = @ClinetID,
                             ClientLocation_ID=@ClientLocation_ID,
                             ClientLocation_ShfitId=@ClientLocation_ShfitId,
                             leave_type_id = @leave_type_id,
                             LeaveStatusId=@LeaveStatusId,
                             Remarks=@Remarks,                             
                             WorkingDays = @WorkingDays,
                             GuardSignature = @GuardSignature
                             WHERE GuardsLeave_ID = @GuardsLeave_ID";

            _connection.Execute(query, guardsLeave);

        }
        //public void UpdateLeaveStatus(GuardsLeaveWithDetails guardsLeave)
        //{

        //    string query = @"UPDATE GuardsLeave SET 

        //                     LeaveStatusId = @LeaveStatusId,
        //                      Remarks = @Remarks
        //                     WHERE GuardsLeave_ID = @GuardsLeave_ID";

        //    _connection.Execute(query, guardsLeave);

        //}
        public void UpdateLeaveStatus(int LeaveStatusId, int GuardsLeave_ID, string Remarks)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@LeaveStatusId", LeaveStatusId);
            prams.Add("@GuardsLeave_ID", GuardsLeave_ID);
            prams.Add("@Remarks", Remarks);


            _connection.Execute("udateLeaveStatus", prams, commandType: CommandType.StoredProcedure);
        }
        #endregion


        #region Mark Attendance List
        public List<AttendanceMasterAndDetailList> AttendanceMasterAndDetailList(int OrganizationID, int BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);

            return _connection.Query<AttendanceMasterAndDetailList>("[AttendanceMasterAndDetailList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GuardsByClientDropDownList
        public IEnumerable<GuardsByClientDropDownList> GetGuardsByClient(int Client_ID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@Client_ID", Client_ID);
            var guards = _connection.Query<GuardsByClientDropDownList>("GetGuardsByClient", prams, commandType: CommandType.StoredProcedure);
            return guards;
        }
        #endregion
        #region GuardsByClientDropDownList
        public IEnumerable<GetGuardsByScheduleClient> GetGuardsByScheduleClient(int ClientID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientID", ClientID);
            var guards = _connection.Query<GetGuardsByScheduleClient>("GetGuardsByScheduleClient", prams, commandType: CommandType.StoredProcedure);
            return guards;
        }
        #endregion
        #region GetSp_GetGuardDropdownforPatrol
        public List<Sp_GetGuardDropdownforPatrol> GetSp_GetGuardDropdownforPatrol(int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchID", BranchID);
            return _connection.Query<Sp_GetGuardDropdownforPatrol>("[Sp_GetGuardDropdownforPatrol]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        public List<FieldSupervisorRoutReport> GetFieldSupervisorRoutReports(DateTime dateFrom, DateTime dateTo)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@dateFrom", dateFrom);
            prams.Add("@dateTo", dateTo);



            return _connection.Query<FieldSupervisorRoutReport>("[sp_GetSupervisorRouteSheet]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }


        #region DepartmentDesignation

        public List<DepartmentDesignationDTO> GetGetDepartmentDesignation()
        {
            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<DepartmentDesignationDTO>("[GetDepartmentDesignationList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }

        public IEnumerable<DepartmentDesignation> GetDepartmentDesignationlist()
        {
            return _connection.Query<DepartmentDesignation>("SELECT * FROM DepartmentDesignation");
        }

        public DepartmentDesignation GetDepartmentDesignationbyId(int Id)
        {
            return _connection.QueryFirstOrDefault<DepartmentDesignation>("SELECT * FROM DepartmentDesignation WHERE Id = @Id", new { Id = Id });
        }

        public void InsertDepartmentDesignation(DepartmentDesignation departmentdesignation)
        {
            departmentdesignation.CreatedDate = DateTime.Now;
            string query = "INSERT INTO DepartmentDesignation (CreatedByUserId, DepartmentId, Description, CreatedDate ) VALUES (@CreatedByUserId, @DepartmentId, @Description, @CreatedDate)";
            _connection.Execute(query, departmentdesignation);
        }

        public void UpdateDepartmentDesignation(DepartmentDesignation departmentdesignation)
        {
            departmentdesignation.CreatedDate = DateTime.Now;
            string query = "UPDATE DepartmentDesignation SET CreatedByUserId = @CreatedByUserId, DepartmentId = @DepartmentId, Description = @Description, CreatedDate = @CreatedDate  WHERE Id = @Id";
            _connection.Execute(query, departmentdesignation);
        }

        #endregion
        //#region GetAttendanceListForClients
        //public List<AttendanceMasterDTO> GetAttendanceListForClients(int organizationId, int branchId, long usersProfile_ID,  int clients_ID)
        //{
        //    var prams = new DynamicParameters();
        //    prams.Add("@Organization_ID", organizationId, DbType.Int32);
        //    prams.Add("@Branch_ID", branchId, DbType.Int32);
        //    prams.Add("@UsersProfile_ID", usersProfile_ID, DbType.Int64);
        //    prams.Add("@Clients_ID", clients_ID, DbType.Int32);
        //    return _connection.Query<AttendanceMasterDTO>("[GetAttendanceDetailforClients]",
        //                                                        prams,
        //                                                        commandTimeout: 0,
        //                                                        commandType: CommandType.StoredProcedure).ToList();
        //}
        //#endregion

        #region GetClientDetailfromUserProfileId
        public List<Clients> GetClientDetailfromUserProfileId(int usersProfile_ID)
        {
            var prams = new DynamicParameters();
            prams.Add("@UserProfileId", usersProfile_ID, DbType.Int32);
            return _connection.Query<Clients>("[ClientDetailOnUserProfileId]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region Police Station
        public IEnumerable<PoliceStation> GetPoliceStationList()
        {

            string sQuery = "SELECT * FROM PoliceStations";

            return _connection.Query<PoliceStation>(sQuery).ToList();

        }

        // Get Police Station by ID
        public PoliceStation GetPoliceStationByID(int id)
        {

            string sQuery = "SELECT * FROM PoliceStations WHERE PoliceStationsId = @Id";

            return _connection.Query<PoliceStation>(sQuery, new { Id = id }).FirstOrDefault();

        }

        // Insert a new Police Station
        public void InsertPoliceStation(PoliceStation policeStation)
        {

            string sQuery = @"INSERT INTO PoliceStations (OrganizationId, Name, City, StateOrProvince, Address, Country, Email, Phone)
                              VALUES (@OrganizationId, @Name, @City, @StateOrProvince, @Address, @Country, @Email, @Phone)";

            _connection.Execute(sQuery, policeStation);

        }

        // Update an existing Police Station
        public void UpdatePoliceStation(PoliceStation policeStation)
        {

            string sQuery = @"UPDATE PoliceStations 
                              SET OrganizationId = @OrganizationId,
                                  Name = @Name,
                                  City = @City,
                                  StateOrProvince = @StateOrProvince,
                                  Address = @Address,
                                  Country = @Country,
                                  Email = @Email,
                                  Phone = @Phone
                              WHERE PoliceStationsId = @PoliceStationsId";

            _connection.Execute(sQuery, policeStation);

        }
        #endregion
        #region GetGuardTypesForDropdown
        public List<GetGuardTypesForDropdown> GetGuardTypesForDropdown()
        {
            return _connection.Query<GetGuardTypesForDropdown>("[GetGuardTypesForDropdown]",
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetStaffList
        public List<StaffList> GetStaffList(int OrganizationId, int BranchId, int GuardTypeId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            prams.Add("@GuardTypeId", GuardTypeId);

            return _connection.Query<StaffList>("[StaffList]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetLeavePolicy
        public IEnumerable<LeavePolicy> GetLeavePolicy()
        {

            string sQuery = "SELECT * FROM LeavePolicy";

            return _connection.Query<LeavePolicy>(sQuery).ToList();

        }

        public LeavePolicy GetLeavePolicyByID(int LeavePolicyId)
        {
            return _connection.QueryFirstOrDefault<LeavePolicy>("SELECT * FROM LeavePolicy WHERE LeavePolicyId = @LeavePolicyId", new { LeavePolicyId = LeavePolicyId });
        }

        public void InsertLeavePolicy(LeavePolicy leavePolicy)
        {

            string query = "INSERT INTO LeavePolicy ( OrganizationId, Name,SickLeave, AnnualLeave, FuneralLeave) VALUES (@OrganizationId, @Name,@SickLeave, @AnnualLeave, @FuneralLeave)";
            _connection.Execute(query, leavePolicy);
        }

        public void UpdateLeavePolicy(LeavePolicy leavePolicy)
        {
            string query = "UPDATE LeavePolicy SET  OrganizationId = @OrganizationId, Name=@Name, SickLeave=@SickLeave, AnnualLeave=@AnnualLeave, FuneralLeave=@FuneralLeave WHERE LeavePolicyId = @LeavePolicyId";
            _connection.Execute(query, leavePolicy);
        }
        #endregion


        #region WhatsAppMessages

        public IEnumerable<WhatsAppMessages> GetWhatsAppMessagesList()
        {
            return _connection.Query<WhatsAppMessages>("SELECT * FROM WhatsAppMessages");
        }

        public WhatsAppMessages GetWhatsAppMessagesByID(int WhatsAppMessagesId)
        {
            return _connection.QueryFirstOrDefault<WhatsAppMessages>("SELECT * FROM WhatsAppMessages WHERE WhatsAppMessagesId = @WhatsAppMessagesId", new { WhatsAppMessagesId = WhatsAppMessagesId });
        }

        public void InsertWhatsAppMessages(WhatsAppMessages whatsAppMessages)
        {

            string query = "INSERT INTO WhatsAppMessages ( OrganizationId, BranchId,SentByUserId,SentDateTime, Name, Phone, Message) VALUES (@OrganizationId, @BranchId,@SentByUserId,@SentDateTime, @Name, @Phone, @Message)";
            _connection.Execute(query, whatsAppMessages);
        }

        public void UpdateWhatsAppMessages(WhatsAppMessages whatsAppMessages)
        {
            string query = "UPDATE WhatsAppMessages SET  OrganizationId = @OrganizationId, BranchId=@BranchId, SentByUserId=@SentByUserId, SentDateTime=@SentDateTime, Name=@Name, Phone=@Phone, Message=@Message WHERE WhatsAppMessagesId = @WhatsAppMessagesId";
            _connection.Execute(query, whatsAppMessages);
        }
        #endregion
        #region GetAllGuardsType
        public IEnumerable<GuardsType> GetAllGuardsType()
        {
            string sQuery = "SELECT * FROM GuardsType";
            return _connection.Query<GuardsType>(sQuery).ToList();
        }
        #endregion
        #region InsertGuardsLeaveBalance
        public void InsertGuardsLeaveBalance(GuardLeaveBalance guardLeaveBalance)
        {
            string query = "INSERT INTO GuardLeaveBalance ( Guard_ID, CreatedBy_UserID, CreatedDateTime, AnnualLeaveBalance, SickLeaveBalance, FuneralLeaveBalance) VALUES (@Guard_ID, @CreatedBy_UserID, @CreatedDateTime, @AnnualLeaveBalance, @SickLeaveBalance, @FuneralLeaveBalance)";
            _connection.Execute(query, guardLeaveBalance);
        }



        #endregion

        #region StockAssignment
        public IEnumerable<StockAssignment> GetStockAssignmentList()
        {
            return _connection.Query<StockAssignment>("SELECT * FROM StockAssignment");
        }

        public StockAssignment GetStockAssignmentByID(int StockAssign_ID)
        {
            return _connection.QueryFirstOrDefault<StockAssignment>("SELECT * FROM StockAssignment WHERE StockAssign_ID = @StockAssign_ID", new { StockAssign_ID = StockAssign_ID });
        }

        public void InsertStockAssignment(StockAssignment stockassignment)
        {

            string query = "INSERT INTO StockAssignment ( AssignTo_ID, StockType_ID,Item_ID,ItemNo, AssignDate, Quantity, RemainingBalance,Remarks,CreatedBy,CreatedDate,Organization_ID,Branch_ID,AssignToDate,FromTime,ToTime) VALUES (@AssignTo_ID, @StockType_ID,@Item_ID,@ItemNo, @AssignDate, @Quantity, @RemainingBalance,@Remarks, @CreatedBy,@CreatedDate,@Organization_ID,@Branch_ID,@AssignToDate,@FromTime,@ToTime)";
            _connection.Execute(query, stockassignment);
        }

        public void UpdateStockAssignment(StockAssignment stockassignment)
        {
            string query = "UPDATE StockAssignment SET  AssignTo_ID = @AssignTo_ID, StockType_ID=@StockType_ID, Item_ID=@Item_ID, ItemNo=@ItemNo, AssignDate=@AssignDate, Quantity=@Quantity, RemainingBalance=@RemainingBalance,Remarks=@Remarks,CreatedBy=@CreatedBy,CreatedDate=@CreatedDate,Organization_ID=@Organization_ID,Branch_ID=@Branch_ID,AssignToDate=@AssignToDate,FromTime=@FromTime,ToTime=@ToTime WHERE StockAssign_ID = @StockAssign_ID";
            _connection.Execute(query, stockassignment);
        }
        #endregion
        #region GetGuardLeavesList
        public List<GuardsLeaveWithDetails> GetGuardLeavesList(int BranchID, int OrgID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@BranchID", BranchID);
            prams.Add("@OrgID", OrgID);
            return _connection.Query<GuardsLeaveWithDetails>("[GuardsLeaveWithDetails]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetGuardLeaveforLocation
        public List<GuardLeaveDTO> GetGuardLeaveforLocation(int OrganizationId, int BranchId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);

            return _connection.Query<GuardLeaveDTO>("[GetGuardLeavesforLocation]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        public IEnumerable<LeaveStatusDropDown> ChangeStatusDropDown()
        {
            return _connection.Query<LeaveStatusDropDown>("SELECT * FROM LeaveStatus");
        }


        #region
        public List<GuardForClient> GetGurdsDetailtoClient(int OrganizationID, int BranchID, int ClientID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@ClientID", ClientID);
            return _connection.Query<GuardForClient>("[GuardsListForClient]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }

        #endregion
        #region
        public List<FieldSupervisorAttendance> FieldSupervisorAttendanceAndDetailList(int OrganizationID, int BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            return _connection.Query<FieldSupervisorAttendance>("[FieldSupervisorAttendanceAndDetailList]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region ScheduleDetailList
        public List<ScheduleDetailList> GetScheduleDetailLists(int UserTypeId, int OrgId = 0, int BranchId = 0)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@UserTypeId", UserTypeId);
            prams.Add("@OrgId", OrgId);
            prams.Add("@BranchId", BranchId);
            return _connection.Query<ScheduleDetailList>("[ScheduleDetailList]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }




        #endregion
        #region GetAllOrganizationsList
        public List<GetAllOrganizationList> GetAllOrganizationsList(int UserTypeId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@UserTypeId", UserTypeId);

            return _connection.Query<GetAllOrganizationList>("[GetAllOrganizationList]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetAllLocationsList
        public List<GetAllLocationsForDropDown> GetAllLocationsList(long OrganizationID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);

            return _connection.Query<GetAllLocationsForDropDown>("[GetAllLocationsForDropDown]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region
        public List<GuardsType> GetGuardsTypeByID()
        {
            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<GuardsType>("[GetGuardsTypeByID]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region
        public GuardNameById GetGuardNameById(long Guards_ID)
        {

            var parameters = new { Guards_ID = Guards_ID };
            var query = "GetGuardNameById"; // Your stored procedure name

            return _connection.QueryFirstOrDefault<GuardNameById>(query, parameters, commandType: CommandType.StoredProcedure);

        }


        #endregion

        #region GetGuardsByScheduleMasterId
        public List<GetScheduleGuards> GetGuardsByScheduleMasterId(long ScheduleMasterId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ScheduleMasterId", ScheduleMasterId);
            return _connection.Query<GetScheduleGuards>("[GetScheduleGuards]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region PatrolWithGuardInfoList
        public List<PatrolListByClientID> GetPatrolListByClientID(int? ClientID, int? ClientLocationShiftTypeId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientID", ClientID, DbType.Int32, ParameterDirection.Input);
            prams.Add("@ClientLocationShiftTypeId", ClientLocationShiftTypeId);
            return _connection.Query<PatrolListByClientID>(
                        "[PatrolListByClientID]",
                        prams,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
        }
        #endregion

        #region GetAttendanceReport
        public List<AttendanceReport> GetAttendanceReport(DateTime dateFrom, DateTime dateTo, int shiftType, int OrganizationID, int BranchID, int clientID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@dateFrom", dateFrom);
            prams.Add("@dateTo", dateTo);
            prams.Add("@shiftType", shiftType);
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@clientID", clientID);
            return _connection.Query<AttendanceReport>("[AttendanceReport]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetScheduleDatesByClientId
        public SP_GetScheduleDatesByClientId GetScheduleDatesByClientId(long ClientId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@ClientId", ClientId);
            return _connection.QueryFirstOrDefault<SP_GetScheduleDatesByClientId>("[SP_GetScheduleDatesByClientId]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure);
        }
        #endregion
        public IEnumerable<SSS.Repo.AdminDTO.GuardDTO> GetAllGuards()
        {

            string query = "SELECT * FROM Guards";

            return _connection.Query<SSS.Repo.AdminDTO.GuardDTO>(query);

        }
        #region GetSysAlerts
        public List<GetSysAlerts> GetSysAlerts(int CreatedByUserId, int OrganizationId, int BranchId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@CreatedByUserId", CreatedByUserId);
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            return _connection.Query<GetSysAlerts>("[GetSysAlerts]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetSysAlertsSentToClients
        public List<GetSysAlerts> GetSysAlertsSentToClients(int CreatedByUserId, int OrganizationId, int BranchId)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@CreatedByUserId", CreatedByUserId);
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            return _connection.Query<GetSysAlerts>("[GetSysAlertsSentToClients]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetUnScheduleGuardReport
        public List<UnScheduleGuardReport> GetUnScheduleGuardReport(int OrganizationID, int BranchID, DateTime DateFrom, DateTime DateTo)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@DateFrom", DateFrom);
            prams.Add("@DateTo", DateTo);
            return _connection.Query<UnScheduleGuardReport>("[UnScheduleGuardReport]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetAvailableGuards
        public List<FindAvailableGuards> GetAvailableGuards(int OrganizationID, int BranchID, DateTime DateFrom, DateTime DateTo)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@DateFrom", DateFrom);
            prams.Add("@DateTo", DateTo);
            return _connection.Query<FindAvailableGuards>("[FindAvailableGuards]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region CheckExistanceOfPatrol
        public List<Patrol> CheckExistanceOfPatrol(int OrganizationID, int BranchID, DateTime DateFrom, DateTime DateTo)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationID", OrganizationID);
            prams.Add("@BranchID", BranchID);
            prams.Add("@DateFrom", DateFrom);
            prams.Add("@DateTo", DateTo);
            return _connection.Query<Patrol>("[CheckExistanceOfPatrol]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region GetGuardScheduleDetailGuardLeave
        public List<GuardScheduleDetailGuardLeave> GetGuardScheduleDetailGuardLeave(int GuardID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@GuardID", GuardID);
            return _connection.Query<GuardScheduleDetailGuardLeave>("[GuardScheduleDetailGuardLeave]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region FieldSuperVisorReportFilter
        public List<FieldSuperVisorReportFilter> FieldSuperVisorReportFilter(int OrganizationId, int BranchId, DateTime Datefrom, DateTime Dateto)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            prams.Add("@Datefrom", Datefrom);
            prams.Add("@Dateto", Dateto);
            return _connection.Query<FieldSuperVisorReportFilter>("[FieldSuperVisorReportFilter]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion       

        #region Service Image

        public IEnumerable<ServiceImage> GetServiceImageList()
        {

            string sQuery = "SELECT * FROM ServicesImages";

            return _connection.Query<ServiceImage>(sQuery).ToList();

        }

        // Get Service Image by ID
        public ServiceImage GetServiceImageByID(int serviceImageId)
        {

            string sQuery = "SELECT * FROM ServicesImages WHERE ServicesImages = @ServiceImageId";

            return _connection.Query<ServiceImage>(sQuery, new { ServiceImageId = serviceImageId }).FirstOrDefault();

        }

        // Insert a Service Image Station
        public void InsertServiceImage(ServiceImage serviceImage)
        {

            string sQuery = @"INSERT INTO ServicesImages (ServiceId, Title, ImageURL)
                      VALUES (@ServiceId, @Title, @ImageURL)"
            ;

            _connection.Execute(sQuery, serviceImage);

        }

        // Update an existing Service Image
        public void UpdateServiceImage(ServiceImage serviceImage)
        {

            string sQuery = @"UPDATE ServicesImages 
                      SET ServiceId = @ServiceId,
                          Title = @Title,
                          ImageURL = @ImageURL,

                      WHERE ServiceId = @ServiceId";
            _connection.Execute(sQuery, serviceImage);

        }

        #endregion

        #region
        public List<ScheduleDetailGuardAndClientDTO> GetScheduleGuardDetailForClient(int OrganizationID, int BranchID, long ClientId)
        {
           
                var parameters = new { OrgId = OrganizationID, BranchId = BranchID, ClientId = ClientId };

                return _connection.Query<ScheduleDetailGuardAndClientDTO>("ScheduleGuardDetailForClient", parameters, commandType: CommandType.StoredProcedure).AsList();
            
        }
        #endregion


        #region
        public List<GuardAttendanceForClientDTO> GetGuardsAttendanceForClient(int OrganizationID, int BranchID, int ClientID)
        {
            // Ensure the parameter names match the ones expected by the stored procedure
            var parameters = new { OrganizationID = OrganizationID, BranchID = BranchID, ClientID = ClientID };

            return _connection.Query<GuardAttendanceForClientDTO>("GuardsAttendanceForClient", parameters, commandType: CommandType.StoredProcedure).AsList();
        }
        #endregion
        
        #region
        public List<ClientLocationsForClient> GetClientLocationsForClient(int OrganizationID, int BranchID, int ClientID)
        {
            // Ensure the parameter names match the ones expected by the stored procedure
            var parameters = new { OrganizationID = OrganizationID, BranchID = BranchID, ClientID = ClientID };

            return _connection.Query<ClientLocationsForClient>("ClientLocationsForClientDashboard", parameters, commandType: CommandType.StoredProcedure).AsList();
        }
        #endregion

        #region
        public List<GuardsScheduleWithCLients> GuardsScheduleWithCLients(int OrganizationID, int BranchID, long ClientID, int GuardsType_ID)
        {
            // Ensure the parameter names match the ones expected by the stored procedure
            var parameters = new { 
                OrganizationID = OrganizationID, 
                BranchID = BranchID,
                GuardTypeID = GuardsType_ID,
                ClientID = ClientID };

            return _connection.Query<GuardsScheduleWithCLients>("GuardsScheduleWithCLients", parameters, commandType: CommandType.StoredProcedure).AsList();
        }
        #endregion

        #region
        public List<GuardsScheduleWithCLients> GetGuardsTypeTitlesWithIds()
        {
            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<GuardsScheduleWithCLients>("[GetGuardsTypeTitlesWithIds]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
        #region
        public List<GuardsScheduleWithCLients> GuardsScheduleWithCLientsV2(int OrganizationID, int BranchID, long ClientID)
        {
            // Ensure the parameter names match the ones expected by the stored procedure
            var parameters = new
            {
                OrganizationID = OrganizationID,
                BranchID = BranchID,
                ClientID = ClientID
            };

            return _connection.Query<GuardsScheduleWithCLients>("usp_GetScheduledGaurdsForClient", parameters, commandType: CommandType.StoredProcedure).AsList();
        }
        #endregion

        #region GuardShiftProof

        public List<GuardShiftProof> GetAllShiftProof()
        {
            DynamicParameters prams = new DynamicParameters();
            return _connection.Query<GuardShiftProof>("[GetAllShiftProofs]",
                                                                prams,
                                                                commandTimeout: 0,
                                                                commandType: CommandType.StoredProcedure).ToList();
        }
        public GuardShiftProof GetShiftProofById(int id)
        {
            return _connection.Query<GuardShiftProof>("GetShiftProofByID", new { ShiftProofID = id }, commandType: CommandType.StoredProcedure).SingleOrDefault();
        }
        // InsertShiftProof method
        public int InsertShiftProof(GuardShiftProof shiftproof)
        {
            string query = @"EXEC InsertShiftProof 
                           @GuardID, 
                           @ShiftID, 
                           @ClientID, 
                           @PictureURL, 
                           @Latitude, 
                           @Longitude, 
                           @ProofStatus";

            // Execute the query and return the newly inserted ShiftProofID
            return _connection.ExecuteScalar<int>(query, new
            {
                shiftproof.GuardID,
                shiftproof.ShiftID,
                shiftproof.ClientID,
                shiftproof.PictureURL,
                shiftproof.Latitude,
                shiftproof.Longitude,
                shiftproof.ProofStatus
            });
        }

        // UpdateShiftProof method
        public GuardShiftProof UpdateShiftProof(GuardShiftProof shiftproof)
        {
            string query = @"EXEC UpdateShiftProof 
                           @ShiftProofID, 
                           @GuardID, 
                           @ShiftID, 
                           @ClientID, 
                           @PictureURL, 
                           @Latitude, 
                           @Longitude, 
                           @ProofStatus";

            // Execute the query and retrieve the updated row
            return _connection.QuerySingleOrDefault<GuardShiftProof>(query, new
            {
                shiftproof.ShiftProofID,
                shiftproof.GuardID,
                shiftproof.ShiftID,
                shiftproof.ClientID,
                shiftproof.PictureURL,
                shiftproof.Latitude,
                shiftproof.Longitude,
                shiftproof.ProofStatus
            });
        }
        public int DeleteShiftProof(int id)
        {
            var sql = "DELETE FROM ShiftProof WHERE ShiftProofID = @Id";
            return _connection.Execute(sql, new { Id = id });
        }
        #endregion

        #region
        public List<GuardsScheduleWithCLients> ScheduleGuards(int OrganizationID, int BranchID, long ClientID)
        {
            // Ensure the parameter names match the ones expected by the stored procedure
            var parameters = new
            {
                OrganizationID = OrganizationID,
                BranchID = BranchID,
                ClientID = ClientID
            };

            return _connection.Query<GuardsScheduleWithCLients>("ScheduleGuards", parameters, commandType: CommandType.StoredProcedure).AsList();
        }
        #endregion

        #region GetSP_Clientshiftdropdown
        public List<GuardsScheduleWithCLients> GetClientDropdownByGuardID(int OrganizationId, int BranchId, long GuardID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            prams.Add("@GuardID", GuardID);

            return _connection.Query<GuardsScheduleWithCLients>("[sp_GetClientDropdownByGuardID]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region GetClientDropdownForClientMessages
        public List<GuardsScheduleWithCLients> GetClientDropdownForClientMessages(int OrganizationId, int BranchId, long GuardID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("@OrganizationId", OrganizationId);
            prams.Add("@BranchId", BranchId);
            prams.Add("@GuardID", GuardID);

            return _connection.Query<GuardsScheduleWithCLients>("[sp_GetClientDropdownForClientMessages]",
                                                          prams,
                                                          commandTimeout: 0,
                                                          commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion

        #region ShiftProof
        public IEnumerable<ShiftProof> GetShiftProofList()
        {
            return _connection.Query<ShiftProof>("SELECT * FROM ShiftProof");
        }

        public ShiftProof GetShiftProofByID(int shiftProofId)
        {
            return _connection.QueryFirstOrDefault<ShiftProof>(
                "SELECT * FROM ShiftProof WHERE ShiftProofID = @ShiftProofID",
                new { ShiftProofID = shiftProofId });
        }

        public void InsertShiftProof(ShiftProof shiftProof)
        {
            string query = @"
            INSERT INTO ShiftProof (GuardID, ShiftID, ClientID,BranchID,OrganizationID, PictureURL, UploadTimestamp, Latitude, Longitude)
            VALUES (@GuardID, @ShiftID, @ClientID,@BranchID,@OrganizationID, @PictureURL, @UploadTimestamp, @Latitude, @Longitude)";
            _connection.Execute(query, shiftProof);
        }

        public void UpdateShiftProof(ShiftProof shiftProof)
        {
            string query = @"
            UPDATE ShiftProof 
            SET GuardID = @GuardID,
                ShiftID = @ShiftID,
                ClientID = @ClientID,
BranchID = @BranchID,
OrganizationID = @OrganizationID,
                PictureURL = @PictureURL,
                UploadTimestamp = @UploadTimestamp,
                Latitude = @Latitude,
                Longitude = @Longitude,
                ProffStatus = @ProffStatus
            WHERE ShiftProofID = @ShiftProofID";
            _connection.Execute(query, shiftProof);
        }

        #endregion


        #region GaurdsTracking
        public List<GetGuardGeoTrackingHistory> GetFilteredTrackngHistory(int clientId, int postSite, int guardId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientID", clientId);
            parameters.Add("@PostSiteID", postSite);
            parameters.Add("@GuardID", guardId);
            return _connection.Query<GetGuardGeoTrackingHistory>("[GetFilteredGeoTrackingHistory]",
                parameters,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure).ToList();
        }
        public int InsertGeoTrackingHistory(GetGuardGeoTrackingHistory history)
        {
            string query = @"
 Insert Into GuardGeoTrackingHistory 
 (GuardID, ClientID, ClientLocationID, Latitude, Longitude, TrackingTime, ActivityType, Remarks) 
 Values 
 (@GuardID, @ClientID, @ClientLocationID, @Latitude, @Longitude, @TrackingTime, @ActivityType, @Remarks);
 SELECT CAST(SCOPE_IDENTITY() as int)";

            return _connection.QuerySingle<int>(query, history);
        }
        public ScheduleDetailList GetClientLocationByGuardId(int guardId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@GuardId", guardId);

            var result = _connection.QueryFirstOrDefault<ScheduleDetailList>(
                "GetClientLocationByGuardId",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }


        public List<GuardMovementTracking> GetAllGuardsMovementTracking()
        {
            return _connection.Query<GuardMovementTracking>("[GetAllGuardsMovement]",
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure).ToList();
        }

        //public GuardMovementTracking GetMyMovementTrackingByGuardId(int GuardID)
        //{
        //    var parameters = new DynamicParameters();
        //    parameters.Add("@GuardID", GuardID);
        //    var result = _connection.QueryFirstOrDefault<GuardMovementTracking>(
        //        "GetMyMovementsbyGuard",
        //        parameters,
        //        commandType: CommandType.StoredProcedure
        //    );

        //    return result;
        //}
        public List<GuardMovementTracking> GetMyMovementTrackingByGuardId(int GuardID)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@GuardID", GuardID);
            return _connection.Query<GuardMovementTracking>("[GetMyMovementsbyGuard]",
                parameters,
                commandTimeout: 0,
                commandType: CommandType.StoredProcedure).ToList();
        }


        #endregion


        #region
        private DateTime? ParseNullableDate(object value)
        {
            if (value == null)
                return null;

            if (value is DateTime dt)
                return dt;

            if (value is string str && DateTime.TryParse(str, out var parsedDate))
                return parsedDate.Date; // Only date part

            return null; // fallback if string is invalid
        }
        public List<StockAssignmentList> StockAssignmentList(int OrganizationID, int @BranchID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("OrganizationID", OrganizationID);
            prams.Add("BranchID", BranchID);

            return _connection.Query<StockAssignmentList>("[StockAssignmentList]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        public List<StockAssignmentList> StockAssignmentListForGuard(int GuardID)
        {
            DynamicParameters prams = new DynamicParameters();
            prams.Add("GuardID", GuardID);

            return _connection.Query<StockAssignmentList>("[StockAssignmentListByGuardID]",
                                                        prams,
                                                        commandTimeout: 0,
                                                        commandType: CommandType.StoredProcedure).ToList();
        }
        #endregion
    }
}