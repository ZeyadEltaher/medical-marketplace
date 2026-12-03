namespace Medical.BLL.Common
{
    public enum RequestFailureReason
    {
        LicenseNotFound,
        RequestNotFound,
        Unauthorized,
        RequestNotPending,
        LicenseNotPending,
        LicenseNotApproved,
        RequestAlreadySent,
    }
}
