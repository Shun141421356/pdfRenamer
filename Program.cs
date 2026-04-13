using System.Text.Json;
using PdfRenamer;

// ── 定数 ──────────────────────────────────────────────
const string ConfigFile = "config.json";

// ── 設定読み込み ──────────────────────────────────────
AppConfig config = LoadConfig(ConfigFile);

// ── 実行フォルダの特定（EXE と同じフォルダ）──────────
string baseDir = AppContext.BaseDirectory;
string logPath = Path.Combine(baseDir, config.LogFileName);

using var log = new StreamWriter(logPath, append: true, System.Text.Encoding.UTF8);
void Log(string msg)
{
    string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}";
    Console.WriteLine(line);
    log.WriteLine(line);
}

Log("=== PDF リネーム処理 開始 ===");
if (config.DryRun) Log("【ドライランモード: 実際にはリネームしません】");

// ── PDF ファイル一覧取得 ──────────────────────────────
var pdfFiles = Directory.GetFiles(baseDir, "*.pdf", SearchOption.TopDirectoryOnly);
if (pdfFiles.Length == 0)
{
    Log("処理対象の PDF ファイルが見つかりませんでした。");
    Log("=== 処理 終了 ===");
    return;
}
Log($"対象ファイル数: {pdfFiles.Length}");

// ── 各ファイルを処理 ──────────────────────────────────
int successCount = 0;
int skipCount = 0;
int errorCount = 0;

foreach (string pdfPath in pdfFiles)
{
    string originalName = Path.GetFileName(pdfPath);
    try
    {
        // テキスト抽出
        string allText = PdfTextExtractor.ExtractAllText(pdfPath);

        // 種別名・案件名を取得
        string? typeName = PdfTextExtractor.FindValueAfterKeyword(
            allText, config.TypeKeyword, config.SearchRangeChars);
        string? caseName = PdfTextExtractor.FindValueAfterKeyword(
            allText, config.NameKeyword, config.SearchRangeChars);

        if (string.IsNullOrEmpty(typeName))
        {
            Log($"[SKIP] {originalName} → キーワード「{config.TypeKeyword}」が見つかりません");
            skipCount++;
            continue;
        }
        if (string.IsNullOrEmpty(caseName))
        {
            Log($"[SKIP] {originalName} → キーワード「{config.NameKeyword}」が見つかりません");
            skipCount++;
            continue;
        }

        // 新ファイル名を組み立て
        string newFileName = FileNameHelper.BuildFileName(config.FileNameFormat, typeName, caseName);

        // 元のファイル名と同じなら何もしない
        if (string.Equals(originalName, newFileName, StringComparison.OrdinalIgnoreCase))
        {
            Log($"[SKIP] {originalName} → 変更不要（既に正しい名前）");
            skipCount++;
            continue;
        }

        // 重複ファイル名の解決
        newFileName = FileNameHelper.ResolveConflict(baseDir, newFileName);
        string newPath = Path.Combine(baseDir, newFileName);

        if (!config.DryRun)
        {
            File.Move(pdfPath, newPath);
        }

        Log($"[OK]   {originalName}  →  {newFileName}{(config.DryRun ? " (ドライラン)" : "")}");
        successCount++;
    }
    catch (Exception ex)
    {
        Log($"[ERROR] {originalName} → {ex.Message}");
        errorCount++;
    }
}

// ── 集計 ──────────────────────────────────────────────
Log($"=== 処理 完了: 成功 {successCount} / スキップ {skipCount} / エラー {errorCount} ===");

// ── 設定ロードヘルパー ────────────────────────────────
static AppConfig LoadConfig(string fileName)
{
    string exeDir = AppContext.BaseDirectory;
    string path = Path.Combine(exeDir, fileName);
    if (!File.Exists(path))
    {
        Console.WriteLine($"設定ファイル ({fileName}) が見つからないためデフォルト設定を使用します。");
        return new AppConfig();
    }

    string json = File.ReadAllText(path, System.Text.Encoding.UTF8);
    // // で始まるコメント行を除去してからパース
    json = System.Text.RegularExpressions.Regex.Replace(json, @"^\s*//.*$", "", System.Text.RegularExpressions.RegexOptions.Multiline);
    return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
    }) ?? new AppConfig();
}
