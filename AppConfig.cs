namespace PdfRenamer;

public class AppConfig
{
    /// <summary>種別名を示すキーワード（例: "図面種別"）</summary>
    public string TypeKeyword { get; set; } = "図面種別";

    /// <summary>案件名を示すキーワード（例: "案件名"）</summary>
    public string NameKeyword { get; set; } = "案件名";

    /// <summary>キーワードから何文字以内を近傍とみなすか</summary>
    public int SearchRangeChars { get; set; } = 50;

    /// <summary>リネーム後のファイル名フォーマット（{type}・{name} が置換される）</summary>
    public string FileNameFormat { get; set; } = "{type}_{name}";

    /// <summary>ログファイル名</summary>
    public string LogFileName { get; set; } = "rename_log.txt";

    /// <summary>true にすると実際にはリネームしない（確認用）</summary>
    public bool DryRun { get; set; } = false;
}
