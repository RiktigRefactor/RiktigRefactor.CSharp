using System.Text;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>What a change does to one file.</summary>
/// <param name="OldBytes">What the file held when the tool read it, or null for a file that the change creates.</param>
public record FileChange(string Path, ReadOnlyMemory<byte>? OldBytes, ReadOnlyMemory<byte> NewBytes)
{
    /// <exception cref="IOException">Something is there already.</exception>
    public static FileChange Create(string path, SourceText text)
        => File.Exists(path) || Directory.Exists(path)
            ? throw new IOException($"`{path}` already exists, so it can't be created.")
            : new FileChange(path, null, Encode(text, text.Encoding ?? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)));

    /// <param name="oldText">The text that the change was made for, which the file must still have.</param>
    /// <exception cref="ArgumentException">The file can't be rewritten without risk.</exception>
    public static FileChange Rewrite(string path, SourceText oldText, SourceText newText)
    {
        var bytes = File.ReadAllBytes(path);
        return new FileChange(path, bytes, Encode(newText, DetectEncoding(path, bytes, oldText.ToString())));
    }

    static byte[] Encode(SourceText text, Encoding encoding) => [.. encoding.GetPreamble(), .. encoding.GetBytes(text.ToString())];

    /// <summary>Finds the encoding to write back with, so that a file keeps its byte order mark (or lack of one). Only Unicode encodings are supported.</summary>
    static Encoding DetectEncoding(string path, byte[] bytes, string loadedText)
    {
        Encoding encoding = bytes switch
        {
            [0xEF, 0xBB, 0xBF, ..] => new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
            [0xFF, 0xFE, ..] => new UnicodeEncoding(bigEndian: false, byteOrderMark: true),
            [0xFE, 0xFF, ..] => new UnicodeEncoding(bigEndian: true, byteOrderMark: true),
            _ => IsValidUtf8(bytes)
                ? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
                : throw new ArgumentException($"`{path}` is not UTF-8 or UTF-16, so it can't be rewritten safely."),
        };

        // The compiler reads a file with the project's `CodePage`, which need not be the encoding that the bytes look like.
        var preamble = encoding.GetPreamble().Length;
        return encoding.GetString(bytes, preamble, bytes.Length - preamble) == loadedText
            ? encoding
            : throw new ArgumentException($"`{path}` is read by the compiler in another encoding than the one it seems to have, or changed while the tool ran, so it can't be rewritten safely.");
    }

    static bool IsValidUtf8(byte[] bytes)
    {
        try
        {
            _ = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }
}
