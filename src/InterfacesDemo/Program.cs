using System.Globalization;
using InterfacesDemo;
using InterfacesDemo.Devices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var point = new Point(0, 0);
IMovable movable = point;
movable.Move(4, -2);
Console.WriteLine($"Moved point: ({point.X}, {point.Y})");

var circle = new Circle(3);
var rectangle = new Rectangle(4, 5);
DrawAll([circle, rectangle]);
PrintShapeInfo(circle);
PrintShapeInfo(rectangle);
I3DShape cube = new Cube(2);
PrintShapeInfo(cube);
Console.WriteLine($"Volume: {cube.GetVolume():F2}");

InterfacesDemo.Legacy.IDevice legacyPrinter = new InterfacesDemo.Legacy.Printer();
InterfacesDemo.Legacy.IDevice legacyScanner = new InterfacesDemo.Legacy.Scanner();
legacyPrinter.Print();
legacyScanner.Scan();
IPrinter printer = new Printer();
IScanner scanner = new Scanner();
var mfd = new MultifunctionDevice();
printer.Print();
scanner.Scan();
mfd.Print();
mfd.Scan();
mfd.Fax();

ProcessPayment(new CreditCard(), 125.50m);
ProcessPayment(new Cash(), 35m);

DoWork(new ConsoleLogger());
var logFile = Path.Combine(AppContext.BaseDirectory, "interfaces.log");
DoWork(new FileLogger(logFile));
Console.WriteLine($"Last line of file: {File.ReadLines(logFile).Last()}");

static void DrawAll(List<IDrawable> figures)
{
    foreach (var figure in figures)
        figure.Draw();
}

static void PrintShapeInfo(IShape shape) =>
    Console.WriteLine($"Area: {shape.GetArea():F2}; perimeter: {shape.GetPerimeter():F2}");

static void ProcessPayment(IPayable method, decimal amount)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
    method.Pay(amount);
}

static void DoWork(ILogger logger) => logger.Log("Task completed");
