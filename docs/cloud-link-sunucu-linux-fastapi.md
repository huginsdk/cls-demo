# Cloud Link Sunucu — Linux + FastAPI Kılavuzu

Bu kılavuz, Hugin Cloud Link REST protokolünün temel uç noktalarını Python **FastAPI** ile nasıl uygulayacağınızı adım adım anlatır.

**Kaynak:** [`Hugin_Cloud_Link_REST_JSON_products.postman_collection.json`](../Hugin_Cloud_Link_REST_JSON_products.postman_collection.json)

**Hazır örnek kod:** [`examples/fastapi/`](../examples/fastapi/)

**Örnek veri dosyaları:** [`data/`](../data/) (`orders/`, `sales/`)

> Bulutda tek tıkla deploy için ana sayfaya bakın: [README](../README.md)

---

## 1. Ne inşa ediyorsunuz?

Hugin yazarkasa cihazları, Hugin TSM üzerinden sizin HTTPS sunucunuza bağlanır. Sunucunuz şu işlemleri yapar:

| Yön | Uç nokta | Açıklama |
|-----|----------|----------|
| Cihaz çeker | `GET /orders` | Açık sipariş listesi |
| Cihaz çeker | `GET /orders/{id}` | Sipariş detayı |
| Cihaz gönderir | `POST /orders/{id}/result` | Sipariş hata bildirimi |
| Cihaz gönderir | `POST /sales` | Tamamlanan satış |

Entegrasyon tamamlandığında Hugin'e şunları verirsiniz:

- **URL** (HTTPS zorunlu): örn. `https://api.sizin-domain.com/hugin/v1`
- **Şifre:** `X-ApiKey` başlığında kullanılır

---

## 2. Ön koşullar

- Linux (Ubuntu 22.04+ önerilir) veya macOS geliştirme ortamı
- Python 3.11+
- Üretim HTTPS için: kendi sunucunuzda nginx + Let's Encrypt (aşağıda) veya [README](../README.md) üzerinden Render

---

## 3. Hızlı başlangıç (yerel)

```bash
cd examples/fastapi
python3 -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
export CLS_API_KEY=demo-secret-key
uvicorn app.main:app --reload --port 8000
```

Test:

```bash
curl -H "X-ApiKey: demo-secret-key" http://localhost:8000/hugin/v1/orders
```

Bağımlılıklar: `fastapi`, `uvicorn`, `python-dotenv` — [`requirements.txt`](../examples/fastapi/requirements.txt).

Siparişler [`data/orders/`](../data/orders/) klasöründeki JSON dosyalarından okunur. Cihazdan gelen `POST /orders/{id}/result` ve `POST /sales` gövdeleri sırasıyla `data/orders/result-{id}.json` ve `data/sales/{documentTitle}.json` olarak kaydedilir.

---

## 4. Yapılandırma

| Ortam değişkeni | Açıklama | Varsayılan |
|-----------------|----------|------------|
| `CLS_API_KEY` | Hugin şifresi | `demo-secret-key` |
| `CLS_BASE_PATH` | API kök yolu | `/hugin/v1` |
| `CLS_SETTINGS_HASH` | `metadata.settingsHashValue` | `1234567890abcdef` |
| `CLS_DEMO_MODE` | Test: `empty` (boş liste), `single` (tek öğeli liste), `default` | `default` |
| `CLS_DATA_DIR` | Veri kökü (`orders/`, `sales/`) | Depo kökünde `data/` |

`.env` dosyası örneği:

```env
CLS_API_KEY=guclu-bir-sifre-buraya
CLS_BASE_PATH=/hugin/v1
```

---

## 5. Proje yapısı

```
data/                    # Dosya tabanlı veri (siparişler, satışlar)
├── orders/
│   ├── index.json
│   ├── order-{id}.json
│   └── result-{id}.json   ← POST /orders/{id}/result
└── sales/
    └── {documentTitle}.json  ← POST /sales

examples/fastapi/
├── app/
│   ├── main.py          # Uygulama girişi, /health, yol bağlama
│   ├── config.py        # Ortam değişkenleri
│   ├── auth.py          # X-ApiKey doğrulama
│   ├── store.py         # data/orders ve data/sales dosya deposu
│   └── routes/
│       ├── orders.py    # /orders uç noktaları
│       └── sales.py     # /sales
└── requirements.txt
```

---

## 6. Kimlik doğrulama

Her istekte `X-ApiKey` başlığı zorunludur. Hatalı veya eksik şifrede **401** döner:

```json
{
  "status": "ERROR",
  "error": {
    "code": "PASSWORD_NOT_ACCEPTED",
    "title": "Şifre hatalı",
    "description": "Şifre hatalı"
  },
  "metadata": { "instance": "/hugin/v1/orders", "timestamp": "..." }
}
```

Uygulama: [`app/auth.py`](../examples/fastapi/app/auth.py)

---

## 7. Uç noktalar

### GET `/orders` — Açık siparişler

