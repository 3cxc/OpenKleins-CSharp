using System.Runtime.InteropServices;
using System.Text;

namespace OpenKleins.Launcher
{
    /// <summary>
    /// 原生文件夹选择器
    /// </summary>
    internal static class FolderPicker
    {
        private const uint BifReturnOnlyFsDirs = 0x00000001;
        private const uint BifEditBox = 0x00000010;
        private const uint BifNewDialogStyle = 0x00000040;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct BrowseInfo
        {
            public IntPtr Owner;
            public IntPtr Root;
            public IntPtr DisplayName;
            public string Title;
            public uint Flags;
            public IntPtr Callback;
            public IntPtr Parameter;
            public int Image;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHBrowseForFolderW")]
        private static extern IntPtr SHBrowseForFolder(ref BrowseInfo info);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetPathFromIDListW")]
        private static extern bool SHGetPathFromIDList(IntPtr pidl, StringBuilder path);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetPathFromIDListEx")]
        private static extern bool SHGetPathFromIDListEx(IntPtr pidl, StringBuilder path, int length, uint flags);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr pidl, uint attributes, out uint attributesOut);

        [DllImport("ole32.dll")]
        private static extern void CoTaskMemFree(IntPtr pointer);

        [DllImport("ole32.dll")]
        private static extern int CoInitializeEx(IntPtr reserved, uint flags);

        [DllImport("ole32.dll")]
        private static extern void CoUninitialize();

        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        public static string SelectFolder(string title, string? initialPath)
        {
            var comResult = CoInitializeEx(IntPtr.Zero, 0x2);
            var comInitialized = comResult >= 0;
            var display = Marshal.AllocHGlobal(520);
            var root = IntPtr.Zero;
            try
            {
                if (!string.IsNullOrEmpty(initialPath) && Directory.Exists(initialPath))
                {
                    if (SHParseDisplayName(initialPath, IntPtr.Zero, out root, 0, out _) != 0)
                    {
                        root = IntPtr.Zero;
                    }
                }

                var info = new BrowseInfo
                {
                    Owner = GetActiveWindow(),
                    Root = root,
                    DisplayName = display,
                    Title = title,
                    Flags = BifReturnOnlyFsDirs | BifEditBox | BifNewDialogStyle
                };

                var pidl = SHBrowseForFolder(ref info);
                if (pidl == IntPtr.Zero)
                {
                    return string.Empty;
                }

                try
                {
                    var path = new StringBuilder(32768);
                    if (SHGetPathFromIDListEx(pidl, path, path.Capacity, 0))
                    {
                        return path.ToString();
                    }

                    return SHGetPathFromIDList(pidl, path) ? path.ToString() : string.Empty;
                }
                finally
                {
                    CoTaskMemFree(pidl);
                }
            }
            finally
            {
                if (root != IntPtr.Zero)
                {
                    CoTaskMemFree(root);
                }

                Marshal.FreeHGlobal(display);
                if (comInitialized)
                {
                    CoUninitialize();
                }
            }
        }
    }
}
