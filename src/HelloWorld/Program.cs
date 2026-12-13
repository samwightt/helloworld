using HelloWorld.Composition;

// Entry point: all wiring lives in the factory; run the app and exit with its code.
return new ConsoleApplicationFactory(Console.Out, Console.Error).Create().Run().Value;
