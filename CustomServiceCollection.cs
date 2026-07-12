namespace CustomDI;

public class CustomServiceCollection
{
    private readonly List<ServiceDescriptor> _services = [];

    public void AddTransient<TServiceType, IImplementationType>()
    {
        _services.Add(new ServiceDescriptor(
            typeof(TServiceType),
            typeof(IImplementationType),
            ServiceLifeTime.Transient));
    }

    public ServiceProvider BuildServiceProvider()
    {
        return new ServiceProvider(_services.AsReadOnly());
    }

}