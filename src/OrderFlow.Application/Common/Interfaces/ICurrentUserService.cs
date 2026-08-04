using OrderFlow.Domain.Enums;

namespace OrderFlow.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    UserRole? Role { get; }
}
