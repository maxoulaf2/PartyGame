using System.Buffers.Binary;

namespace PartyGame.Content;

/// <summary>
/// Reads the proportions of an image from its header, as a browser shows it.
/// </summary>
internal static class ImageFile
{
    /// <summary>
    /// The width of an image divided by its height, or <see langword="null"/> when the file is no readable JPEG, PNG, GIF or
    /// WebP image. The content decides, not the extension, as for a browser.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <exception cref="IOException">The file cannot be read.</exception>
    public static double? ReadRatio(string path)
    {
        try
        {
            // ponytail: the whole file, for a few images of a pack; read the header alone if packs ever hold huge ones.
            return SizeOf(File.ReadAllBytes(path)) is { Width: > 0, Height: > 0 } size ? (double)size.Width / size.Height : null;
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or IndexOutOfRangeException)
        {
            // Truncated within its header.
            return null;
        }
    }

    private static (int Width, int Height)? SizeOf(ReadOnlySpan<byte> file)
    {
        if (file[0] == 0x89 && file[1..].StartsWith("PNG"u8))
        {
            return (BinaryPrimitives.ReadInt32BigEndian(file[16..]), BinaryPrimitives.ReadInt32BigEndian(file[20..]));
        }

        if (file.StartsWith("GIF8"u8))
        {
            return (Little16(file[6..]), Little16(file[8..]));
        }

        if (file.StartsWith("RIFF"u8) && file[8..].StartsWith("WEBP"u8))
        {
            return WebPSizeOf(file[12..]);
        }

        return file[0] == 0xFF && file[1] == 0xD8 ? JpegSizeOf(file) : null;
    }

    // The first chunk tells the size, in one of three encodings: extended, lossless or lossy.
    private static (int Width, int Height)? WebPSizeOf(ReadOnlySpan<byte> chunk)
    {
        var data = chunk[8..];
        if (chunk.StartsWith("VP8X"u8))
        {
            return (1 + Little24(data[4..]), 1 + Little24(data[7..]));
        }

        if (chunk.StartsWith("VP8L"u8))
        {
            var bits = BinaryPrimitives.ReadUInt32LittleEndian(data[1..]);
            return (1 + (int)(bits & 0x3FFF), 1 + (int)((bits >> 14) & 0x3FFF));
        }

        return chunk.StartsWith("VP8 "u8) ? (Little16(data[6..]) & 0x3FFF, Little16(data[8..]) & 0x3FFF) : null;
    }

    private static (int Width, int Height)? JpegSizeOf(ReadOnlySpan<byte> file)
    {
        var sideways = false;
        var position = 2;
        while (file[position] == 0xFF)
        {
            var marker = file[position + 1];
            if (marker == 0xFF)
            {
                // A fill byte before the marker.
                position++;
                continue;
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(file[(position + 2)..]);
            var segment = file.Slice(position + 4, Math.Max(0, length - 2));
            switch (marker)
            {
                // The frame header, whatever the compression: C4, C8 and CC are other segments.
                case >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC):
                    var (height, width) = (BinaryPrimitives.ReadUInt16BigEndian(segment[1..]), BinaryPrimitives.ReadUInt16BigEndian(segment[3..]));
                    return sideways ? (height, width) : (width, height);

                // The pixels start, or the image ends, without any frame header.
                case 0xDA or 0xD9:
                    return null;

                case 0xE1 when segment.StartsWith("Exif\0\0"u8):
                    sideways = IsSideways(segment[6..]);
                    break;
            }

            position += 2 + length;
        }

        return null;
    }

    // A photo taken with the phone upright is often stored lying down, with an orientation the browsers apply.
    private static bool IsSideways(ReadOnlySpan<byte> tiff)
    {
        const int OrientationTag = 0x0112;
        const int EntryLength = 12;
        var little = tiff.StartsWith("II"u8);
        var directory = little ? BinaryPrimitives.ReadInt32LittleEndian(tiff[4..]) : BinaryPrimitives.ReadInt32BigEndian(tiff[4..]);
        if (directory < 0 || directory + 2 > tiff.Length)
        {
            return false;
        }

        var entries = tiff[directory..];
        var count = Read16(entries, little);
        for (var index = 0; index < count && 2 + ((index + 1) * EntryLength) <= entries.Length; index++)
        {
            var entry = entries.Slice(2 + (index * EntryLength), EntryLength);
            if (Read16(entry, little) == OrientationTag)
            {
                return Read16(entry[8..], little) is >= 5 and <= 8;
            }
        }

        return false;
    }

    private static int Read16(ReadOnlySpan<byte> bytes, bool little) => little ? Little16(bytes) : BinaryPrimitives.ReadUInt16BigEndian(bytes);

    private static int Little16(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadUInt16LittleEndian(bytes);

    private static int Little24(ReadOnlySpan<byte> bytes) => bytes[0] | (bytes[1] << 8) | (bytes[2] << 16);
}
