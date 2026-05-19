using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using SSS.Common;
using SSS.Repository.Interface;
using SSS.EF;

namespace SSS.Repository.Implementation
{
    public class UnitOfWork : IDisposable
    {
        private readonly SSS_DBEntities _context = new SSS_DBEntities();
        public GenericRepository<T> GetRepository<T>() where T : class
        {
            return new GenericRepository<T>(_context);
        }


        //procedures
        private IGenericRepository<LeftGuardsList_Result> _leftGuardsListRepository;
        public IGenericRepository<LeftGuardsList_Result> LeftGuardsListRepository
        {
            get { return _leftGuardsListRepository ?? (_leftGuardsListRepository = new GenericRepository<LeftGuardsList_Result>(_context)); }
        }

        private IGenericRepository<OvertimeList_Result> _overtimeListRepository;
        public IGenericRepository<OvertimeList_Result> OvertimeListRepository
        {
            get { return _overtimeListRepository ?? (_overtimeListRepository = new GenericRepository<OvertimeList_Result>(_context)); }
        }

        private IGenericRepository<SalaryPrint_Result> _salaryPrintRepository;
        public IGenericRepository<SalaryPrint_Result> SalaryPrintRepository
        {
            get { return _salaryPrintRepository ?? (_salaryPrintRepository = new GenericRepository<SalaryPrint_Result>(_context)); }
        }


        private IGenericRepository<GuardDropDownForGuardLeave_Result> _guardDropDownForGuardLeaveRepository;
        public IGenericRepository<GuardDropDownForGuardLeave_Result> GuardDropDownForGuardLeaveRepository
        {
            get { return _guardDropDownForGuardLeaveRepository ?? (_guardDropDownForGuardLeaveRepository = new GenericRepository<GuardDropDownForGuardLeave_Result>(_context)); }
        }

        private IGenericRepository<ClientContactDetail_Result> _clientContactDetailRepository;
        public IGenericRepository<ClientContactDetail_Result> ClientContactDetailRepository
        {
            get { return _clientContactDetailRepository ?? (_clientContactDetailRepository = new GenericRepository<ClientContactDetail_Result>(_context)); }
        }
        private IGenericRepository<ScheduleDetailGuardAndClient_Result> _scheduleDetailGuardAndClientRepository;
        public IGenericRepository<ScheduleDetailGuardAndClient_Result> ScheduleDetailGuardAndClientRepository
        {
            get { return _scheduleDetailGuardAndClientRepository ?? (_scheduleDetailGuardAndClientRepository = new GenericRepository<ScheduleDetailGuardAndClient_Result>(_context)); }
        }
        private IGenericRepository<ContractedGuardsCount_Result> _contractedGuardsCountRepository;
        public IGenericRepository<ContractedGuardsCount_Result> ContractedGuardsCountRepository
        {
            get { return _contractedGuardsCountRepository ?? (_contractedGuardsCountRepository = new GenericRepository<ContractedGuardsCount_Result>(_context)); }
        }
        private IGenericRepository<TodayAttendanceDetail_Result> _todayAttendanceDetailRepository;
        public IGenericRepository<TodayAttendanceDetail_Result> TodayAttendanceDetailRepository
        {
            get { return _todayAttendanceDetailRepository ?? (_todayAttendanceDetailRepository = new GenericRepository<TodayAttendanceDetail_Result>(_context)); }
        }

        private IGenericRepository<GuardsOnDuty_Result> _guardsOnDutyRepository;
        public IGenericRepository<GuardsOnDuty_Result> GuardsOnDutyRepository
        {
            get { return _guardsOnDutyRepository ?? (_guardsOnDutyRepository = new GenericRepository<GuardsOnDuty_Result>(_context)); }
        }

        private IGenericRepository<UnScheduleGuardReport_Result> _unScheduleGuardReportRepository;
        public IGenericRepository<UnScheduleGuardReport_Result> UnScheduleGuardReportRepository
        {
            get { return _unScheduleGuardReportRepository ?? (_unScheduleGuardReportRepository = new GenericRepository<UnScheduleGuardReport_Result>(_context)); }
        }

        private IGenericRepository<ScheduleGuardReport_Result> _scheduleGuardReportRepository;
        public IGenericRepository<ScheduleGuardReport_Result> ScheduleGuardReportRepository
        {
            get { return _scheduleGuardReportRepository ?? (_scheduleGuardReportRepository = new GenericRepository<ScheduleGuardReport_Result>(_context)); }
        }
        private IGenericRepository<StockReportItems_Result> _stockReportItemsRepository;
        public IGenericRepository<StockReportItems_Result> StockReportItemsRepository
        {
            get { return _stockReportItemsRepository ?? (_stockReportItemsRepository = new GenericRepository<StockReportItems_Result>(_context)); }
        }

