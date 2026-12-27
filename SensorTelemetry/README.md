# Sensor Telemetry

Karışık gelen sensör verilerini ayıklayıp doğrulayan ve içinde arama yapılabilen bir C# konsol uygulaması. Java'dan C#'a geçerken `List`, `TryParse` ve temel sınıf yapısına alışmak için yazdım.

Girdilerdeki boş, null, hatalı formatlı ya da sayısal olmayan satırları çökmeden reddediyor. Geçerli olanların adını düzenleyip (`Trim().ToUpper()`) `List<SensorVerisi>` içinde tutuyor, listeliyor ve kullanıcıdan alınan kelimeyle büyük/küçük harf fark etmeden arama yapıyor.

Örnek veri formatı (her satır `ad:değer`):

```
temp : 24,5
alt: 120
RPM: 3200
```
