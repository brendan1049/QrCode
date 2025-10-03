using IronQr;
using IronSoftware.Drawing;

// Create QR Code
Console.WriteLine("URL to encode");

var url = string.Empty;
var saveLocation = string.Empty;

while (true)
{
    url = Console.ReadLine();

    if (!string.IsNullOrEmpty(url))
    {
        break;
    }
}

Console.WriteLine("Location to save the file");
while (true)
{
    saveLocation = Console.ReadLine();

    if (!string.IsNullOrEmpty(saveLocation))
    {
        break;
    }
}

QrCode myQr = QrWriter.Write(url);
AnyBitmap qrBitmap = myQr.Save();
qrBitmap.SaveAs($"{saveLocation}\\qr.png");