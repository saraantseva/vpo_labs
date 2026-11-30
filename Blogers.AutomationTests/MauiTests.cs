using Moq;
using NUnit.Framework;
using Blogers.UI.ViewModels;
using Blogers.Application.BlogerUseCases.Commands;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Blogers.UiTests
{
    [TestFixture]
    public class BlogerViewModelTests
    {
        private Mock<IMediator> _mediatorMock;
        private CreateBlogerPageViewModel _viewModel;

        [SetUp]
        public void Setup()
        {
            _mediatorMock = new Mock<IMediator>();
            _viewModel = new CreateBlogerPageViewModel(_mediatorMock.Object);
        }

        [Test]
        public async Task TC_UI_01_SaveBloger_ValidData_CallsMediator()
        {
            _viewModel.Name = "Автотест";
            _viewModel.Nickname = "auto_ui_test";
            _viewModel.DateOfBirth = new DateTime(2000, 1, 1);
            _viewModel.FollowersNumber = 100;

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<AddBlogerCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Blogers.Domain.Entities.Bloger(
                    new Blogers.Domain.Entities.Person("Автотест", new DateTime(2000, 1, 1)),
                    "auto_ui_test",
                    100));

            try
            {
                await _viewModel.SaveCommand.ExecuteAsync(null);
            }
            catch (NullReferenceException)
            {
            }

            _mediatorMock.Verify(m => m.Send(
                It.Is<AddBlogerCommand>(c => c.nickname == "auto_ui_test" && c.followersNumber == 100),
                It.IsAny<CancellationToken>()),
                Moq.Times.Once);
        }

        [Test]
        public async Task TC_UI_02_SaveBloger_EmptyNickname_DoesNotCallMediator()
        {
            _viewModel.Name = "Без ника";
            _viewModel.Nickname = "";
            _viewModel.DateOfBirth = new DateTime(2000, 1, 1);

            try
            {
                await _viewModel.SaveCommand.ExecuteAsync(null);
            }
            catch (NullReferenceException)
            {
            }

            _mediatorMock.Verify(m => m.Send(
                It.IsAny<AddBlogerCommand>(),
                It.IsAny<CancellationToken>()),
                Moq.Times.Never);
        }
    }
}