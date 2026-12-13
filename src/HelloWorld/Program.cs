using HelloWorld;

// Composition root: the only place that knows which concrete types and values are used.
new HelloWorldApp(new Greeter(), new ConsoleGreetingWriter(Console.Out), Recipient.World).Run();
