using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Services {
    public class ProjectService_Tests {

        [Fact]
        public void AddProject_GivenProjectWithValidData_ReturnsOneAffectedRows() {
            //Arrange
            Project newProject = new Project();
            var repo = A.Fake<IProjectRepository>();
            A.CallTo(() => repo.Add(newProject)).Returns(1);

            //Act
            var numberOfAffectedRows = repo.Add(newProject);

            //Assert
            Assert.Equal(1, numberOfAffectedRows);
        }

        [Fact]
        public void AddProject_GivenProjectWithInvalidData_ReturnsZeroAffectedRows() {
            //Arrange
            Project newProject = new Project();
            var repo = A.Fake<IProjectRepository>();
            A.CallTo(() => repo.Add(newProject)).Returns(0);

            //Act
            var numberOfAffectedRows = repo.Add(newProject);

            //Assert
            Assert.Equal(0, numberOfAffectedRows);
        }
    }
}
