# Cloud Link Sunucu — Windows + ASP.NET Core Kılavuzu

Bu kılavuz, Hugin Cloud Link REST protokolünün temel uç noktalarını **ASP.NET Core 8** (Minimal API) ile Windows üzerinde nasıl uygulayacağınızı anlatır.

**Kaynak:** [`Hugin_Cloud_Link_REST_JSON_products.postman_collection.json`](../Hugin_Cloud_Link_REST_JSON_products.postman_collection.json)

**Hazır örnek kod:** [`examples/aspnet/`](../examples/aspnet/)

**Örnek veri dosyaları:** [`data/`](../data/) (`orders/`, `sales/`)

> Bulutda tek tıkla deploy: [README](../README.md)

---

## 1. Ne inşa ediyorsunuz?

Hugin cihazları TSM üzerinden HTTPS API'nize bağlanır. Bu kılavuzda uygulanan MVP uç noktaları:

| Metot | Yol | Açıklama |
|-------|-----|----------|
| GET | `/hugin/v1/orders` | Açık sipariş listesi |
| GET | `/hugin/v1/orders/{id}` | Sipariş detayı |
| POST | `/hugin/v1/orders/{id}/result` | Sipariş hata bildirimi |
| POST | `/hugin/v1/sales` | Satış kaydı |

Hugin'e kayıt: **HTTPS URL** + **şifre** (`X-ApiKey`).

---

## 2. Ön koşullar

- Windows Server 2019+ veya Windows 10/11 (geliştirme)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Üretim: IIS 10+ ve ASP.NET Core Hosting Bundle

---

## 3. Hızlı başlangıç (yerel)

```powershell
cd examples\aspnet
dotnet restore
dotnet run
```

Uygulama `http://localhost:5180` üzerinde dinler. API kökü: `/hugin/v1`.

Test:

```powershell
curl -H "X-ApiKey: demo-secret-key" http://localhost:5180/hugin/v1/orders
```

---

## 4. Yapılandırma

### appsettings.json

```json
{
  "CloudLink": {
    "ApiKey": "demo-secret-key",
    "BasePath": "/hugin/v1",
    "SettingsHash": "1234567890abcdef"
  }
}
```

### Ortam değişkenleri (üretimde tercih edilir)

| Değişken | Açıklama |
|----------|----------|
| `CLS_API_KEY` | Hugin şifresi |
| `CLS_BASE_PATH` | API kök yolu |
| `CLS_DEMO_MODE` | `empty` (boş) / `single` (tek öğeli liste) / `default` |
| `CLS_DATA_DIR` | Veri kökü (`orders/`, `sales/`) — varsayılan: depo kökünde `data/` |

IIS'te ortam değişkenleri: `web.config` içinde veya Sistem → Gelişmiş → Ortam Değişkenleri.

---

## 5. Proje yapısı

```
examples/aspnet/
├── Program.cs              # Minimal API, tüm uç noktalar
├── appsettings.json
├── HuginCloudLink.csproj
├── Models/
│   └── Responses.cs
└── Services/
    ├── DataPaths.cs        # data/ klasör yolları
    └── OrderStore.cs       # data/orders ve data/sales dosya deposu
```

---

## 6. Kimlik doğrulama

`X-ApiKey` başlığı `CLS_API_KEY` / `CloudLink:ApiKey` ile karşılaştırılır.

Hatalı şifre → **401**:

```json
{
  "status": "ERROR",
  "error": {
    "code": "PASSWORD_NOT_ACCEPTED",
    "title": "Şifre hatalı",
    "description": "Şifre hatalı"
  },
  "metadata": { "instance": "...", "timestamp": "..." }
}
```

---

## 7. Uç noktalar

FastAPI örneği ile aynı sözleşme; yanıt zarfları ve HTTP kodları koleksiyonla uyumludur.

- **GET /orders** → 200 (liste), 204 (boş)
- **GET /orders/{id}** → 200 veya 404
- **POST /orders/{id}/result** → 200; gövde `data/orders/result-{id}.json` olarak kaydedilir
- **POST /sales** → 200 + `confirmationCode`; gövde `data/sales/{documentTitle}.json` olarak kaydedilir

Demo siparişler: `1342` (Masa 4), `3` (Masa 3) — [`data/orders/`](../data/orders/).

---

## 8. IIS + HTTPS kurulumu

### 8.1 Hosting Bundle

[ASP.NET Core Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/8.0) indirip kurun (IIS modülü dahil).

```powershell
# Kurulum sonrası IIS yeniden başlatma
net stop was /y
net start w3svc
```

### 8.2 Yayınlama

```powershell
cd examples\aspnet
dotnet publish -c Release -o C:\inetpub\hugin-cloud-link
```

### 8.3 IIS sitesi

1. **IIS Yöneticisi** → Siteler → **Web Sitesi Ekle**
2. Site adı: `HuginCloudLink`
3. Fiziksel yol: `C:\inetpub\hugin-cloud-link`
4. Bağlama: HTTPS, port 443, host adı: `api.sizin-domain.com`
5. SSL sertifikası: Windows sertifika deposundan seçin veya Let's Encrypt (win-acme) kullanın

### 8.4 web.config

`dotnet publish` genelde `web.config` oluşturur. Örnek:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet"
                  arguments=".\HuginCloudLink.dll"
                  stdoutLogEnabled="false"
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="CLS_API_KEY" value="guclu-sifre-buraya" />
          <environmentVariable name="CLS_BASE_PATH" value="/hugin/v1" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

### 8.5 Uygulama havuzu

- .NET CLR sürümü: **Yönetilen Kod Yok**
- Kimlik: uygun servis hesabı (ApplicationPoolIdentity genelde yeterli)

### 8.6 HTTPS sertifikası (win-acme özeti)

```powershell
# win-acme indirin: https://www.win-acme.com/
wacs.exe
# Menüden IIS sitesi için sertifika oluşturmayı seçin
```

Hugin **HTTPS zorunlu** tutar; HTTP yalnızca yerel geliştirme içindir.

---

## 9. Duman testi

PowerShell:

```powershell
$base = "http://localhost:5180/hugin/v1"
$key = "demo-secret-key"
$headers = @{ "X-ApiKey" = $key }

Invoke-RestMethod -Uri "http://localhost:5180/health"

Invoke-RestMethod -Uri "$base/orders" -Headers $headers

Invoke-RestMethod -Uri "$base/orders/1342" -Headers $headers

Invoke-RestMethod -Method Post -Uri "$base/orders/1342/result" -Headers $headers `
  -ContentType "application/json" `
  -Body '{"code":"ERR_TEST","title":"Test","description":"Test"}'

Invoke-RestMethod -Method Post -Uri "$base/sales" -Headers $headers `
  -ContentType "application/json" `
  -Body '{"saleType":"E_INVOICE","documentTitle":"TEST-001"}'
```

curl (Git Bash veya Windows 11):

```bash
curl -H "X-ApiKey: demo-secret-key" http://localhost:5180/hugin/v1/orders
```

---

## 10. Hugin'e devretme

1. IIS'te HTTPS ile yayınladığınız URL: `https://api.sizin-domain.com/hugin/v1`
2. `CLS_API_KEY` değerini Hugin TSM'e şifre olarak bildirin.
3. Postman koleksiyonunda test edin.

---

## 11. Sonraki adımlar (2. faz)

- `POST /discount`, `POST /reports/dailyZ`, `GET /products`, `POST /devices/{deviceId}`
- SQL Server / ERP entegrasyonu
- Yapılandırılmış loglama (Serilog, Application Insights)

---

**Bulutda tek tıkla deploy:** [README](../README.md)
