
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
    public class Handle_ShouldReturnUserList
    {
        private IMapper _mapper;
        private Mock<IUserRepository> _mockRepository;

        public Handle_ShouldReturnUserList()
        {
            _mockRepository = MockUserRepository.GetUserRepository();

            var mapperConfig = new MapperConfiguration(m =>
            {
                m.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();
        }


        [Fact]
        public async Task GetUserListTest()
        {
            // Arrange

            var handler = new GetUsersRequestHandler(_mapper, _mockRepository.Object);

            // Act

            var result = await handler.Handle(new GetUsersRequest(), CancellationToken.None);

            // Assert

            result.ShouldBeOfType<List<UserDTO>>();
            result.Count().ShouldBe(2);

            // Check repository was called once

            _mockRepository.Verify(repo => repo.GetAll(), Times.Once);
        }
    }
}
