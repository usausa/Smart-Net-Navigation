namespace Smart.Mock;

using System.Runtime.InteropServices;

internal static partial class NativeMethods
{
    public const int ExtendedStyle = -20;

    public const nint NoActivateStyle = 0x08000000;

    [LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial nint GetWindowLongPtr(IntPtr hwnd, int index);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial nint SetWindowLongPtr(IntPtr hwnd, int index, nint value);
}
