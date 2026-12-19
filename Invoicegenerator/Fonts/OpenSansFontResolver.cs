using PdfSharp.Fonts;

namespace invoicegenerator.Fonts;

public sealed class OpenSansFontResolver : IFontResolver
{
    private const string OpenSansRegularFace = "OpenSans-Regular";
    private const string OpenSansResourceName = "invoicegenerator.Resources.Fonts.OpenSans-Regular.ttf";

    public static string DefaultFontName => "Open Sans";

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (!string.Equals(familyName, "Open Sans", StringComparison.OrdinalIgnoreCase)
            || isBold
            || isItalic)
        {
            return null;
        }

        return new FontResolverInfo(OpenSansRegularFace);
    }

    public byte[]? GetFont(string faceName)
    {
        if (!string.Equals(faceName, OpenSansRegularFace, StringComparison.Ordinal))
        {
            return null;
        }

        using var stream = typeof(OpenSansFontResolver).Assembly
            .GetManifestResourceStream(OpenSansResourceName)
            ?? throw new InvalidOperationException($"Eingebettete Schriftressource '{OpenSansResourceName}' wurde nicht gefunden.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
