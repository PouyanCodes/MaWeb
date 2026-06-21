
using Moq;
using MaWeb.Domain.Entities.Identity;
using MaWeb.UnitTests.Tools.Constants;
using MaWeb.Application.Contracts.Identity;

namespace MaWeb.UnitTests.Mocks
{
    public static class MockUserRepository
    {
        public static Mock<IUserRepository> GetUserRepository()
        {
            var users = new List<User>()
            {
                new User()
                {
                    Id = 1,
                    Title = "Mr Robot",
                    PhoneNumber = "00989142345678",
                    Description = "Programmer",
                    CreateDate = TestConstants.FixedNow,
                    IsDeleted = false,
                },

                new User()
                {
                    Id = 2,
                    Title = "Mr Bean",
                    PhoneNumber = "00989141234567",
                    Description = "Developer",
                    CreateDate = TestConstants.FixedNow,
                    IsDeleted = false,
                },

                new User()
                {
                    Id = 3,
                    Title = "Mr Fox",
                    PhoneNumber = "00989142345454",
                    Description = "Hacker",
                    CreateDate = TestConstants.FixedNow,
                    IsDeleted = true,
                }
            };

            var mockRepo = new Mock<IUserRepository>();

            #region Setup


            mockRepo.Setup(r => r.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) =>
                {
                    return users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
                });


            mockRepo.Setup(r => r.GetAll())
                .ReturnsAsync(users.Where(u => !u.IsDeleted));


            mockRepo.Setup(r => r.Add(It.IsAny<User>()))
                .ReturnsAsync((User user) =>
                {
                    users.Add(user);
                    return user.Id;
                });


            mockRepo.Setup(r => r.Update(It.IsAny<User>()))
                .Returns((User user) =>
                {
                    var existingUser = users.FirstOrDefault(u => u.Id == user.Id && !u.IsDeleted);

                    existingUser.Title = user.Title;
                    existingUser.PhoneNumber = user.PhoneNumber;
                    existingUser.Description = user.Description;

                    return Task.CompletedTask;
                });


            mockRepo.Setup(r => r.Delete(It.IsAny<int>()))
               .Callback((int id) =>
               {
                   var user = users.FirstOrDefault(u => u.Id == id);
                   user.IsDeleted = true;
               })
               .Returns(Task.CompletedTask);


            mockRepo.Setup(r => r.ExistsById(It.IsAny<int>()))
                .ReturnsAsync((int id) =>
                {
                    return users.Any(u => u.Id == id && !u.IsDeleted);
                });


            #endregion

            return mockRepo;
        }
    }
}
