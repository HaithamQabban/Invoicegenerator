using PdfSharp.Fonts;

namespace invoicegenerator.Fonts;

public sealed class OpenSansFontResolver : IFontResolver
{
    private const string OpenSansRegularFace = "OpenSans-Regular";
    private const string OpenSansSemiboldFace = "OpenSans-Semibold";
    private const string OpenSansRegularResourceName = "invoicegenerator.Resources.Fonts.OpenSans-Regular.ttf";
    private const string OpenSansSemiboldResourceName = "invoicegenerator.Resources.Fonts.OpenSans-Semibold.ttf";

    public static string DefaultFontName => "Open Sans";

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (!string.Equals(familyName, "Open Sans", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var faceName = isBold ? OpenSansSemiboldFace : OpenSansRegularFace;
        return new FontResolverInfo(faceName, false, isItalic);
    }

    public byte[]? GetFont(string faceName)
    {
        var resourceName = faceName switch
        {
            OpenSansRegularFace => OpenSansRegularResourceName,
            OpenSansSemiboldFace => OpenSansSemiboldResourceName,
            _ => null
        };

        if (resourceName is null)
        {
            return null;
        }

        using var stream = typeof(OpenSansFontResolver).Assembly
            .GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Eingebettete Schriftressource '{resourceName}' wurde nicht gefunden.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
