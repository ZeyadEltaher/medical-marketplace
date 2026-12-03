using Medical.BLL.Results;
using Medical.BLL.DTOs.UserRequest;
using Medical.DAL.Constants;

namespace Medical.BLL.Services
{
    public interface IUserRequestServices
    {
        Task<Result<List<RequestListDto>>> ListReceivedRequestsAsync(string userId, RequestStatus? status = null);
        Task<Result<List<RequestListDto>>> ListSentRequestsAsync(string userId, RequestStatus? status = null);
        Task<Result<RequestDetailsDto>> ViewRequestAsync(string requestId, string userId);
        Task<Result> SendRequestAsync(string licenseId, string userId, CancellationToken cancellationToken);
        Task<Result> ApproveRequestAsync(string requestId, string userId, CancellationToken cancellationToken);
        Task<Result> RejectRequestAsync(string requestId, string userId, CancellationToken cancellationToken);
        Task<Result> CancelRequestAsync(string requestId, string userId, CancellationToken cancellationToken);
    }
}