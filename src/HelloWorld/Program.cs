using HelloWorld.Composition;
using HelloWorld.Output;

// Entry point: all wiring lives in the factory; run the app and exit with its code.
return new ConsoleApplicationFactory(Terminal.Standard()).Create().Run();
