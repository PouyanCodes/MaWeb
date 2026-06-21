
using Moq;
using Shouldly;
using AutoMapper;
using MaWeb.UnitTests.Mocks;
using MaWeb.Application.AutoMapper;
using MaWeb.Application.DTOs.Identity;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Application.Features.Identity.Handlers.Commands;
using MaWeb.Application.Features.Identity.Requests.Commands;

namespace MaWeb.UnitTests.Repositories.Identity.Commands
{
    public class Handle_ShouldCreateUser
    {
        private IMapper _mapper;
        private Mock<IUserRepository> _mockRepository;

        private CreateUserDTO _createUserDTO;

        public Handle_ShouldCreateUser()
        {
            _mockRepository = MockUserRepository.GetUserRepository();

            var mapperConfig = new MapperConfiguration(m =>
            {
                m.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _createUserDTO = new CreateUserDTO()
            {
                Title = "Carl Janson",
                Description = "Sand Andreas",
                PhoneNumber = "09146789898"
            };
        }


        [Fact]
        public async Task CreateUserTest()
        {
            // Arrange

            var handler = new CreateUserCommandHandler(_mapper, _mockRepository.Object);

            // Act

            var result = await handler.Handle(new CreateUserCommand()
            {
                CreateUserDTO = _createUserDTO
            },

            CancellationToken.None);

            // Assert

            result.ShouldBeOfType<int>();

            var users = await _mockRepository.Object.GetAll();
            users.ToList().Count.ShouldBe(3);
        }
    }
}
