namespace RandomServices;

public interface IRandomService
{
    void OnAction();
}

public class Service1 : IRandomService
{
    private int _instanceHash;
    public Service1()
    {  
        _instanceHash = this.GetHashCode();
    }
    public void OnAction()
    {
        Console.WriteLine($"Activated : Service 01 | Hash : {_instanceHash}");
    }
}

public class Service2 : IRandomService
{
    private int _instanceHash;
    public Service2()
    {  
        _instanceHash = this.GetHashCode();
    }
    public void OnAction()
    {
        Console.WriteLine($"Activated : Service 02 | Hash : {_instanceHash}");
    }
}

public class Service3 : IRandomService
{private int _instanceHash;
    public Service3()
    {  
        _instanceHash = this.GetHashCode();
    }
    public void OnAction()
    {
        Console.WriteLine($"Activated : Service 03 | Hash : {_instanceHash}");
    }
}

public class AnotherService
{
    private readonly IRandomService _service;
    public AnotherService(IRandomService service)
    {
        _service = service;
    }

    public void AnotherAction() => _service.OnAction();
}