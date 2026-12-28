using System.Reflection;
using System.Runtime.Loader;

namespace Ray.BiliBiliTool.Infrastructure;

/// <summary>
/// Resolves Ray.Infrastructure when notification sink packages (compiled against 0.0.26.0)
/// load a newer Ray.Infrastructure NuGet build whose DLL AssemblyVersion was stamped 0.0.0.0 (#1255).
/// </summary>
public static class AssemblyCompatibilityResolver
{
    private static int _registered;

    public static void Register()
    {
        if (Interlocked.Exchange(ref _registered, 1) != 0)
        {
            return;
        }

        AssemblyLoadContext.Default.Resolving += ResolveRayInfrastructure;
    }

    public static Assembly? ResolveRayInfrastructure(
        AssemblyLoadContext context,
        AssemblyName assemblyName
    )
    {
        if (
            !string.Equals(
                assemblyName.Name,
                "Ray.Infrastructure",
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            return null;
        }

        Assembly? loaded = AppDomain
            .CurrentDomain.GetAssemblies()
            .FirstOrDefault(a =>
                string.Equals(
                    a.GetName().Name,
                    "Ray.Infrastructure",
                    StringComparison.OrdinalIgnoreCase
                )
            );
        if (loaded is not null)
        {
            return loaded;
        }

        string candidatePath = Path.Combine(AppContext.BaseDirectory, "Ray.Infrastructure.dll");
        return File.Exists(candidatePath) ? context.LoadFromAssemblyPath(candidatePath) : null;
    }
}
