using HelloWorld.Application;

// Entry point: delegates all wiring to the factory and just runs the result.
IApplicationFactory factory = new TextApplicationFactory(Console.Out);

factory.Create().Run();
