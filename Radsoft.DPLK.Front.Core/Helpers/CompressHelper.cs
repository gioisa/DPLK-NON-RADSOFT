using System.IO.Compression;
using System.Text;

namespace Radsoft.DPLK.Front.Core.Helpers;

public interface ICompressHelper
{
    byte[] CompressString(string json);
    string DecompressToString(byte[] compressed);
}

public class CompressHelper : ICompressHelper
{
    public byte[] CompressString(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        using var input = new MemoryStream(bytes);
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionMode.Compress))
            input.CopyTo(gzip);
        return output.ToArray();
    }

    public string DecompressToString(byte[] compressed)
    {
        using var input = new MemoryStream(compressed);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gzip.CopyTo(output);
        return Encoding.UTF8.GetString(output.ToArray());
    }
}
