using MyRow = MySmallSystem.Administration.LanguageRow;

namespace MySmallSystem.Administration;

public interface ILanguageListHandler : IListHandler<MyRow> { }

public class LanguageListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), ILanguageListHandler
{
}