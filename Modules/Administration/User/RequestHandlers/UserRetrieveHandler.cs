using MyRow = MySmallSystem.Administration.UserRow;

namespace MySmallSystem.Administration;

public interface IUserRetrieveHandler : IRetrieveHandler<MyRow> { }

public class UserRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IUserRetrieveHandler
{
}