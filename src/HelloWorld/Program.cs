using HelloWorld;

// Composition root: the only place that knows which concrete types and values are used.
IApplication app = new HelloWorldApp(new Greeter(), new TextGreetingWriter(Console.Out), Recipient.World);

app.Run();
