namespace InterfacesDemo.Devices;

public interface IPrinter { void Print(); }
public interface IScanner { void Scan(); }
public interface IFax { void Fax(); }

public sealed class Printer : IPrinter
{
    public void Print() => Console.WriteLine("Printer: printing");
}

public sealed class Scanner : IScanner
{
    public void Scan() => Console.WriteLine("Scanner: scanning");
}

public sealed class MultifunctionDevice : IPrinter, IScanner, IFax
{
    public void Print() => Console.WriteLine("MFD: printing");
    public void Scan() => Console.WriteLine("MFD: scanning");
    public void Fax() => Console.WriteLine("MFD: faxing");
}
