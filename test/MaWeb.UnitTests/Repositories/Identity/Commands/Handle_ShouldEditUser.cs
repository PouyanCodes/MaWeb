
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
    public class Handle_ShouldEditUser
    {
        private IMapper _mapper;
        private Mock<IUserRepository> _mockRepository;

        private EditUserDTO _editUserDTO;

        public Handle_ShouldEditUser()
        {
            _mockRepository = MockUserRepository.GetUserRepository();

            var mapperConfig = new MapperConfiguration(m =>
            {
                m.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            // We test this informations : 

            _editUserDTO = new EditUserDTO()
            {
                Id = 1,
                Title = "NewOne",
                Description = "Mahabad",
                PhoneNumber = "09120000000"
            };
        }


        [Fact]
        public async Task EditUserTest()
        {
            // Arrange

            var handler = new EditUserCommandHandler(_mapper, _mockRepository.Object);

            // Act

            var result = await handler.Handle(new EditUserCommand()
            {
                EditUserDTO = _editUserDTO
            },

            CancellationToken.None);

            // Assert        

            var user = await _mockRepository.Object.GetById(_editUserDTO.Id);

            user.Title.ShouldBe(_editUserDTO.Title);
            user.PhoneNumber.ShouldBe(_editUserDTO.PhoneNumber);
        }
    }
}
