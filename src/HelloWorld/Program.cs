using HelloWorld;

// Composition root: the only place that knows which concrete types are used.
new HelloWorldApp(new Greeter(), new ConsoleGreetingWriter(Console.Out)).Run();
