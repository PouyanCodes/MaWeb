
using MediatR;
using MaWeb.Application.DTOs.Identity;

namespace MaWeb.Application.Features.Identity.Requests.Queries
{
    public class GetUserByIdRequest : IRequest<UserDTO>
    {
        public int Id { get; set; }
    }

    public class GetUserByPhoneNumberRequest:IRequest<UserDTO>
    {
        public string PhoneNumber { get; set; }
    }

    public class GetUsersRequest : IRequest<IEnumerable<UserDTO>>
    {

    }

    public class UserExistsByIdRequest : IRequest<bool>
    {
        public int Id { get; set; }
    }

    public class UserExistsByPhoneNumberRequest : IRequest<bool>
    {
        public string PhoneNumber { get; set; }
    }
}