        private IGenericRepository<ReplacementList_Result> _replacementListRepository;
        public IGenericRepository<ReplacementList_Result> ReplacementListRepository
        {
            get { return _replacementListRepository ?? (_replacementListRepository = new GenericRepository<ReplacementList_Result>(_context)); }
        }
        private IGenericRepository<StockReportList_Result> _stockReportListRepository;
        public IGenericRepository<StockReportList_Result> StockReportListRepository
        {
            get { return _stockReportListRepository ?? (_stockReportListRepository = new GenericRepository<StockReportList_Result>(_context)); }
        }

        private IGenericRepository<TrailBalanceList_Result> _trailBalanceListRepository;
        public IGenericRepository<TrailBalanceList_Result> TrailBalanceListRepository
        {
            get { return _trailBalanceListRepository ?? (_trailBalanceListRepository = new GenericRepository<TrailBalanceList_Result>(_context)); }
        }

        private IGenericRepository<ScheduleGuardsCount_Result> _scheduleGuardsCountRepository;
        public IGenericRepository<ScheduleGuardsCount_Result> ScheduleGuardsCountRepository
        {
            get { return _scheduleGuardsCountRepository ?? (_scheduleGuardsCountRepository = new GenericRepository<ScheduleGuardsCount_Result>(_context)); }
        }

        private IGenericRepository<ChartofAccountDropDown_Result> _chartofAccountDropDownRepository;
        public IGenericRepository<ChartofAccountDropDown_Result> ChartofAccountDropDownRepository
        {
            get { return _chartofAccountDropDownRepository ?? (_chartofAccountDropDownRepository = new GenericRepository<ChartofAccountDropDown_Result>(_context)); }
        }

        private IGenericRepository<GeneralEntryDetail_Result> _generalEntryDetailRepository;
        public IGenericRepository<GeneralEntryDetail_Result> GeneralEntryDetailRepository
        {
            get { return _generalEntryDetailRepository ?? (_generalEntryDetailRepository = new GenericRepository<GeneralEntryDetail_Result>(_context)); }
        }

        private IGenericRepository<ReplacementAvailableGuards_Result> _replacementAvailableGuardsRepository;
        public IGenericRepository<ReplacementAvailableGuards_Result> ReplacementAvailableGuardsRepository
        {
            get { return _replacementAvailableGuardsRepository ?? (_replacementAvailableGuardsRepository = new GenericRepository<ReplacementAvailableGuards_Result>(_context)); }
        }

        private IGenericRepository<StockBalance_Result> _stockBalanceRepository;
        public IGenericRepository<StockBalance_Result> StockBalanceRepository
        {
            get { return _stockBalanceRepository ?? (_stockBalanceRepository = new GenericRepository<StockBalance_Result>(_context)); }
        }

        private IGenericRepository<GuardScheduleDetailGuardLeave_Result> _guardScheduleDetailGuardLeaveRepository;
        public IGenericRepository<GuardScheduleDetailGuardLeave_Result> GuardScheduleDetailGuardLeaveRepository
        {
            get { return _guardScheduleDetailGuardLeaveRepository ?? (_guardScheduleDetailGuardLeaveRepository = new GenericRepository<GuardScheduleDetailGuardLeave_Result>(_context)); }
        }

        private IGenericRepository<ReminderUserProfileTop_Result> _reminderUserProfileTopRepository;
        public IGenericRepository<ReminderUserProfileTop_Result> ReminderUserProfileTopRepository
        {
            get { return _reminderUserProfileTopRepository ?? (_reminderUserProfileTopRepository = new GenericRepository<ReminderUserProfileTop_Result>(_context)); }
        }

        private IGenericRepository<ClientContractClientDropDows_Result> _clientContractClientDropDowsRepository;
        public IGenericRepository<ClientContractClientDropDows_Result> ClientContractClientDropDowsRepository
        {
            get { return _clientContractClientDropDowsRepository ?? (_clientContractClientDropDowsRepository = new GenericRepository<ClientContractClientDropDows_Result>(_context)); }
        }

        private IGenericRepository<UserProfileEmployeeDropDownMenu_Result> _userProfileEmployeeDropDownMenuRepository;
        public IGenericRepository<UserProfileEmployeeDropDownMenu_Result> UserProfileEmployeeDropDownMenuRepository
        {
            get { return _userProfileEmployeeDropDownMenuRepository ?? (_userProfileEmployeeDropDownMenuRepository = new GenericRepository<UserProfileEmployeeDropDownMenu_Result>(_context)); }
        }

        private IGenericRepository<ManyMenuEditUserID_Result> _manyMenuEditUserIDRepository;
        public IGenericRepository<ManyMenuEditUserID_Result> ManyMenuEditUserIDRepository
        {
            get { return _manyMenuEditUserIDRepository ?? (_manyMenuEditUserIDRepository = new GenericRepository<ManyMenuEditUserID_Result>(_context)); }
        }

        private IGenericRepository<UserRightsList_Result> _userRightsListRepository;
        public IGenericRepository<UserRightsList_Result> UserRightsListRepository
        {
            get { return _userRightsListRepository ?? (_userRightsListRepository = new GenericRepository<UserRightsList_Result>(_context)); }
        }

