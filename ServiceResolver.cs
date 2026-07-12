namespace CustomDI;

internal class ServiceResolver
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    private readonly Dictionary<Type, object> _singletonInstances;
    private readonly Dictionary<Type, object> _scopedInstances;

    public ServiceResolver(
        IReadOnlyList<ServiceDescriptor> serviceDescriptors,
        Dictionary<Type, object> singletonInstances,
        Dictionary<Type, object>? scopedInstances)
    {
        _serviceDescriptors = serviceDescriptors;
        _singletonInstances = singletonInstances;
        _scopedInstances = scopedInstances ?? new Dictionary<Type, object>();
    }

    public T GetRequiredService<T>() => (T)GetService(typeof(T));

    public object GetService(Type serviceType)
    {
        var descriptor = _serviceDescriptors.FirstOrDefault(x => x.ServiceType == serviceType)
            ?? throw new Exception($"Service of type {serviceType.Name} is not registered!");

        return descriptor.Lifetime switch
        {
            ServiceLifeTime.Transient => CreateInstance(descriptor.ImplementationType),
            ServiceLifeTime.Singleton => GetOrCreate(descriptor, _singletonInstances),
            ServiceLifeTime.Scoped => GetOrCreate(descriptor, _scopedInstances),
            _ => throw new NotImplementedException()
        };
    }

    private object GetOrCreate(ServiceDescriptor descriptor, Dictionary<Type, object> cache)
    {
        if(cache.TryGetValue(descriptor.ServiceType, out var existing))
            return existing;

        var instance = CreateInstance(descriptor.ImplementationType);
        cache[descriptor.ServiceType] = instance;
        return instance;
    }

    private object CreateInstance(Type implementationType)
    {
        var ctor = implementationType.GetConstructors().FirstOrDefault()
            ?? throw new Exception($"No public constructor found for type {implementationType.Name}");

        var dependencies = ctor.GetParameters()
            .Select(p => GetService(p.ParameterType))
            .ToArray();

        return Activator.CreateInstance(implementationType, dependencies)!;
    }
}