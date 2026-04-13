namespace PdfRenamer;

public static class FileNameHelper
{
    private static readonly char[] InvalidChars = Path.GetInvalidFileNameChars();

    /// <summary>
    /// ファイル名に使えない文字を除去（または全角に置換）して返す
    /// </summary>
    public static string Sanitize(string name)
    {
        foreach (char c in InvalidChars)
        {
            name = name.Replace(c.ToString(), "");
        }
        // 先頭・末尾のスペース・ドットを除去
        return name.Trim().Trim('.');
    }

    /// <summary>
    /// フォーマット文字列の {type} / {name} を実際の値に置換してファイル名を生成する
    /// </summary>
    public static string BuildFileName(string format, string type, string name)
    {
        return format
            .Replace("{type}", Sanitize(type))
            .Replace("{name}", Sanitize(name))
            + ".pdf";
    }

    /// <summary>
    /// 重複回避: 同名ファイルが既に存在する場合は末尾に (2),(3)... を付ける
    /// </summary>
    public static string ResolveConflict(string directory, string desiredFileName)
    {
        string candidate = desiredFileName;
        string baseName = Path.GetFileNameWithoutExtension(desiredFileName);
        string ext = Path.GetExtension(desiredFileName);
        int counter = 2;

        while (File.Exists(Path.Combine(directory, candidate)))
        {
            candidate = $"{baseName} ({counter}){ext}";
            counter++;
        }
        return candidate;
    }
}