        private IGenericRepository<UserMenuRights_Result> _userMenuRightsRepository;
        public IGenericRepository<UserMenuRights_Result> UserMenuRightsRepository
        {
            get { return _userMenuRightsRepository ?? (_userMenuRightsRepository = new GenericRepository<UserMenuRights_Result>(_context)); }
        }

        private IGenericRepository<UserProfileEmployeeDropDown_Result> _userProfileEmployeeDropDownRepository;
        public IGenericRepository<UserProfileEmployeeDropDown_Result> UserProfileEmployeeDropDownRepository
        {
            get { return _userProfileEmployeeDropDownRepository ?? (_userProfileEmployeeDropDownRepository = new GenericRepository<UserProfileEmployeeDropDown_Result>(_context)); }
        }

        private IGenericRepository<GuardLeavesList_Result> _guardLeavesListRepository;
        public IGenericRepository<GuardLeavesList_Result> GuardLeavesListRepository
        {
            get { return _guardLeavesListRepository ?? (_guardLeavesListRepository = new GenericRepository<GuardLeavesList_Result>(_context)); }
        }

        private IGenericRepository<BillingPrint_Result> _billingPrintRepository;
        public IGenericRepository<BillingPrint_Result> BillingPrintRepository
        {
            get { return _billingPrintRepository ?? (_billingPrintRepository = new GenericRepository<BillingPrint_Result>(_context)); }
        }

        private IGenericRepository<AttendanceReport_Result> _attendanceReportRepository;
        public IGenericRepository<AttendanceReport_Result> AttendanceReportRepository
        {
            get { return _attendanceReportRepository ?? (_attendanceReportRepository = new GenericRepository<AttendanceReport_Result>(_context)); }
        }

        private IGenericRepository<SalaryMasterDetailHeadID_Result> _salaryMasterDetailHeadIDRepository;
        public IGenericRepository<SalaryMasterDetailHeadID_Result> SalaryMasterDetailHeadIDRepository
        {
            get { return _salaryMasterDetailHeadIDRepository ?? (_salaryMasterDetailHeadIDRepository = new GenericRepository<SalaryMasterDetailHeadID_Result>(_context)); }
        }

        private IGenericRepository<GuardsListForSalary_Result> _guardsListForSalaryRepository;
        public IGenericRepository<GuardsListForSalary_Result> GuardsListForSalaryRepository
        {
            get { return _guardsListForSalaryRepository ?? (_guardsListForSalaryRepository = new GenericRepository<GuardsListForSalary_Result>(_context)); }
        }

        private IGenericRepository<BillingMasterDetailHeadID_Result> _billingMasterDetailHeadIDRepository;
        public IGenericRepository<BillingMasterDetailHeadID_Result> BillingMasterDetailHeadIDRepository
        {
            get { return _billingMasterDetailHeadIDRepository ?? (_billingMasterDetailHeadIDRepository = new GenericRepository<BillingMasterDetailHeadID_Result>(_context)); }
        }

        private IGenericRepository<ClientContratListForBilling_Result> _clientContratListForBillingRepository;
        public IGenericRepository<ClientContratListForBilling_Result> ClientContratListForBillingRepository
        {
            get { return _clientContratListForBillingRepository ?? (_clientContratListForBillingRepository = new GenericRepository<ClientContratListForBilling_Result>(_context)); }
        }

        private IGenericRepository<AbsentGuardsForReplacement_Result> _absentGuardsForReplacementRepository;
        public IGenericRepository<AbsentGuardsForReplacement_Result> AbsentGuardsForReplacementRepository
        {
            get { return _absentGuardsForReplacementRepository ?? (_absentGuardsForReplacementRepository = new GenericRepository<AbsentGuardsForReplacement_Result>(_context)); }
        }

        private IGenericRepository<AttendanceMasterDetailEdit_Result> _attendanceMasterDetailEditRepository;
        public IGenericRepository<AttendanceMasterDetailEdit_Result> AttendanceMasterDetailEditRepository
        {
            get { return _attendanceMasterDetailEditRepository ?? (_attendanceMasterDetailEditRepository = new GenericRepository<AttendanceMasterDetailEdit_Result>(_context)); }
        }

        private IGenericRepository<SalaryList_Result> _salaryListRepository;
        public IGenericRepository<SalaryList_Result> SalaryListRepository
        {
            get { return _salaryListRepository ?? (_salaryListRepository = new GenericRepository<SalaryList_Result>(_context)); }
        }

        private IGenericRepository<BillingList_Result> _billingListRepository;
        public IGenericRepository<BillingList_Result> BillingListRepository
        {
            get { return _billingListRepository ?? (_billingListRepository = new GenericRepository<BillingList_Result>(_context)); }
        }

