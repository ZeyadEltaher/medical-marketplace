using Medical.BLL.Common;
using Medical.BLL.DTOs.License;

namespace Medical.BLL.ResultModels.License
{
    public class LicenseGetDetailsModelResult
    {
        public bool IsCompleted { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;
        public LicenseFailureReason? FailureReason { get; private set; }
        public LicenseDetailsDto Model { get; private set; } = null!;

        public static LicenseGetDetailsModelResult Success (LicenseDetailsDto model)
        {
            return new LicenseGetDetailsModelResult
            {
                IsCompleted = true,
                Model = model,
            };
        }

        public static LicenseGetDetailsModelResult Failure(string errorMessage, LicenseFailureReason? failureReason = null)
        {
            return new LicenseGetDetailsModelResult {
                IsCompleted = false,
                ErrorMessage = errorMessage,
                FailureReason = failureReason,
            };
        }
    }
}