**Başlıklar:** `X-ApiKey` (zorunlu), `X-Settings-Hash` (isteğe bağlı)

| HTTP | Durum |
|------|-------|
| 200 | Sipariş listesi (bir veya daha fazla özet satır) |
| 204 | Sipariş yok |

200 örnek gövde:

```json
{
  "status": "SUCCESS",
  "data": {
    "orders": [
      { "orderId": "1342", "orderTitle": "Masa 4", "amount": "500.00" },
      { "orderId": "3", "orderTitle": "Masa 3", "amount": "1200.00" }
    ]
  },
  "metadata": {
    "timestamp": "2025-06-29T14:30:00Z",
    "settingsHashValue": "1234567890abcdef"
  }
}
```

### GET `/orders/{orderId}` — Sipariş detayı

200: tam sipariş (`customer`, `items`, `allowedPaymentTypes`, `totals`, …)

404: `ERR_NO_ORDER`

### POST `/orders/{orderId}/result` — Hata bildirimi

Gövde:

```json
{
  "code": "ERR_LIMIT_EXCEEDED",
  "title": "Fiş limiti aşıldı",
  "description": "Fiş limiti kanuni sınır üzerinde..."
}
```

200: `{ "status": "SUCCESS", "metadata": { ... } }`

Gövde `data/orders/result-{orderId}.json` dosyasına yazılır.

### POST `/sales` — Satış kaydı

Cihaz tamamlanan satışı gönderir. Gövde `data/sales/{documentTitle}.json` dosyasına yazılır. Yanıt:

```json
{
  "status": "SUCCESS",
  "data": { "confirmationCode": "abc-123-def" },
  "metadata": { "timestamp": "..." }
}
```

---

## 8. Kendi Linux sunucunuzda HTTPS (nginx)

Kendi VPS'inizde üretim HTTPS kurulumu:

### Uvicorn çalıştırma

```bash
export CLS_API_KEY=guclu-sifre
uvicorn app.main:app --host 127.0.0.1 --port 8000
```

### nginx örneği

```nginx
server {
    listen 443 ssl;
    server_name api.sizin-domain.com;

    ssl_certificate     /etc/letsencrypt/live/api.sizin-domain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.sizin-domain.com/privkey.pem;

    location /hugin/v1/ {
        proxy_pass http://127.0.0.1:8000/hugin/v1/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

Let's Encrypt:

```bash
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d api.sizin-domain.com
```

### systemd servisi (isteğe bağlı)

`/etc/systemd/system/hugin-cls.service`:

```ini
[Unit]
Description=Hugin Cloud Link FastAPI
After=network.target

[Service]
User=www-data
WorkingDirectory=/opt/cls-demo/examples/fastapi
Environment=CLS_API_KEY=guclu-sifre
ExecStart=/opt/cls-demo/examples/fastapi/.venv/bin/uvicorn app.main:app --host 127.0.0.1 --port 8000
Restart=always

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl enable --now hugin-cls
```

---

## 9. Duman testi

```bash
BASE=http://localhost:8000/hugin/v1
KEY=demo-secret-key

# Sağlık kontrolü
curl -s http://localhost:8000/health

# Sipariş listesi
curl -s -H "X-ApiKey: $KEY" "$BASE/orders" | jq .

# Sipariş detayı
curl -s -H "X-ApiKey: $KEY" "$BASE/orders/1342" | jq .

# Hata bildirimi
curl -s -X POST -H "X-ApiKey: $KEY" -H "Content-Type: application/json" \
  -d '{"code":"ERR_TEST","title":"Test","description":"Test hata"}' \
  "$BASE/orders/1342/result" | jq .

# Satış
curl -s -X POST -H "X-ApiKey: $KEY" -H "Content-Type: application/json" \
  -d '{"saleType":"E_INVOICE","documentTitle":"TEST-001"}' \
  "$BASE/sales" | jq .

# Yanlış şifre → 401
curl -s -o /dev/null -w "%{http_code}" -H "X-ApiKey: yanlis" "$BASE/orders"
```

---

## 10. Hugin'e devretme

1. HTTPS URL'nizi hazırlayın: `https://api.sizin-domain.com/hugin/v1`
2. `CLS_API_KEY` ile aynı şifreyi Hugin TSM ekibine iletin.
3. Postman koleksiyonunda `baseUrl` değişkenini bu URL ile güncelleyip test edin.

---

## 11. Sonraki adımlar (2. faz)

Bu MVP kapsam dışındaki uç noktalar:

- `POST /discount` — kampanya sorgusu
- `POST /reports/dailyZ` — Z raporu
- `GET /products` — ürün kataloğu
- `POST /devices/{deviceId}` — cihaz aktivasyonu

Üretim için: ERP/veritabanı entegrasyonu, kalıcı satış kaydı, loglama ve izleme ekleyin.

---

**Windows + IIS** kullanacaksanız: [Windows ASP.NET kılavuzu](cloud-link-sunucu-windows-aspnet.md)
