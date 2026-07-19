using System.ComponentModel;

namespace CustomDI;

public class ServiceProvider
{
    private readonly IReadOnlyList<ServiceDescriptor> _serviceDescriptors;
    private readonly Dictionary<Type, object>? _scopedInstances;

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors)
    {
        _serviceDescriptors = serviceDescriptors;
    }

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> serviceDescriptors, bool isScope)
    {
        _serviceDescriptors = serviceDescriptors;
        if (isScope) _scopedInstances = [];
    }

    public T GetRequiredService<T>() => (T)GetService(typeof(T));
    
    public object GetService(Type serviceType)
    {
        var descriptor = _serviceDescriptors.FirstOrDefault(x => x.ServiceType == serviceType)
            ?? throw new Exception($"Service of type {serviceType.Name} is not registered!");

        return descriptor.Lifetime switch
        {
            ServiceLifeTime.Transient => CreateInstance(descriptor.ImplementationType),
            ServiceLifeTime.Singleton => CreateSingletonInstance(descriptor),
            ServiceLifeTime.Scoped    => CreateScopedInstance(descriptor),
            _ => throw new NotImplementedException()
        };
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

    private object CreateSingletonInstance(ServiceDescriptor descriptor)
    {
        lock (descriptor.SingletonLock)
        {
            descriptor.SingletonInstance ??= CreateInstance(descriptor.ImplementationType);
            return descriptor.SingletonInstance;
        }
    }

    public ServiceScope CreateScope()
    {
        var scopeProvider = new ServiceProvider(_serviceDescriptors, true);
        return new ServiceScope(scopeProvider);
    }

    public object CreateScopedInstance(ServiceDescriptor descriptor)
    {
        if(_scopedInstances == null)
            throw InvalidOperationException("Cannot resolve scoped service from root provider!");

        if(_scopedInstances.TryGetValue(descriptor.ServiceType, out var instance)) return instance;

        instance = CreateInstance(descriptor.ImplementationType);
        _scopedInstances[descriptor.ServiceType] = instance;
        return instance;
    }

    private Exception InvalidOperationException(string v)
    {
        throw new NotImplementedException();
    }

    internal void DisposeScopedInstance()
    {
        if(_scopedInstances == null) return;

        foreach(var instance in _scopedInstances.Values)
        {
            if(instance is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        _scopedInstances.Clear();
    }
}