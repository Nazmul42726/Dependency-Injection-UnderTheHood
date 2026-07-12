using CustomDI;
using Microsoft.Extensions.DependencyInjection;
using RandomServices;

// 1

// Console.WriteLine("[Transient]");
// var services = new ServiceCollection();
// services.AddTransient<IRandomService, Service1>();

// var serviceProvider = services.BuildServiceProvider();

// var a = serviceProvider.GetRequiredService<IRandomService>();
// var b = serviceProvider.GetRequiredService<IRandomService>();
// a.OnAction();
// b.OnAction();


// Console.WriteLine("[Scoped]");
// services = new ServiceCollection();
// services.AddScoped<IRandomService, Service1>();

// serviceProvider = services.BuildServiceProvider();

// using(var scope1 = serviceProvider.CreateScope())
// {
//     a = scope1.ServiceProvider.GetRequiredService<IRandomService>();
//     b = scope1.ServiceProvider.GetRequiredService<IRandomService>();
//     a.OnAction();
//     b.OnAction();
// }
// using(var scope2 = serviceProvider.CreateScope())
// {
//     a = scope2.ServiceProvider.GetRequiredService<IRandomService>();
//     b = scope2.ServiceProvider.GetRequiredService<IRandomService>();
//     a.OnAction();
//     b.OnAction();
// }


// Console.WriteLine("[Singleton]");
// services = new ServiceCollection();
// services.AddSingleton<IRandomService, Service1>();

// serviceProvider = services.BuildServiceProvider();

// a = serviceProvider.GetRequiredService<IRandomService>();
// b = serviceProvider.GetRequiredService<IRandomService>();
// a.OnAction();
// b.OnAction();




// 2

// var services = new ServiceCollection();

// services.AddSingleton<IRandomService, Service2>();
// services.AddSingleton<AnotherService>();

// var serviceProvider = services.BuildServiceProvider();

// serviceProvider.GetRequiredService<AnotherService>().AnotherAction();



// 3

// var services = new ServiceCollection();

// services.AddTransient<IRandomService, Service1>();
// services.AddTransient<IRandomService, Service2>();
// services.AddTransient<IRandomService, Service3>();

// var serviceProvider = services.BuildServiceProvider();

// // var x = serviceProvider.GetRequiredService<IRandomService>();
// // x.OnAction();

// var allServices = serviceProvider.GetRequiredService<IEnumerable<IRandomService>>();
// foreach(var service in allServices)
// {
//     service.OnAction();
// }



// 4

var services = new CustomServiceCollection();

services.AddTransient<IRandomService, Service1>();

var serviceProvider = services.BuildServiceProvider();

serviceProvider.GetRequiredService<IRandomService>().OnAction();
