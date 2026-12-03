using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Medical.BLL.Services.Interfaces;
using Medical.PL.ViewModels.AdminDashboard;
using Medical.BLL.Services;
using Medical.PL.ViewModels.License;
using Medical.DAL.Identity;
using Medical.BLL.DTOs.License;
using Medical.BLL.Common;
using Medical.BLL.Results;
using Medical.BLL.DTOs.AdminDashboard;
using Medical.PL.Mappers;
using Medical.BLL.DTOs.Search;

namespace Medical.PL.Controllers 
{
    [Route("dashboard")]
    [Authorize(Roles = nameof(RoleName.Admin))] 
    public class AdminDashboardController : Controller 
    { 
        private readonly IAdminDashboardServices _dashboardServices; 
        private readonly ILicenseServices _licenseServices;
        private readonly IAdminLicenseSearchServices _adminSearchServices;
        public AdminDashboardController(
            IAdminDashboardServices dashboardServices,
            ILicenseServices licenseServices,
            IAdminLicenseSearchServices adminSearchServices
        ){ 
            _dashboardServices = dashboardServices;
            _licenseServices = licenseServices;
            _adminSearchServices = adminSearchServices;
        } 
        
        [HttpGet]
        [Route("users")]
        public async Task<IActionResult> ListUsers() 
        {
            List<UserListViewModel> models = (await _dashboardServices.ListUsersAsync()).Data!.Select(x => x.ToViewModel()).ToList();
            return View("ListUsers", models);
        }

        [HttpGet]
        [Route("licenses")]
        public async Task<IActionResult> ListLicenses()
        {
            ViewBag.IsAdmin = true;
            ViewBag.IsPending = false;

            return View("ListLicenses", new List<LicenseListViewModel>());
        }

        [HttpGet]
        [Route("licenses/search")]
        public async Task<IActionResult> SearchLicenses([FromQuery] LicenseSearchRequestDto request, CancellationToken cancellationToken)
        {
            var result = await _adminSearchServices.SearchAsync(request, cancellationToken);
            if (!result.IsCompleted)
                return Problem(result.ErrorMessage, statusCode: StatusCodes.Status500InternalServerError);

            return Json(result.Data);
        }

        [HttpGet]
        [Route("users/{userId}")]
        public async Task<IActionResult> ViewUser(string userId) 
        {
            Result<UserDetailsDto> result = await _dashboardServices.GetUserDetailsModelAsync(userId);

            if (!result.IsCompleted)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;

                if (result.FailureReason is 
                    AdminFailureReason.UserNotFound)
                {
                    // give Admin a chance to see another user.
                    return RedirectToAction("ListUsers", "AdminDashboard");
                }

                // give Admin another chance to see the same user.
                return RedirectToAction("ViewUser", "AdminDashboard", new {userId}); // // redirect not just view (db failures require resending the request)
            }

            UserDetailsViewModel model = result.Model!.ToViewModel();

            return View("ViewUser", model);
        }

        [HttpGet]
        [Route("licenses/{licenseId}")]
        public async Task<IActionResult> ViewLicense(string licenseId) 
        {
            ViewBag.IsAdmin = true;

            Result<LicenseDetailsDto> result = await _licenseServices.GetLicenseDetailsModelAsync(licenseId, isAdmin:true);

            if (!result.IsCompleted)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;

                if (result.FailureReason is 
                    LicenseFailureReason.LicenseNotFound)
                {
                    // give Admin a chance to see another license.
                    return RedirectToAction("ListLicenses", "AdminDashboard");
                }

                // give Admin another chance to see the same license.
                return RedirectToAction("ViewLicense", "AdminDashboard", new {licenseId}); // // redirect not just view (db failures require resending the request)
            }

            LicenseDetailsViewModel model = result.Model!.ToViewModel();

            return View("ViewLicense", model);
        }

        [HttpPost]
        [Route("licenses/{licenseId}/approve")]
        public async Task<IActionResult> ApproveLicense(string licenseId, CancellationToken cancellationToken)
        {
            Result result = await _licenseServices.ApproveLicenseAsync(licenseId, cancellationToken);

            if (!result.IsCompleted)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;

                if (result.FailureReason is 
                    LicenseFailureReason.LicenseNotFound or
                    LicenseFailureReason.LicenseNotPending)
                {
                    // give Admin a chance to approve another license.
                    return RedirectToAction("ListPendingLicenses", "AdminDashboard");
                }

                // give Admin another chance to approve the same license.
                return RedirectToAction("ViewLicense", "AdminDashboard", new {licenseId});
            }
            
            TempData["SuccessMessage"] = result.SuccessMessage;

            return RedirectToAction("ListApprovedLicenses", "AdminDashboard");
        }

        [HttpPost]
        [Route("licenses/{licenseId}/reject")]
        public async Task<IActionResult> RejectLicense(string licenseId, CancellationToken cancellationToken)
        {
            Result result = await _licenseServices.RejectLicenseAsync(licenseId, cancellationToken);
        
            if (!result.IsCompleted)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;

                if (result.FailureReason is 
                    LicenseFailureReason.LicenseNotFound or
                    LicenseFailureReason.LicenseNotPending)
                {
                    // give Admin another chance to reject another license.
                    return RedirectToAction("ListPendingLicenses", "AdminDashboard");
                }

                // give Admin another chance to reject the same license.
                return RedirectToAction("ViewLicense", "AdminDashboard", new {licenseId});
            }
            
            TempData["SuccessMessage"] = result.SuccessMessage;

            return RedirectToAction("ListRejectedLicenses", "AdminDashboard");
        }

        [HttpGet]
        [Route("licenses/pending")]
        public async Task<IActionResult> ListPendingLicenses()
        {
            ViewBag.IsAdmin = true;
            ViewBag.IsPending = true;
            List<LicenseListViewModel> models = (await _licenseServices.GetPendingLicensesAsync()).Data!.Select(x => x.ToViewModel()).ToList();
            return View("ListLicenses", models);
        }

        [HttpGet]
        [Route("licenses/approved")]
        public async Task<IActionResult> ListApprovedLicenses()
        {
            ViewBag.IsAdmin = true;
            ViewBag.IsApproved = true;

            List<LicenseListViewModel> models = (await _licenseServices.GetApprovedLicensesAsync()).Data!.Select(x => x.ToViewModel()).ToList();
            return View("ListLicenses", models);
        }

        [HttpGet]
        [Route("licenses/rejected")]
        public async Task<IActionResult> ListRejectedLicenses()
        {
            ViewBag.IsAdmin = true;
            ViewBag.IsRejected = true;
            
            List<LicenseListViewModel> models = (await _licenseServices.GetRejectedLicensesAsync()).Data!.Select(x => x.ToViewModel()).ToList();
            return View("ListLicenses", models);
        }
    } 
}