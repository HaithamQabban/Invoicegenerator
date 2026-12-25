using PdfSharp.Fonts;

namespace invoicegenerator.Fonts;

public sealed class LiberationSansFontResolver : IFontResolver
{
    private const string LiberationSansRegularFace = "LiberationSans-Regular";
    private const string LiberationSansBoldFace = "LiberationSans-Bold";
    private const string LiberationSansRegularResourceName = "invoicegenerator.Resources.Fonts.LiberationSans-Regular.ttf";
    private const string LiberationSansBoldResourceName = "invoicegenerator.Resources.Fonts.LiberationSans-Bold.ttf";

    public static string DefaultFontName => "Liberation Sans";

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (!string.Equals(familyName, "Liberation Sans", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var faceName = isBold ? LiberationSansBoldFace : LiberationSansRegularFace;
        return new FontResolverInfo(faceName, false, isItalic);
    }

    public byte[]? GetFont(string faceName)
    {
        var resourceName = faceName switch
        {
            LiberationSansRegularFace => LiberationSansRegularResourceName,
            LiberationSansBoldFace => LiberationSansBoldResourceName,
            _ => null
        };

        if (resourceName is null)
        {
            return null;
        }

        using var stream = typeof(LiberationSansFontResolver).Assembly
            .GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Eingebettete Schriftressource '{resourceName}' wurde nicht gefunden.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