        private IGenericRepository<ChartOfAccountList_Result> _chartOfAccountListRepository;
        public IGenericRepository<ChartOfAccountList_Result> ChartOfAccountListRepository
        {
            get { return _chartOfAccountListRepository ?? (_chartOfAccountListRepository = new GenericRepository<ChartOfAccountList_Result>(_context)); }
        }

        private IGenericRepository<ChartofAccountHeadAccount_Result> _chartofAccountHeadAccountRepository;
        public IGenericRepository<ChartofAccountHeadAccount_Result> ChartofAccountHeadAccountRepository
        {
            get { return _chartofAccountHeadAccountRepository ?? (_chartofAccountHeadAccountRepository = new GenericRepository<ChartofAccountHeadAccount_Result>(_context)); }
        }

        private IGenericRepository<StockAssignmentList_Result> _stockAssignmentListRepository;
        public IGenericRepository<StockAssignmentList_Result> StockAssignmentListRepository
        {
            get { return _stockAssignmentListRepository ?? (_stockAssignmentListRepository = new GenericRepository<StockAssignmentList_Result>(_context)); }
        }

        private IGenericRepository<StockTransferList_Result> _stockTransferListRepository;
        public IGenericRepository<StockTransferList_Result> StockTransferListRepository
        {
            get { return _stockTransferListRepository ?? (_stockTransferListRepository = new GenericRepository<StockTransferList_Result>(_context)); }
        }

        private IGenericRepository<StockList_Result> _stockListRepository;
        public IGenericRepository<StockList_Result> StockListRepository
        {
            get { return _stockListRepository ?? (_stockListRepository = new GenericRepository<StockList_Result>(_context)); }
        }

        private IGenericRepository<UsersProfileBranchesDropDown_Result> _usersProfileBranchesDropDownRepository;
        public IGenericRepository<UsersProfileBranchesDropDown_Result> UsersProfileBranchesDropDownRepository
        {
            get { return _usersProfileBranchesDropDownRepository ?? (_usersProfileBranchesDropDownRepository = new GenericRepository<UsersProfileBranchesDropDown_Result>(_context)); }
        }

        private IGenericRepository<VendorDropDown_Result> _vendorDropDownRepository;
        public IGenericRepository<VendorDropDown_Result> VendorDropDownRepository
        {
            get { return _vendorDropDownRepository ?? (_vendorDropDownRepository = new GenericRepository<VendorDropDown_Result>(_context)); }
        }

        private IGenericRepository<LedgerList_Result> _ledgerListRepository;
        public IGenericRepository<LedgerList_Result> LedgerListRepository
        {
            get { return _ledgerListRepository ?? (_ledgerListRepository = new GenericRepository<LedgerList_Result>(_context)); }
        }

        private IGenericRepository<VoucherHeadList_Result> _voucherHeadListRepository;
        public IGenericRepository<VoucherHeadList_Result> VoucherHeadListRepository
        {
            get { return _voucherHeadListRepository ?? (_voucherHeadListRepository = new GenericRepository<VoucherHeadList_Result>(_context)); }
        }

        private IGenericRepository<VoucherOpeningBalance_Result> _voucherOpeningBalanceRepository;
        public IGenericRepository<VoucherOpeningBalance_Result> VoucherOpeningBalanceRepository
        {
            get { return _voucherOpeningBalanceRepository ?? (_voucherOpeningBalanceRepository = new GenericRepository<VoucherOpeningBalance_Result>(_context)); }
        }

        private IGenericRepository<GuardsListForAttendance_Result> _guardsListForAttendanceRepository;
        public IGenericRepository<GuardsListForAttendance_Result> GuardsListForAttendanceRepository
        {
            get { return _guardsListForAttendanceRepository ?? (_guardsListForAttendanceRepository = new GenericRepository<GuardsListForAttendance_Result>(_context)); }
        }

        private IGenericRepository<AttendanceMasterAndDetailList_Result> _attendanceMasterAndDetailListRepository;
        public IGenericRepository<AttendanceMasterAndDetailList_Result> AttendanceMasterAndDetailListRepository
        {
            get { return _attendanceMasterAndDetailListRepository ?? (_attendanceMasterAndDetailListRepository = new GenericRepository<AttendanceMasterAndDetailList_Result>(_context)); }
        }

        private IGenericRepository<ClientsContractList_Result> _clientsContractListRepository;
        public IGenericRepository<ClientsContractList_Result> ClientsContractListRepository
        {
            get { return _clientsContractListRepository ?? (_clientsContractListRepository = new GenericRepository<ClientsContractList_Result>(_context)); }
        }

        private IGenericRepository<ScheduledMasterAndDetailList_Result> _scheduledMasterAndDetailListRepository;
        public IGenericRepository<ScheduledMasterAndDetailList_Result> ScheduledMasterAndDetailListRepository
        {
            get { return _scheduledMasterAndDetailListRepository ?? (_scheduledMasterAndDetailListRepository = new GenericRepository<ScheduledMasterAndDetailList_Result>(_context)); }
        }

