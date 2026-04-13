using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PdfRenamer;

public static class PdfTextExtractor
{
    /// <summary>
    /// PDFの全テキストを1つの文字列として返す（改行で結合）
    /// </summary>
    public static string ExtractAllText(string pdfPath)
    {
        using var document = PdfDocument.Open(pdfPath);
        var sb = new System.Text.StringBuilder();
        foreach (Page page in document.GetPages())
        {
            sb.AppendLine(page.Text);
        }
        return sb.ToString();
    }

    /// <summary>
    /// テキスト中から keyword の直後にある値を取得する。
    /// 
    /// 対応パターン:
    ///   1. "キーワード：値"   （全角・半角コロン）
    ///   2. "キーワード　値"   （スペース区切り）
    ///   3. "キーワード\n値"  （改行の次の行が値）
    /// 
    /// searchRangeChars: キーワード末尾から何文字以内を探すか
    /// </summary>
    public static string? FindValueAfterKeyword(string text, string keyword, int searchRangeChars)
    {
        int idx = text.IndexOf(keyword, StringComparison.Ordinal);
        if (idx < 0) return null;

        // キーワードの直後から searchRangeChars 文字分を切り出す
        int start = idx + keyword.Length;
        int length = Math.Min(searchRangeChars, text.Length - start);
        if (length <= 0) return null;

        string segment = text.Substring(start, length);

        // 先頭の区切り文字（コロン・スペース・タブ・全角スペース）を除去
        segment = segment.TrimStart(':', '：', ' ', '\t', '　');

        // 改行・次のキーワードになりそうな文字の前で切る
        // → 最初の改行 or 句読点 or 連続スペースまでを値とする
        var value = SplitAtDelimiter(segment);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string SplitAtDelimiter(string s)
    {
        // 改行で終わる場合は最初の行だけ
        var lines = s.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0) return string.Empty;

        string first = lines[0].Trim();

        // 全角スペース2つ以上 or 半角スペース3つ以上で区切られていたら手前だけ
        var parts = System.Text.RegularExpressions.Regex.Split(first, @"[\s　]{2,}");
        return parts[0].Trim();
    }
}
