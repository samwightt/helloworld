using System.Reflection;
using Halcyon.Application;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests;

/// <summary>Pins down the dependency direction between packages: the domain knows nothing of the layers built on it.</summary>
public class ArchitectureTests
{
    /// <summary>Whether a type lives in a namespace or any namespace nested beneath it.</summary>
    private static bool IsWithin(Type type, string root) =>
        type.Namespace == root || (type.Namespace?.StartsWith(root + ".", StringComparison.Ordinal) ?? false);

    private static readonly Assembly App = typeof(IApplication).Assembly;

    private static readonly Assembly OutputAssembly = typeof(GreetingLayout).Assembly;

    private static IEnumerable<Type> OutputTypes() =>
        OutputAssembly.GetTypes().Where(t => !t.IsNested && !t.Name.StartsWith('<') && IsWithin(t, "Halcyon.Output"));

    private static readonly Assembly DomainAssembly = typeof(Greeting).Assembly;

    private static IEnumerable<Type> DomainTypes() =>
        DomainAssembly.GetTypes().Where(t => !t.IsNested && !t.Name.StartsWith('<') && IsWithin(t, "Halcyon.Domain"));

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
        var offenders = DomainTypes()
            .SelectMany(type => TypesReferencedBy(type).Select(dep => (type, dep)))
            .Where(pair => (pair.dep.Assembly == App || pair.dep.Assembly == DomainAssembly) && !IsWithin(pair.dep, "Halcyon.Domain"))
            .Select(pair => $"{pair.type.Name} -> {pair.dep.FullName}")
            .Distinct()
            .ToArray();

        Assert.Empty(offenders);
    }

    [Fact]
    public void OutputTypes_DoNotDependOnApplicationOrComposition()
    {
        var offenders = OutputTypes()
            .SelectMany(type => TypesReferencedBy(type).Select(dep => (type, dep)))
            .Where(pair => pair.dep.Assembly == App)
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

    [Fact]
    public void OutputAssembly_DoesNotReferenceTheApplicationAssembly() =>
        Assert.DoesNotContain(OutputAssembly.GetReferencedAssemblies(), a => a.Name == App.GetName().Name);

    [Fact]
    public void OutputPackage_HasTypes() =>
        Assert.NotEmpty(OutputTypes());
}