        private IGenericRepository<FindAvailableGuards_Result> _findAvailableGuardsRepository;
        public IGenericRepository<FindAvailableGuards_Result> FindAvailableGuardsRepository
        {
            get { return _findAvailableGuardsRepository ?? (_findAvailableGuardsRepository = new GenericRepository<FindAvailableGuards_Result>(_context)); }
        }

        private IGenericRepository<VendorList_Result> _vendorListRepository;
        public IGenericRepository<VendorList_Result> VendorListRepository
        {
            get { return _vendorListRepository ?? (_vendorListRepository = new GenericRepository<VendorList_Result>(_context)); }
        }

        private IGenericRepository<GuardDropDown_Result> _guardDropDownRepository;
        public IGenericRepository<GuardDropDown_Result> GuardDropDownRepository
        {
            get { return _guardDropDownRepository ?? (_guardDropDownRepository = new GenericRepository<GuardDropDown_Result>(_context)); }
        }

        private IGenericRepository<FiringRecordList_Result> _firingRecordListRepository;
        public IGenericRepository<FiringRecordList_Result> FiringRecordListRepository
        {
            get { return _firingRecordListRepository ?? (_firingRecordListRepository = new GenericRepository<FiringRecordList_Result>(_context)); }
        }

        private IGenericRepository<MaintenanceRecordList_Result> _maintenanceRecordListRepository;
        public IGenericRepository<MaintenanceRecordList_Result> MaintenanceRecordListRepository
        {
            get { return _maintenanceRecordListRepository ?? (_maintenanceRecordListRepository = new GenericRepository<MaintenanceRecordList_Result>(_context)); }
        }

        private IGenericRepository<ClientDropDown_Result> _clientDropDownRepository;
        public IGenericRepository<ClientDropDown_Result> ClientDropDownRepository
        {
            get { return _clientDropDownRepository ?? (_clientDropDownRepository = new GenericRepository<ClientDropDown_Result>(_context)); }
        }

        private IGenericRepository<ClientsFeedbackList_Result> _clientsFeedbackListRepository;
        public IGenericRepository<ClientsFeedbackList_Result> ClientsFeedbackListRepository
        {
            get { return _clientsFeedbackListRepository ?? (_clientsFeedbackListRepository = new GenericRepository<ClientsFeedbackList_Result>(_context)); }
        }

        private IGenericRepository<GuardsList_Result> _guardsListRepository;
        public IGenericRepository<GuardsList_Result> GuardsListRepository
        {
            get { return _guardsListRepository ?? (_guardsListRepository = new GenericRepository<GuardsList_Result>(_context)); }
        }

        private IGenericRepository<ClientsList_Result> _clientsListRepository;
        public IGenericRepository<ClientsList_Result> ClientsListRepository
        {
            get { return _clientsListRepository ?? (_clientsListRepository = new GenericRepository<ClientsList_Result>(_context)); }
        }

        private IGenericRepository<ReminderUserProfile_Result> _reminderUserProfileRepository;
        public IGenericRepository<ReminderUserProfile_Result> ReminderUserProfileRepository
        {
            get { return _reminderUserProfileRepository ?? (_reminderUserProfileRepository = new GenericRepository<ReminderUserProfile_Result>(_context)); }
        }

        private IGenericRepository<ItemGroupItemList_Result> _itemGroupItemListRepository;
        public IGenericRepository<ItemGroupItemList_Result> ItemGroupItemListRepository
        {
            get { return _itemGroupItemListRepository ?? (_itemGroupItemListRepository = new GenericRepository<ItemGroupItemList_Result>(_context)); }
        }

        private IGenericRepository<UserProfileEmployeeList_Result> _userProfileEmployeeListRepository;
        public IGenericRepository<UserProfileEmployeeList_Result> UserProfileEmployeeListRepository
        {
            get { return _userProfileEmployeeListRepository ?? (_userProfileEmployeeListRepository = new GenericRepository<UserProfileEmployeeList_Result>(_context)); }
        }

        private IGenericRepository<UserProfileValidate_Result> _userProfileValidateRepository;
        public IGenericRepository<UserProfileValidate_Result> UserProfileValidateRepository
        {
            get { return _userProfileValidateRepository ?? (_userProfileValidateRepository = new GenericRepository<UserProfileValidate_Result>(_context)); }
        }

        private IGenericRepository<UserProfileEmailExsit_Result> _userProfileEmailExsitRepository;
        public IGenericRepository<UserProfileEmailExsit_Result> UserProfileEmailExsitRepository
        {
            get { return _userProfileEmailExsitRepository ?? (_userProfileEmailExsitRepository = new GenericRepository<UserProfileEmailExsit_Result>(_context)); }
        }

        private IGenericRepository<UserProfileLocationsDropDown_Result> _userProfileLocationsRepository;
        public IGenericRepository<UserProfileLocationsDropDown_Result> UserProfileLocationsRepository
        {
            get { return _userProfileLocationsRepository ?? (_userProfileLocationsRepository = new GenericRepository<UserProfileLocationsDropDown_Result>(_context)); }
        }

