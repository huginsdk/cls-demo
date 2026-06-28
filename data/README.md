# Veri dosyaları

Hugin Cloud Link demo sunucusunun dosya tabanlı veri deposu.

HTTP yanıt zarfları (`status`, `metadata`, `error`) kodda dinamik üretilir. Tam yanıt örnekleri: [`Hugin_Cloud_Link_REST_JSON_products.postman_collection.json`](../Hugin_Cloud_Link_REST_JSON_products.postman_collection.json).

## Klasör yapısı

| Klasör / dosya | Yön | Açıklama |
|----------------|-----|----------|
| [`orders/index.json`](orders/index.json) | Sunucu okur | `GET /orders` → `data.orders` |
| [`orders/order-{id}.json`](orders/) | Sunucu okur | `GET /orders/{id}` → `data` |
| [`orders/result-{id}.json`](orders/) | Cihaz yazar | `POST /orders/{id}/result` gövdesi kaydedilir |
| [`sales/{documentTitle}.json`](sales/) | Cihaz yazar | `POST /sales` gövdesi kaydedilir |

## Örnek dosyalar

- `orders/index.json` — açık sipariş özeti
- `orders/order-1342.json`, `orders/order-3.json` — sipariş detayları
- `orders/result-3.json` — örnek hata bildirimi
- `sales/SALE20250618-001.json` — örnek satış kaydı

## Yeni sipariş eklemek (manuel)

1. `orders/order-{id}.json` oluşturun
2. `orders/index.json` listesine özet satır ekleyin

`CLS_DEMO_MODE=empty` veya `single` ile liste davranışını test edebilirsiniz.

## Ortam değişkeni

`CLS_DATA_DIR` — varsayılan: depo kökündeki `data/` klasörü
