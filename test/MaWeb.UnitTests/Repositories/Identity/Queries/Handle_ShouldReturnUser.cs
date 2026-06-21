
using Moq;
using Shouldly;
using AutoMapper;
using MaWeb.UnitTests.Mocks;
using MaWeb.Application.AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Handlers.Queries;
using MaWeb.Application.Features.Identity.Requests.Queries;

namespace MaWeb.UnitTests.Repositories.Identity.Queries
{
    public class Handle_ShouldReturnUser
    {
        private IMapper _mapper;
        private Mock<IUserRepository> _mockRepository;

        public Handle_ShouldReturnUser()
        {
            _mockRepository = MockUserRepository.GetUserRepository();

            var mapperConfig = new MapperConfiguration(m =>
            {
                m.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();
        }


        [Fact]
        public async Task GetUserTest()
        {
            // Arrange

            var handler = new GetUserByIdRequestHandler(_mapper, _mockRepository.Object);

            // Act

            var result = await handler.Handle(new GetUserByIdRequest() { Id = 1 }, CancellationToken.None);

            // Assert

            result.ShouldBeOfType<UserDTO>();

            // Check Information

            result.Title.ShouldBe("Mr Robot");
            result.PhoneNumber.ShouldBe("00989142345678");
            result.Description.ShouldBe("Programmer");
        }
    }
}