        private IGenericRepository<UsersProfileOrganizationDropDown_Result> _usersProfileOrganizationRepository;
        public IGenericRepository<UsersProfileOrganizationDropDown_Result> UsersProfileOrganizationRepository
        {
            get { return _usersProfileOrganizationRepository ?? (_usersProfileOrganizationRepository = new GenericRepository<UsersProfileOrganizationDropDown_Result>(_context)); }
        }

        //tables
        
        private IGenericRepository<ActivityLog> _activityLogRepository;
        public IGenericRepository<ActivityLog> ActivityLogRepository
        {
            get { return _activityLogRepository ?? (_activityLogRepository = new GenericRepository<ActivityLog>(_context)); }
        }

        private IGenericRepository<AttendanceDetail> _attendanceDetailRepository;
        public IGenericRepository<AttendanceDetail> AttendanceDetailRepository
        {
            get { return _attendanceDetailRepository ?? (_attendanceDetailRepository = new GenericRepository<AttendanceDetail>(_context)); }
        }

        private IGenericRepository<AttendanceMaster> _attendanceMasterRepository;
        public IGenericRepository<AttendanceMaster> AttendanceMasterRepository
        {
            get { return _attendanceMasterRepository ?? (_attendanceMasterRepository = new GenericRepository<AttendanceMaster>(_context)); }
        }

        private IGenericRepository<BillingDetail> _billingDetailRepository;
        public IGenericRepository<BillingDetail> BillingDetailRepository
        {
            get { return _billingDetailRepository ?? (_billingDetailRepository = new GenericRepository<BillingDetail>(_context)); }
        }

        private IGenericRepository<BillingHead> _billingHeadRepository;
        public IGenericRepository<BillingHead> BillingHeadRepository
        {
            get { return _billingHeadRepository ?? (_billingHeadRepository = new GenericRepository<BillingHead>(_context)); }
        }

        private IGenericRepository<ChartofAccount> _chartofAccountRepository;
        public IGenericRepository<ChartofAccount> ChartofAccountRepository
        {
            get { return _chartofAccountRepository ?? (_chartofAccountRepository = new GenericRepository<ChartofAccount>(_context)); }
        }

        private IGenericRepository<Client> _clientsRepository;
        public IGenericRepository<Client> ClientsRepository
        {
            get { return _clientsRepository ?? (_clientsRepository = new GenericRepository<Client>(_context)); }
        }

        private IGenericRepository<ClientsContract> _clientsContractRepository;
        public IGenericRepository<ClientsContract> ClientsContractRepository
        {
            get { return _clientsContractRepository ?? (_clientsContractRepository = new GenericRepository<ClientsContract>(_context)); }
        }

        private IGenericRepository<ClientsFeedback> _clientsFeedbackRepository;
        public IGenericRepository<ClientsFeedback> ClientsFeedbackRepository
        {
            get { return _clientsFeedbackRepository ?? (_clientsFeedbackRepository = new GenericRepository<ClientsFeedback>(_context)); }
        }

        private IGenericRepository<FiringRecord> _firingRecordRepository;
        public IGenericRepository<FiringRecord> FiringRecordRepository
        {
            get { return _firingRecordRepository ?? (_firingRecordRepository = new GenericRepository<FiringRecord>(_context)); }
        }

        private IGenericRepository<Guard> _guardRepository;
        public IGenericRepository<Guard> GuardRepository
        {
            get { return _guardRepository ?? (_guardRepository = new GenericRepository<Guard>(_context)); }
        }

        private IGenericRepository<GuardsAttachment> _guardsAttachmentsRepository;
        public IGenericRepository<GuardsAttachment> GuardsAttachmentsRepository
        {
            get { return _guardsAttachmentsRepository ?? (_guardsAttachmentsRepository = new GenericRepository<GuardsAttachment>(_context)); }
        }

        private IGenericRepository<GuardsEducation> _guardsEducationRepository;
        public IGenericRepository<GuardsEducation> GuardsEducationRepository
        {
            get { return _guardsEducationRepository ?? (_guardsEducationRepository = new GenericRepository<GuardsEducation>(_context)); }
        }

        private IGenericRepository<GuardsLeave> _guardsLeaveRepository;
        public IGenericRepository<GuardsLeave> GuardsLeaveRepository
        {
            get { return _guardsLeaveRepository ?? (_guardsLeaveRepository = new GenericRepository<GuardsLeave>(_context)); }
        }
        
        private IGenericRepository<Item> _itemRepository;
        public IGenericRepository<Item> ItemRepository
        {
            get { return _itemRepository ?? (_itemRepository = new GenericRepository<Item>(_context)); }
        }

