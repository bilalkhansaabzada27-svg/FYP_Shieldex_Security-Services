using SSS.Repo.AdminDTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Xml.Linq;

namespace SSS.Repo
{
    public class HRPayrollRepository
    {
        private readonly string _hrPayrollConnection;

        public HRPayrollRepository()
        {
            _hrPayrollConnection = ConfigurationManager.AppSettings["connectionString"].ToString();
        }

        public List<DocumentTypeDropDTO> GetGuardDocumentTypeDropList()
        {
            using (IDbConnection connection = new SqlConnection(_hrPayrollConnection))
            {
                return connection.Query<DocumentTypeDropDTO>("SELECT DocTypeID, TypeTitle FROM DocumentTypes", commandType: CommandType.Text).AsList();
            }
        }

        public List<GuardDocumentsDTO> GetGuardsDocuments(int orgId, int branchId, long guardId, int guardTypeId)
        {
            using (IDbConnection db = new SqlConnection(_hrPayrollConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OrgId", orgId, DbType.Int32);
                parameters.Add("@BranchId", branchId, DbType.Int32);
                parameters.Add("@GuardId", guardId, DbType.Int64);
                parameters.Add("@GuardTypeId", guardTypeId, DbType.Int32);

                var result = db.Query<GuardDocumentsDTO>(
                    "[dbo].[GetGuardsDocuments]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();

                return result;
            }
        }

        public void CreateGuardDocument(GuardDocumentsDTO document)
        {
            using (IDbConnection db = new SqlConnection(_hrPayrollConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OrganizationId", document.Organization_ID);
                parameters.Add("@BranchID", document.Branch_ID);
                parameters.Add("@DocTypeID", document.DocTypeID);
                parameters.Add("@GuardID", document.Guards_ID);
                parameters.Add("@DocumentUrl", document.DocumentUrl);
                parameters.Add("@DocumentName", document.DocumentName);
                parameters.Add("@IssueDate", document.IssueDate);
                parameters.Add("@ExpiryDate", document.ExpiryDate);
                parameters.Add("@CreateDateTime", document.CreateDateTime);

                db.Execute("CreateGuardDocument", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public void UpdateDocument(GuardDocumentsDTO document)
        {
            using (var connection = new SqlConnection(_hrPayrollConnection))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@DocumentID", document.DocumentID);
                parameters.Add("@Organization_ID", document.Organization_ID);
                parameters.Add("@Branch_ID", document.Branch_ID);
                parameters.Add("@DocTypeID", document.DocTypeID);
                parameters.Add("@Guards_ID", document.Guards_ID);
                parameters.Add("@DocumentUrl", document.DocumentUrl);
                parameters.Add("@DocumentName", document.DocumentName);
                parameters.Add("@IssueDate", document.IssueDate);
                parameters.Add("@ExpiryDate", document.ExpiryDate);
                parameters.Add("@CreateDateTime", document.CreateDateTime);

                connection.Execute(
                    "UpdateGuardDocument",
                    parameters,
                    commandType: CommandType.StoredProcedure);
            }
        }


        public GuardDocumentsDTO GetDocumentById(int documentID)
        {
            using (IDbConnection db = new SqlConnection(_hrPayrollConnection))
            {
                return db.Query<GuardDocumentsDTO>("GetGuardDocument", new { DocumentID = documentID }, commandType: CommandType.StoredProcedure).SingleOrDefault();
            }
        }

    }
}
