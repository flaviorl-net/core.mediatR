namespace core.mediatR;

public interface IServiceResolver
{
    object GetService(Type serviceType);

    IEnumerable<object> GetServices(Type serviceType);
}