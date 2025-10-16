using System.Collections.Immutable;
using System.Reflection;
using Domain;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Services.Interfaces;

namespace Services.Test.Helpers;

/// <summary>
/// Specifies the kind of test type to generate for dynamic assembly creation.
/// </summary>
public enum TestTypeKind
{
    /// <summary>
    /// A concrete implementation of a strategy.
    /// </summary>
    ConcreteStrategy,

    /// <summary>
    /// An interface type.
    /// </summary>
    Interface,

    /// <summary>
    /// An abstract class type.
    /// </summary>
    AbstractClass,

    /// <summary>
    /// A class unrelated to the strategy interface or base class.
    /// </summary>
    UnrelatedClass
}

public static class DynamicAssemblyBuilder
{
    public static string CreateTestPluginDll(
        string outputPath,
        string assemblyName,
        string strategyName,
        TestTypeKind typeKind = TestTypeKind.ConcreteStrategy)
    {
        var sourceCode = GenerateStrategySourceCode(strategyName, typeKind);

        var dllPath = Path.Combine(outputPath, $"{assemblyName}.dll");
        CompileToDll(sourceCode, assemblyName, dllPath);

        return dllPath;
    }

    private static string GenerateStrategySourceCode(string strategyName, TestTypeKind typeKind = TestTypeKind.ConcreteStrategy)
    {
        return typeKind switch
        {
            TestTypeKind.ConcreteStrategy => GenerateConcreteStrategy(strategyName),
            TestTypeKind.Interface => GenerateInterfaceType(strategyName),
            TestTypeKind.AbstractClass => GenerateAbstractStrategy(strategyName),
            TestTypeKind.UnrelatedClass => GenerateUnrelatedClass(strategyName),
            _ => throw new ArgumentOutOfRangeException(nameof(typeKind), typeKind, null)
        };
    }

    private static string GenerateConcreteStrategy(string strategyName)
    {
        return $@"
using System.Collections.Generic;
using Domain;
using Services.Interfaces;

namespace TestPlugin
{{
    public class {strategyName}Strategy : IRankingStrategy
    {{
        public string Name => ""{strategyName}"";

        public List<PointTransaction> ComputePoints(IEnumerable<Visit> visits)
        {{
            return [];
        }}
    }}
}}";
    }

    private static string GenerateInterfaceType(string strategyName)
    {
        // This will be filtered out by !t.IsInterface
        return $@"
using Services.Interfaces;

namespace TestPlugin
{{
    public interface I{strategyName}Strategy : IRankingStrategy
    {{
        // Empty interface - should be filtered out
    }}
}}";
    }

    private static string GenerateAbstractStrategy(string strategyName)
    {
        // This will be filtered out by !t.IsAbstract
        return $@"
using System.Collections.Generic;
using Services.Interfaces;
using Domain;

namespace TestPlugin
{{
    public abstract class {strategyName}Strategy : IRankingStrategy
    {{
        public abstract string Name {{ get; }}

        public abstract List<PointTransaction> ComputePoints(IEnumerable<Visit> visits);
    }}
}}";
    }

    private static string GenerateUnrelatedClass(string strategyName)
    {
        return $@"
namespace TestPlugin
{{
    public class {strategyName}UnrelatedClass
    {{
        public string SomeProperty {{ get; set; }} = ""Not a strategy"";
    }}
}}";
    }

    private static void CompileToDll(string sourceCode, string assemblyName, string outputPath)
    {
        var syntaxTree = ParseSourceCode(sourceCode);
        var references = GetRequiredReferences();
        var compilation = CreateCompilation(assemblyName, syntaxTree, references);
        EmitAssembly(compilation, outputPath);
    }

    private static SyntaxTree ParseSourceCode(string sourceCode)
    {
        return CSharpSyntaxTree.ParseText(sourceCode);
    }

    private static MetadataReference[] GetRequiredReferences()
    {
        return
        [

            // Core BCL assemblies
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location), // mscorlib/System.Private.CoreLib
            MetadataReference.CreateFromFile(typeof(Console).Assembly.Location), // System.Console
            MetadataReference.CreateFromFile(Assembly.Load("System.Runtime").Location),

            // Collections support
            MetadataReference.CreateFromFile(Assembly.Load("System.Collections").Location),
            MetadataReference.CreateFromFile(typeof(List<>).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(IEnumerable<>).Assembly.Location),

            // Project assemblies
            MetadataReference.CreateFromFile(typeof(IRankingStrategy).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(Visit).Assembly.Location),
        ];
    }

    private static CSharpCompilation CreateCompilation(
        string assemblyName,
        SyntaxTree syntaxTree,
        MetadataReference[] references)
    {
        return CSharpCompilation.Create(
            assemblyName,
            [syntaxTree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    }

    private static void EmitAssembly(
        CSharpCompilation compilation,
        string outputPath)
    {
        using var dllStream = new FileStream(outputPath, FileMode.Create);
        var emitResult = compilation.Emit(dllStream);

        if (!emitResult.Success)
        {
            var errors = FormatCompilationErrors(emitResult.Diagnostics);
            throw new InvalidOperationException($"Compilation failed:{Environment.NewLine}{errors}");
        }
    }

    private static string FormatCompilationErrors(ImmutableArray<Diagnostic> diagnostics)
    {
        return string.Join(Environment.NewLine,
            diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.ToString()));
    }
}
