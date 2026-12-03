using Medical.BLL.Common;
using Medical.BLL.DTOs.License;

namespace Medical.BLL.Helpers
{
    public static class LicenseHelper
    {
        public static CachedDocumentStatus CheckCachedDocumentStatus(this LicenseCreateDto model, byte[]? documentBytes)
        {
            // Missing means it expired (10 minutes),
            // It cannot mean that the file was never uploaded,
            // Because this method is never executed unless (LicenseDocumnet is null && CachedDocumentFileName is not null).
            
            if (documentBytes is null || documentBytes.Length == 0)
            {   
                return CachedDocumentStatus.Expired;
            }
            return CachedDocumentStatus.Exists;
        }      
    }
}