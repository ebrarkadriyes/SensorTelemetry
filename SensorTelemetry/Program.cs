using SensorTelemetry;

string?[] veriler = {" temp : 24.5", "BOZUK_SATIR", "alt: 120", "BATTERY: yuzde_doksan"};
Cikti veri = new Cikti(
foreach (var item in veriler)
{
    if (string.IsNullOrWhiteSpace(item))
    {
        Console.WriteLine("Reddedildi -> Boş veya null satır.");
    }
    string[] parcalar = item.Split(':');
    if (parcalar.Length != 2) { Console.WriteLine("Reddedildi -> Yanlış format."); }
    else
    { 

    }
    }
    