namespace CustomDI;

public class CustomServiceCollection
{
    private readonly List<ServiceDescriptor> _services = [];

    public void AddTransient<TServiceType, TImplementationType>()
    {
        _services.Add(new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifeTime.Transient));
    }

    public void AddSingleton<TServiceType, TImplementationType>()
    {
        _services.Add(new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifeTime.Singleton));
    }

    public void AddScoped<TServiceType, TImplementationType>()
    {
        _services.Add(new ServiceDescriptor(
            typeof(TServiceType),
            typeof(TImplementationType),
            ServiceLifeTime.Scoped));
    }

    public ServiceProvider BuildServiceProvider() => new ServiceProvider(_services.AsReadOnly());
}