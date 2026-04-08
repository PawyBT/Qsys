using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using Crestron.Tools.SIMPLSharp.Services;

internal static class Program
{
    private static readonly string SimplDir = @"C:\Program Files (x86)\Crestron\Simpl";
    private static readonly string RequiredRefsDir = @"C:\Program Files (x86)\Crestron\Cresdb\Programming\Libraries\Required References";

    private static int Main(string[] args)
    {
        AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;

        try
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage:");
                Console.WriteLine("  ClzProbe dump-projectinfo <path>");
                Console.WriteLine("  ClzProbe probe-service <workdir> <dllName> [projectInfoPath]");
                return 1;
            }

            switch (args[0])
            {
                case "dump-projectinfo":
                    return DumpProjectInfo(args);
                case "probe-service":
                    return ProbeService(args);
                default:
                    Console.WriteLine("Unknown command: " + args[0]);
                    return 1;
            }
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= OnAssemblyResolve;
        }
    }

    private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
    {
        var fileName = new AssemblyName(args.Name).Name + ".dll";
        foreach (var root in new[] { SimplDir, RequiredRefsDir })
        {
            var candidate = Path.Combine(root, fileName);
            if (File.Exists(candidate))
            {
                return Assembly.LoadFrom(candidate);
            }
        }

        return null;
    }

    private static int DumpProjectInfo(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Missing .projectinfo path.");
            return 1;
        }

        Console.WriteLine(ReadProjectInfoJson(args[1]));
        return 0;
    }

    private static int ProbeService(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Missing arguments: <workdir> <dllName> [projectInfoPath]");
            return 1;
        }

        var workDir = args[1];
        var dllName = args[2];
        var projectInfoPath = args.Length >= 4 ? args[3] : Path.Combine(workDir, Path.GetFileNameWithoutExtension(dllName) + ".projectinfo");

        var projectName = Path.GetFileNameWithoutExtension(dllName);
        var assemblyPath = Path.Combine(workDir, dllName);
        if (!File.Exists(assemblyPath))
        {
            Console.WriteLine("Missing assembly: " + assemblyPath);
            return 1;
        }

        Console.WriteLine("WorkDir: " + workDir);
        Console.WriteLine("Assembly: " + assemblyPath);
        Console.WriteLine("ProjectInfo: " + projectInfoPath);
        Console.WriteLine();

        if (File.Exists(projectInfoPath))
        {
            Console.WriteLine("Existing projectinfo:");
            Console.WriteLine(ReadProjectInfoJson(projectInfoPath));
            Console.WriteLine();
        }

        var projectInfo = new ProjectInfo
        {
            ProjectName = projectName,
            SystemName = projectName,
            ProgramIdTag = projectName,
            OutputPath = EnsureTrailingSlash(workDir),
            ReferencePath = @"C:\Program Files (x86)\Crestron\Cresdb\Programming\Libraries",
            ProjectInfoFilename = projectInfoPath,
            CompiledFilename = dllName,
            CompiledOn = DateTime.Now
        };

        SetProjectInfoMember(projectInfo, "TemporaryPath", EnsureTrailingSlash(workDir));
        SetProjectInfoMember(projectInfo, "MinimumFirmwareVersion", "1.8000");

        var mainAssembly = new AssemblyEntry
        {
            Filename = dllName,
            Path = dllName,
            LocalPath = assemblyPath
        };
        SetProjectInfoMember(mainAssembly, "Dependencies", new List<AssemblyEntry>());
        SetProjectInfoMember(mainAssembly, "Resources", new List<ResourceEntry>());

        var manifest = new Manifest
        {
            Name = projectName,
            MainAssembly = mainAssembly
        };
        SetProjectInfoMember(projectInfo, "Manifest", manifest);

        DumpProjectInfo(projectInfo);
        Console.WriteLine();

        TryCtor("3-arg", () => new SIMPLSharpService(projectInfo, workDir, workDir), workDir, dllName);
        Console.WriteLine();
        TryCtor("6-arg", () => new SIMPLSharpService(projectInfo, projectName, workDir, workDir, true, workDir), workDir, dllName);
        return 0;
    }

    private static void TryCtor(string label, Func<SIMPLSharpService> factory, string workDir, string dllName)
    {
        Console.WriteLine("Ctor " + label + ":");
        try
        {
            var service = factory();
            Console.WriteLine("  SDK init successful: " + SIMPLSharpService.SDKInitializationResult.WasSuccessful);
            Console.WriteLine("  SDK messages: " + string.Join(" | ", SIMPLSharpService.SDKInitializationResult.ErrorMessages));

            var assemblies = new List<string> { dllName };
            var created = service.CreateArchive(workDir, assemblies, Path.ChangeExtension(dllName, ".clz"));
            Console.WriteLine("  CreateArchive: " + created);
        }
        catch (Exception ex)
        {
            DumpException(ex, "  ");
        }
    }

    private static void DumpProjectInfo(ProjectInfo projectInfo)
    {
        Console.WriteLine("Prepared ProjectInfo:");
        Console.WriteLine("  ProjectName=" + projectInfo.ProjectName);
        Console.WriteLine("  SystemName=" + projectInfo.SystemName);
        Console.WriteLine("  ProgramIdTag=" + projectInfo.ProgramIdTag);
        Console.WriteLine("  OutputPath=" + projectInfo.OutputPath);
        Console.WriteLine("  TemporaryPath=" + projectInfo.TemporaryPath);
        Console.WriteLine("  ReferencePath=" + projectInfo.ReferencePath);
        Console.WriteLine("  ProjectInfoFilename=" + projectInfo.ProjectInfoFilename);
        Console.WriteLine("  CompiledFilename=" + projectInfo.CompiledFilename);
        Console.WriteLine("  Manifest.Name=" + (projectInfo.Manifest == null ? "<null>" : projectInfo.Manifest.Name));
        Console.WriteLine("  Manifest.MainAssembly.Filename=" + (projectInfo.Manifest?.MainAssembly == null ? "<null>" : projectInfo.Manifest.MainAssembly.Filename));
        Console.WriteLine("  Manifest.MainAssembly.LocalPath=" + (projectInfo.Manifest?.MainAssembly == null ? "<null>" : projectInfo.Manifest.MainAssembly.LocalPath));
    }

    private static string ReadProjectInfoJson(string path)
    {
        using (var file = File.OpenRead(path))
        using (var gzip = new GZipStream(file, CompressionMode.Decompress))
        using (var reader = new StreamReader(gzip))
        {
            return reader.ReadToEnd();
        }
    }

    private static string EnsureTrailingSlash(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return path;
        }

        return path.EndsWith("\\", StringComparison.Ordinal) ? path : path + "\\";
    }

    private static void SetProjectInfoMember(object target, string memberName, object value)
    {
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = target.GetType();
        var property = type.GetProperty(memberName, flags);
        if (property != null)
        {
            property.SetValue(target, value, null);
            return;
        }

        var field = type.GetField(memberName, flags);
        if (field != null)
        {
            field.SetValue(target, value);
            return;
        }

        throw new InvalidOperationException("Member not found: " + type.FullName + "." + memberName);
    }

    private static void DumpException(Exception ex, string indent)
    {
        var current = ex;
        var level = 0;

        while (current != null)
        {
            Console.WriteLine(indent + "Level " + level + ": " + current.GetType().FullName);
            Console.WriteLine(indent + "Message: " + current.Message);
            if (!string.IsNullOrWhiteSpace(current.StackTrace))
            {
                foreach (var line in current.StackTrace.Split(new[] { Environment.NewLine }, StringSplitOptions.None))
                {
                    Console.WriteLine(indent + line);
                }
            }

            current = current.InnerException;
            level++;
            if (current != null)
            {
                Console.WriteLine(indent);
            }
        }
    }
}