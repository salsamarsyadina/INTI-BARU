
using QRCoder;

namespace Inti.Services;

public interface IQrService
{
    string GenerateSvg(string content, int size = 200);
}

public class QrService : IQrService
{
    public string GenerateSvg(string content, int size = 200)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "Konten QR Code tidak boleh kosong.",
                nameof(content)
            );
        }

        using var qrGenerator = new QRCodeGenerator();

        using var qrCodeData = qrGenerator.CreateQrCode(
            content,
            QRCodeGenerator.ECCLevel.Q
        );

        var svgQrCode = new SvgQRCode(qrCodeData);

        return svgQrCode.GetGraphic(5);
    }
}
