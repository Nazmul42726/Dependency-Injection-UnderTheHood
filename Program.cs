using CustomDI;
using RandomServices;

//transient
var services = new CustomServiceCollection();

services.AddTransient<IRandomService, Service1>();

var serviceProvider = services.BuildServiceProvider();

Console.WriteLine("Transient: ");
serviceProvider.GetRequiredService<IRandomService>().OnAction();
serviceProvider.GetRequiredService<IRandomService>().OnAction();

//scoped
services = new CustomServiceCollection();
services.AddScoped<IRandomService, Service2>();

serviceProvider = services.BuildServiceProvider();

Console.WriteLine("Scoped: ");
using(var scope1 = serviceProvider.CreateScope())
{
    scope1.ServiceProvider.GetRequiredService<IRandomService>().OnAction();
    scope1.ServiceProvider.GetRequiredService<IRandomService>().OnAction();
}
using (var scope2 = serviceProvider.CreateScope())
{
    scope2.ServiceProvider.GetRequiredService<IRandomService>().OnAction();
    scope2.ServiceProvider.GetRequiredService<IRandomService>().OnAction();
}

//singleton
services = new CustomServiceCollection();
services.AddSingleton<IRandomService, Service3>();

serviceProvider = services.BuildServiceProvider();

Console.WriteLine("Singleton: ");
serviceProvider.GetRequiredService<IRandomService>().OnAction();
serviceProvider.GetRequiredService<IRandomService>().OnAction();