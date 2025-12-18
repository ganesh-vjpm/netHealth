using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using NetHealth.DocumentEntities.ClinicalSummaryClasses;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentLibraryRepository : IDocumentLibraryRepository
    {
        private readonly IDboContext<DocumentDataContext> _documentDataContext;

        public DocumentLibraryRepository(IDboContext<DocumentDataContext> documentDataContext)
        {
            _documentDataContext = documentDataContext;
        }

        public async Task<DocumentLibrary> GetDocument(int visitID, string documentType)
        {
            var spec = new DocumentLibrarySpecification()
            {
                visitID = visitID,
                documentType = documentType,
                Recactive = 1
            };
       
            return await _documentDataContext.GetEntityRepository<DocumentLibrary>().Filter(spec).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets list of documents/versions submitted previously 
        /// </summary>
        /// <param name="documentId">current/latest document id</param>
        /// <returns>List of documents which includes document id's and date submitted for each of those documents</returns>
        public async Task<List<DocumentHistoryEntity>> GetAllPreviousDocuments(int documentId)
        {
            var sql = @"With HistoricalTrail(DocumentID, PreviousDocumentID, DateAdded) As(
                SELECT DocumentID, PreviousDocumentID, DateAdded    
                FROM tbl_DocumentLibrary    
                WHERE DocumentID = @documentId      
                UNION ALL    
                SELECT dl.DocumentID, dl.PreviousDocumentID, dl.DateAdded   
                FROM tbl_DocumentLibrary dl   
                INNER JOIN HistoricalTrail h ON h.PreviousDocumentID = dl.DocumentID)
                SELECT DISTINCT DocumentID, DateAdded
                FROM HistoricalTrail 
                WHERE DocumentID <> @documentId   
                ORDER BY DateAdded DESC OPTION (MAXRECURSION 400)";

            var response = await _documentDataContext.Set<DocumentHistoryEntity>().FromSqlRaw($"{sql}", new SqlParameter("@documentId", documentId)).IgnoreQueryFilters()?.ToListAsync();
            return response;
        }
    }
}
