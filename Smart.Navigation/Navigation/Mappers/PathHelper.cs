namespace Smart.Navigation.Mappers;

internal static class PathHelper
{
    public const char PathSeparatorChar = '/';

    public const string PathSeparatorString = "/";

    public static bool IsAbsolute(string path) => (path.Length > 0) && (path[0] == PathSeparatorChar);

    public static string GetContainer(string? path)
    {
        if (String.IsNullOrEmpty(path))
        {
            return PathSeparatorString;
        }

#if NET11_0_OR_GREATER
        var index = path.LastIndexOf(PathSeparatorChar, StringComparison.Ordinal);
#else
        var index = path.LastIndexOf(PathSeparatorChar);
#endif
        if (index < 0)
        {
            return PathSeparatorString;
        }

        return path[..(index + 1)];
    }

    public static string Normalize(string path)
    {
        var dirs = path.Split(PathSeparatorChar);

        var length = 0;
        for (var i = 0; i < dirs.Length; i++)
        {
            if ((dirs[i] == ".") || ((i != 0) && (dirs[i].Length == 0)))
            {
            }
            else if (dirs[i] == "..")
            {
                if ((length > 1) || ((length == 1) && (dirs[0].Length != 0)))
                {
                    length--;
                }
            }
            else
            {
                dirs[length] = dirs[i];
                length++;
            }
        }

        if ((length <= 0) || ((length == 1) && (dirs[0].Length == 0)))
        {
            return PathSeparatorString;
        }

        if ((length == dirs.Length) && (dirs[0].Length == 0))
        {
            return path;
        }

        var normalizePath = String.Join(PathSeparatorChar, dirs, 0, length);
        return dirs[0].Length == 0 ? normalizePath : PathSeparatorString + normalizePath;
    }
}
