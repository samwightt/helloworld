using System.Reflection;
using HelloWorld.Application;
using HelloWorld.Domain;

namespace HelloWorld.Tests;

/// <summary>Pins down the dependency direction between packages: the domain knows nothing of the layers built on it.</summary>
public class ArchitectureTests
{
    private static readonly Assembly App = typeof(IApplication).Assembly;

    private static IEnumerable<Type> TypesIn(string ns) =>
        App.GetTypes().Where(t => t.Namespace == ns && !t.IsNested && !t.Name.StartsWith('<'));

    private static readonly Assembly DomainAssembly = typeof(Greeting).Assembly;

    private static IEnumerable<Type> DomainTypes() =>
        DomainAssembly.GetTypes().Where(t => !t.IsNested && !t.Name.StartsWith('<') && t.Namespace == typeof(Greeting).Namespace);

    private static IEnumerable<Type> TypesReferencedBy(Type type)
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var referenced = new List<Type> { type.BaseType! };
        referenced.AddRange(type.GetInterfaces());
        foreach (var field in type.GetFields(all)) referenced.Add(field.FieldType);
        foreach (var property in type.GetProperties(all)) referenced.Add(property.PropertyType);
        foreach (var method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
        {
            referenced.AddRange(method.GetParameters().Select(p => p.ParameterType));
            if (method is MethodInfo m) referenced.Add(m.ReturnType);
        }

        return referenced.Where(t => t is not null);
    }

    [Fact]
    public void DomainTypes_DoNotDependOnOtherPackages()
    {
        var domainNamespace = typeof(Greeting).Namespace!;
        var offenders = DomainTypes()
            .SelectMany(type => TypesReferencedBy(type).Select(dep => (type, dep)))
            .Where(pair => (pair.dep.Assembly == App || pair.dep.Assembly == DomainAssembly) && pair.dep.Namespace != domainNamespace)
            .Select(pair => $"{pair.type.Name} -> {pair.dep.FullName}")
            .Distinct()
            .ToArray();

        Assert.Empty(offenders);
    }

    [Fact]
    public void OutputTypes_DoNotDependOnApplicationOrComposition()
    {
        string[] forbidden = [typeof(IApplication).Namespace!, "HelloWorld.Composition"];
        var offenders = TypesIn("HelloWorld.Output")
            .SelectMany(type => TypesReferencedBy(type).Select(dep => (type, dep)))
            .Where(pair => pair.dep.Assembly == App && forbidden.Contains(pair.dep.Namespace))
            .Select(pair => $"{pair.type.Name} -> {pair.dep.FullName}")
            .Distinct()
            .ToArray();

        Assert.Empty(offenders);
    }

    [Fact]
    public void DomainPackage_HasTypes() =>
        Assert.NotEmpty(DomainTypes());

    [Fact]
    public void DomainAssembly_DoesNotReferenceTheApplicationAssembly() =>
        Assert.DoesNotContain(DomainAssembly.GetReferencedAssemblies(), a => a.Name == App.GetName().Name);
}
