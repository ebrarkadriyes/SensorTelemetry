using SensorTelemetry;

string?[] veriler = {" temp : 24,5", "BOZUK_SATIR", "alt: 120", "BATTERY: yuzde_doksan", ":45,0", "  volt:", "", "RPM: 3200" };
List<SensorVerisi> sensorVerileri = new List<SensorVerisi>();
int count = -1;
foreach (var item in veriler)
{
    if (string.IsNullOrWhiteSpace(item))
    {
        Console.WriteLine("Reddedildi -> '" + item + "'Boş veya null satır.");
        continue;
    }
    string[] parcalar = item.Split(':');
    if (parcalar.Length != 2) { Console.WriteLine("Reddedildi -> '" + item + "' Yanlış format."); }
    else
    {
        if (string.IsNullOrWhiteSpace(parcalar[0]))
        {
            Console.WriteLine("Reddedildi -> '" + item + "' Sensör adı boş.");
            continue;
        }
        if (!double.TryParse(parcalar[1].Trim(), out double temp))
        {
            Console.WriteLine("Reddedildi -> '" + item + "' Sıcaklık değeri geçersiz.");
            continue;
        }
        sensorVerileri.Add(new SensorVerisi(parcalar[0].Trim().ToUpper(), temp));
        count++;
        Console.WriteLine("Eklendi -> " + sensorVerileri[count].Ad + ": " + sensorVerileri[count].Temp);
    }
}
Console.WriteLine("------ Geçerli Veriler ------");
foreach(var veri in sensorVerileri)
{
    Console.WriteLine(veri.Ad + " -> " + veri.Temp);
}

Console.Write("Aramak istediğiniz anahtar kelimeyi yazınız: ");
string? aranan = Console.ReadLine();
if (string.IsNullOrWhiteSpace(aranan)) { Console.WriteLine("Boş veya null satır."); }
else
{
    int found = 0;
    foreach(var isim in sensorVerileri)
    {
        if (isim.Ad.Equals(aranan.ToUpper()))
        {
            Console.WriteLine("Aranan: '" +aranan+ "' -> " + isim.Ad + " : " + isim.Temp);
            found++;
        }
        else { continue; }
    }
    if(found == 0) { Console.WriteLine("Bulunamadı."); }
    }
    
    