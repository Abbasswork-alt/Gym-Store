using DevExpress.Xpo;

namespace CoursesProject.Core.Services;

public abstract class BaseService(IDataLayer dataLayer, UnitOfWork readUnitOfWork)
{
    protected readonly UnitOfWork ReadUnitOfWork = readUnitOfWork;

    protected UnitOfWork CreateModificationUnitOfWork() {
        return new UnitOfWork(dataLayer);
    }
}