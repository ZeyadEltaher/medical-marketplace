using Medical.BLL.Common;
using Medical.BLL.DTOs.License;

namespace Medical.BLL.ResultModels.License
{
    public class LicenseGetEditModelResult
    {
        public bool IsCompleted { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;
        public LicenseFailureReason? FailureReason { get; private set; }
        public LicenseEditDto Model { get; private set; } = null!;

        public static LicenseGetEditModelResult Success (LicenseEditDto model)
        {
            return new LicenseGetEditModelResult
            {
                IsCompleted = true,
                Model = model,
            };
        }

        public static LicenseGetEditModelResult Failure(string errorMessage, LicenseFailureReason? failureReason = null)
        {
            return new LicenseGetEditModelResult {
                IsCompleted = false,
                ErrorMessage = errorMessage,
                FailureReason = failureReason,
            };
        }
    }
}
