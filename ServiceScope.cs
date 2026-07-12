namespace CustomDI;

public class ServiceScope : IDisposable
{
    private readonly ServiceResolver _resolver;

    public ServiceScope(IReadOnlyList<ServiceDescriptor> serviceDescriptors, Dictionary<Type, object> singletonInstances)
    {
        _resolver = new ServiceResolver(serviceDescriptors, singletonInstances, new Dictionary<Type, object>());
    }

    public T GetRequiredService<T>() => _resolver.GetRequiredService<T>();
    public object GetService(Type serviceType) => _resolver.GetService(serviceType);

    public void Dispose(){}
}