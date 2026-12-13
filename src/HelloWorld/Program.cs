using HelloWorld.Composition;

// Entry point: all wiring lives in the factory; run the app and exit with its code.
return ConsoleApplicationFactory.Standard().Create().Run();
