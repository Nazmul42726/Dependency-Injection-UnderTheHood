namespace CustomDI;

public class ServiceProvider
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    private readonly Dictionary<Type, object> _singletonInstances = new();
    private readonly ServiceResolver _resolver;

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors)
    {
        _serviceDescriptors = serviceDescriptors;
        _resolver = new ServiceResolver(_serviceDescriptors, _singletonInstances, null);
    }

    public T GetRequiredService<T>() => _resolver.GetRequiredService<T>();
    public object GetService(Type serviceType) => _resolver.GetService(serviceType);
    public ServiceScope CreateScope() => new ServiceScope(_serviceDescriptors, _singletonInstances);
}