using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Ivo;

public sealed record HardwareSnapshot(
    long TotalMemoryBytes,
    int LogicalCores,
    long AvailableDiskBytes,
    string? GpuName = null,
    long? GpuMemoryBytes = null,
    DateTime? CapturedAtUtc = null,
    long? AvailableMemoryBytes = null,
    bool DiskSpaceVerified = true)
{
    public bool HasKnownGpu => !string.IsNullOrWhiteSpace(GpuName) && GpuMemoryBytes is > 0;
}

public sealed record ModelRequirements(
    long RequiredMemoryBytes,
    long RequiredDiskBytes,
    long? RequiredGpuMemoryBytes = null,
    bool RequiresGpu = false,
    int RequiredCores = 0);

public sealed record CompatibilityResult(
    bool Compatible,
    string Confidence,
    IReadOnlyList<string> Reasons);

// Hardware inspection is intentionally on-demand and process-local. It provides conservative hints only;
// model installation and runtime backends remain authoritative.
public static class HardwareCompatibility
{
    const long MemoryHeadroomBytes = 2L * 1024 * 1024 * 1024;
    static readonly ConcurrentDictionary<string, HardwareSnapshot> Cache = new();

    public static HardwareSnapshot Scan(string? dataPath = null, bool refresh = false)
    {
        var key = dataPath ?? Store.Dir;
        if (!refresh && Cache.TryGetValue(key, out var cached)) return cached;
        var memoryStatus = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        if (!GlobalMemoryStatusEx(ref memoryStatus))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not read physical memory information.");
        var root = Path.GetPathRoot(Path.GetFullPath(dataPath ?? Store.Dir)) ?? Path.DirectorySeparatorChar.ToString();
        long disk = 0;
        var diskVerified = true;
        try { disk = new DriveInfo(root).AvailableFreeSpace; }
        catch (Exception ex)
        {
            diskVerified = false;
            Store.Fail("Hardware compatibility scan · disk", ex.Message);
        }
        var snapshot = new HardwareSnapshot((long)memoryStatus.TotalPhysical, Environment.ProcessorCount, disk,
            CapturedAtUtc: DateTime.UtcNow, AvailableMemoryBytes: (long)memoryStatus.AvailablePhysical, DiskSpaceVerified: diskVerified);
        Cache[key] = snapshot;
        return snapshot;
    }

    public static CompatibilityResult Evaluate(HardwareSnapshot hardware, ModelRequirements requirements)
    {
        var reasons = new List<string>();
        if (requirements.RequiredMemoryBytes > 0
            && requirements.RequiredMemoryBytes > hardware.TotalMemoryBytes - MemoryHeadroomBytes)
            reasons.Add("system memory is below the model estimate");
        if (requirements.RequiredDiskBytes > 0 && (!hardware.DiskSpaceVerified || hardware.AvailableDiskBytes < requirements.RequiredDiskBytes))
            reasons.Add("available disk space could not be verified or is below the model estimate");
        if (requirements.RequiredCores > 0 && hardware.LogicalCores < requirements.RequiredCores)
            reasons.Add("available CPU cores are below the model estimate");
        if (requirements.RequiresGpu && !hardware.HasKnownGpu)
            reasons.Add("a compatible GPU could not be verified");
        if (requirements.RequiredGpuMemoryBytes is > 0 && (!hardware.HasKnownGpu || hardware.GpuMemoryBytes < requirements.RequiredGpuMemoryBytes))
            reasons.Add("GPU memory could not be verified or is below the model estimate");
        if (reasons.Count > 0) return new(false, hardware.HasKnownGpu ? "estimated" : "unknown", reasons);
        var confidence = hardware.HasKnownGpu || requirements.RequiredGpuMemoryBytes is null ? "estimated" : "unknown";
        return new(true, confidence, ["hardware meets the available estimates; the runtime may still reject the model"]);
    }

    public static void ClearCache() => Cache.Clear();

    [StructLayout(LayoutKind.Sequential)]
    struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
