using HelloWorld;

// Composition root: the only place that knows which concrete types are used.
new HelloWorldApp(new Greeter(), new ConsoleMessageWriter(Console.Out)).Run();
