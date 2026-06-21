
using Moq;
using Shouldly;
using AutoMapper;
using MaWeb.UnitTests.Mocks;
using MaWeb.Application.AutoMapper;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Handlers.Commands;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.UnitTests.Repositories.Identity.Commands
{
    public class Handle_ShouldDeleteUser
    {
        private IMapper _mapper;
        private Mock<IUserRepository> _mockRepository;

        public Handle_ShouldDeleteUser()
        {
            _mockRepository = MockUserRepository.GetUserRepository();

            var mapperConfig = new MapperConfiguration(m =>
            {
                m.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();
        }


        [Fact]
        public async Task DeleteUserTest()
        {
            // Arrange

            var handler = new DeleteUserByIdCommandHandler(_mapper, _mockRepository.Object);

            // Act

            var result = await handler.Handle(new DeleteUserByIdCommand() { Id = 1 }, CancellationToken.None);

            // Assert

            var isUserExists = await _mockRepository.Object.ExistsById(1);

            isUserExists.ShouldBeFalse();
        }
    }
}