        private IGenericRepository<ItemGroup> _itemGroupRepository;
        public IGenericRepository<ItemGroup> ItemGroupRepository
        {
            get { return _itemGroupRepository ?? (_itemGroupRepository = new GenericRepository<ItemGroup>(_context)); }
        }

        private IGenericRepository<MainMenu> _mainMenuRepository;
        public IGenericRepository<MainMenu> MainMenuRepository
        {
            get { return _mainMenuRepository ?? (_mainMenuRepository = new GenericRepository<MainMenu>(_context)); }
        }

        private IGenericRepository<MaintenanceRecord> _maintenanceRecordRepository;
        public IGenericRepository<MaintenanceRecord> MaintenanceRecordRepository
        {
            get { return _maintenanceRecordRepository ?? (_maintenanceRecordRepository = new GenericRepository<MaintenanceRecord>(_context)); }
        }

        private IGenericRepository<ManyMenu> _manyMenuRepository;
        public IGenericRepository<ManyMenu> ManyMenuRepository
        {
            get { return _manyMenuRepository ?? (_manyMenuRepository = new GenericRepository<ManyMenu>(_context)); }
        }

        private IGenericRepository<Policy> _policyRepository;
        public IGenericRepository<Policy> PolicyRepository
        {
            get { return _policyRepository ?? (_policyRepository = new GenericRepository<Policy>(_context)); }
        }

        private IGenericRepository<Process> _processRepository;
        public IGenericRepository<Process> ProcessRepository
        {
            get { return _processRepository ?? (_processRepository = new GenericRepository<Process>(_context)); }
        }

        private IGenericRepository<Reminder> _reminderRepository;
        public IGenericRepository<Reminder> ReminderRepository
        {
            get { return _reminderRepository ?? (_reminderRepository = new GenericRepository<Reminder>(_context)); }
        }

        private IGenericRepository<SalaryDetail> _salaryDetailRepository;
        public IGenericRepository<SalaryDetail> SalaryDetailRepository
        {
            get { return _salaryDetailRepository ?? (_salaryDetailRepository = new GenericRepository<SalaryDetail>(_context)); }
        }

        private IGenericRepository<SalaryHead> _salaryHeadRepository;
        public IGenericRepository<SalaryHead> SalaryHeadRepository
        {
            get { return _salaryHeadRepository ?? (_salaryHeadRepository = new GenericRepository<SalaryHead>(_context)); }
        }

        private IGenericRepository<ScheduleDetail> _scheduleDetailRepository;
        public IGenericRepository<ScheduleDetail> ScheduleDetailRepository
        {
            get { return _scheduleDetailRepository ?? (_scheduleDetailRepository = new GenericRepository<ScheduleDetail>(_context)); }
        }

        private IGenericRepository<ScheduleMaster> _scheduleMasterRepository;
        public IGenericRepository<ScheduleMaster> ScheduleMasterRepository
        {
            get { return _scheduleMasterRepository ?? (_scheduleMasterRepository = new GenericRepository<ScheduleMaster>(_context)); }
        }

        private IGenericRepository<Stock> _stockRepository;
        public IGenericRepository<Stock> StockRepository
        {
            get { return _stockRepository ?? (_stockRepository = new GenericRepository<Stock>(_context)); }
        }

        private IGenericRepository<StockAssignment> _stockAssignmentRepository;
        public IGenericRepository<StockAssignment> StockAssignmentRepository
        {
            get { return _stockAssignmentRepository ?? (_stockAssignmentRepository = new GenericRepository<StockAssignment>(_context)); }
        }

        private IGenericRepository<StockTransfer> _stockTransferRepository;
        public IGenericRepository<StockTransfer> StockTransferRepository
        {
            get { return _stockTransferRepository ?? (_stockTransferRepository = new GenericRepository<StockTransfer>(_context)); }
        }

        private IGenericRepository<SubMenu> _subMenuRepository;
        public IGenericRepository<SubMenu> SubMenuRepository
        {
            get { return _subMenuRepository ?? (_subMenuRepository = new GenericRepository<SubMenu>(_context)); }
        }

        private IGenericRepository<UsersProfile> _usersProfileRepository;
        public IGenericRepository<UsersProfile> UsersProfileRepository
        {
            get { return _usersProfileRepository ?? (_usersProfileRepository = new GenericRepository<UsersProfile>(_context)); }
        }

        private IGenericRepository<Vendor> _vendorRepository;
        public IGenericRepository<Vendor> VendorRepository
        {
            get { return _vendorRepository ?? (_vendorRepository = new GenericRepository<Vendor>(_context)); }
        }

        private IGenericRepository<VoucherDetail> _voucherDetailRepository;
        public IGenericRepository<VoucherDetail> VoucherDetailRepository
        {
            get { return _voucherDetailRepository ?? (_voucherDetailRepository = new GenericRepository<VoucherDetail>(_context)); }
        }

        private IGenericRepository<VoucherHead> _voucherHeadRepository;
        public IGenericRepository<VoucherHead> VoucherHeadRepository
        {
            get { return _voucherHeadRepository ?? (_voucherHeadRepository = new GenericRepository<VoucherHead>(_context)); }
        }


