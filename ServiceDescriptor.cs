namespace CustomDI;
public enum ServiceLifeTime
{
    Transient,
    Scoped,
    Singleton
}

public class ServiceDescriptor
{
    public Type ServiceType {get; }
    public Type ImplementationType {get; }
    public ServiceLifeTime Lifetime {get; }

    public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifeTime lifetime)
    {
        ServiceType = serviceType;
        ImplementationType = implementationType;
        Lifetime = lifetime;
    }
}
