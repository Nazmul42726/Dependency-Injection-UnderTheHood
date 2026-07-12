namespace CustomDI;

public class ServiceProvider
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    
    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors)
    {
        _serviceDescriptors = serviceDescriptors;
    }

    public T GetRequiredService<T>()
    {
        return (T)GetService(typeof(T));
    }
    public object GetService(Type serviceType)
    {
        var descriptor = _serviceDescriptors.FirstOrDefault(x => x.ServiceType == serviceType)
            ?? throw new Exception($"Service of type {serviceType.Name} is not registered!");

        return descriptor.Lifetime switch
        {
            ServiceLifeTime.Transient => CreateInstance(descriptor.ImplementationType),
            _ => throw new NotImplementedException()
        };
    }

    public object CreateInstance(Type implementationType)
    {
        var cnstctrs = implementationType.GetConstructors();
        var firstConstructor = cnstctrs.FirstOrDefault()
            ?? throw new Exception($"No public constructor found for type {implementationType.Name}");
        
        var dpndncs = firstConstructor.GetParameters()
            .Select(p => GetService(p.ParameterType))
            .ToArray();

        return Activator.CreateInstance(implementationType, dpndncs)!;
    }
}