using HelloWorld.Application;

// Entry point: delegates all wiring to the factory and runs the result and exits with its code.
IApplicationFactory factory = new TextApplicationFactory(Console.Out);

return factory.Create().Run().Value;
