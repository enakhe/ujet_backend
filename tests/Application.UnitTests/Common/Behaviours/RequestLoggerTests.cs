using Moq;
using NUnit.Framework;
using Ujet.Application.Common.Interfaces;
using Ujet.Application.Common.Interfaces.Auth;

namespace Ujet.Application.UnitTests.Common.Behaviours;
public class RequestLoggerTests
{
    private Mock<IUser> _user = null!;
    private Mock<IAuthService> _identityService = null!;

    [SetUp]
    public void Setup()
    {
        _user = new Mock<IUser>();
        _identityService = new Mock<IAuthService>();
    }

}