        //lookup
        private IGenericRepository<AccountGroup> _accountGroupRepository;
        public IGenericRepository<AccountGroup> AccountGroupRepository
        {
            get { return _accountGroupRepository ?? (_accountGroupRepository = new GenericRepository<AccountGroup>(_context)); }
        }

        private IGenericRepository<AssignmentType> _assignmentTypeRepository;
        public IGenericRepository<AssignmentType> AssignmentTypeRepository
        {
            get { return _assignmentTypeRepository ?? (_assignmentTypeRepository = new GenericRepository<AssignmentType>(_context)); }
        }
        
        private IGenericRepository<AttendanceStatu> _attendanceStatusRepository;
        public IGenericRepository<AttendanceStatu> AttendanceStatusRepository
        {
            get { return _attendanceStatusRepository ?? (_attendanceStatusRepository = new GenericRepository<AttendanceStatu>(_context)); }
        }

        private IGenericRepository<ClientsType> _clientsTypeRepository;
        public IGenericRepository<ClientsType> ClientsTypeRepository
        {
            get { return _clientsTypeRepository ?? (_clientsTypeRepository = new GenericRepository<ClientsType>(_context)); }
        }

        private IGenericRepository<ContractStatu> _contractStatusRepository;
        public IGenericRepository<ContractStatu> ContractStatusRepository
        {
            get { return _contractStatusRepository ?? (_contractStatusRepository = new GenericRepository<ContractStatu>(_context)); }
        }

        private IGenericRepository<GuardsStatu> _guardsStatusRepository;
        public IGenericRepository<GuardsStatu> GuardsStatusRepository
        {
            get { return _guardsStatusRepository ?? (_guardsStatusRepository = new GenericRepository<GuardsStatu>(_context)); }
        }

        private IGenericRepository<GuardsType> _guardsTypeRepository;
        public IGenericRepository<GuardsType> GuardsTypeRepository
        {
            get { return _guardsTypeRepository ?? (_guardsTypeRepository = new GenericRepository<GuardsType>(_context)); }
        }

        private IGenericRepository<Note> _noteRepository;
        public IGenericRepository<Note> NoteRepository
        {
            get { return _noteRepository ?? (_noteRepository = new GenericRepository<Note>(_context)); }
        }

        private IGenericRepository<ReminderStatu> _reminderStatusRepository;
        public IGenericRepository<ReminderStatu> ReminderStatusRepository
        {
            get { return _reminderStatusRepository ?? (_reminderStatusRepository = new GenericRepository<ReminderStatu>(_context)); }
        }

        private IGenericRepository<ShiftType> _shiftTypeRepository;
        public IGenericRepository<ShiftType> ShiftTypeRepository
        {
            get { return _shiftTypeRepository ?? (_shiftTypeRepository = new GenericRepository<ShiftType>(_context)); }
        }

        private IGenericRepository<StockType> _stockTypeRepository;
        public IGenericRepository<StockType> StockTypeRepository
        {
            get { return _stockTypeRepository ?? (_stockTypeRepository = new GenericRepository<StockType>(_context)); }
        }

        private IGenericRepository<UsersProfileStatu> _usersProfileStatusRepository;
        public IGenericRepository<UsersProfileStatu> UsersProfileStatusRepository
        {
            get { return _usersProfileStatusRepository ?? (_usersProfileStatusRepository = new GenericRepository<UsersProfileStatu>(_context)); }
        }

        private IGenericRepository<VoucherType> _voucherTypeRepository;
        public IGenericRepository<VoucherType> VoucherTypeRepository
        {
            get { return _voucherTypeRepository ?? (_voucherTypeRepository = new GenericRepository<VoucherType>(_context)); }
        }


        //methods
        public void Save()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleExecption(ex);
            }
        }
        public virtual DataTable GetDataTable(string query)
        {
            var da = new SqlDataAdapter();
            var dt = new DataTable();
            var cmd = new SqlCommand
            {
                Connection =
                    new SqlConnection(_context.Database.Connection.ConnectionString.ToString(CultureInfo.InvariantCulture)),
                CommandTimeout = 120,
                CommandType = CommandType.Text,
                CommandText = query
            };
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }
        public virtual DataTable ExecSp(string spName, Dictionary<string, string> parameters)
        {
            var da = new SqlDataAdapter();
            var dt = new DataTable();
            var cmd = new SqlCommand
            {
                Connection =
                    new SqlConnection(_context.Database.Connection.ConnectionString.ToString(CultureInfo.InvariantCulture)),
                CommandTimeout = 120,
                CommandType = CommandType.StoredProcedure,
                CommandText = spName
            };
            foreach (var parameter in parameters)
            {
                cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);
            }
            da.SelectCommand = cmd;
            da.Fill(dt);
            return dt;
        }
        private bool _disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this._disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
