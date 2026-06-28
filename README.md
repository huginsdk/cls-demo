# Hugin Cloud Link — Demo Sunucu

Hugin Cloud Link REST protokolünün temel uç noktalarını (siparişler, satışlar) barındıran örnek sunucunuzu 5 dakikada ayağa kaldırabilirsiniz.

---

## Hızlı Başlangıç

[Deploy to Render](https://render.com/deploy?repo=https://github.com/huginsdk/cls-demo)

### Adımlar

1. [Render](https://render.com) hesabı açın (kredi kartı gerekmez).
2. Yukarıdaki **Deploy to Render** düğmesine tıklayın.
3. GitHub bağlantısını onaylayın.
4. Kurulum formunda `CLS_API_KEY` girin — ve bu şifreyi Hugin'e bildirim. Sunucunuza cihazlarımızdan gelecek tüm isteklerde `X-ApiKey` başlığı olarak kullanılır.
5. Deploy tamamlanınca servis URL'nizi de bize iletin: `https://<servis-adı>.onrender.com/hugin/v1`



### Hugin'e kayıt


| Alan  | Değer                                        |
| ----- | -------------------------------------------- |
| URL   | `https://<servis-adı>.onrender.com/hugin/v1` |
| Şifre | Kurulumda girdiğiniz `CLS_API_KEY`           |




### Hızlı test (deploy sonrası)

```bash
curl -H "X-ApiKey: SIZIN_SIFRENIZ" https://<servis-adı>.onrender.com/hugin/v1/orders
```



### Not: Render ücretsiz katman sınırları

- 15 dakika hareketsizlikten sonra servis uyur; ilk istek 30–60 sn sürebilir.
- Siparişler `data/orders/` dosyalarından okunur; cihazdan gelen `POST /orders/{id}/result` ve `POST /sales` istekleri sırasıyla `data/orders/` ve `data/sales/` altına yazılır (Render ücretsiz katmanda disk geçicidir).
- Üretim yükü için ücretli plan veya kendi sunucunuz önerilir.

Örnek veri yapısı: [`data/README.md`](data/README.md)

Yapılandırma: `[render.yaml](render.yaml)`

---



## Demo sunucu uç noktaları


| Metot | Yol                                 |
| ----- | ----------------------------------- |
| GET   | `/hugin/v1/orders`                  |
| GET   | `/hugin/v1/orders/{orderId}`        |
| POST  | `/hugin/v1/orders/{orderId}/result` |
| POST  | `/hugin/v1/sales`                   |


Kimlik doğrulama: `X-ApiKey` başlığı.

---



## Yerel kurulum

Kendi makinenizde veya sunucunuzda çalıştırmak için:


| Platform                       | Kılavuz                                                                         |
| ------------------------------ | ------------------------------------------------------------------------------- |
| Linux / macOS (Python FastAPI) | [cloud-link-sunucu-linux-fastapi.md](docs/cloud-link-sunucu-linux-fastapi.md)   |
| Windows (ASP.NET Core + IIS)   | [cloud-link-sunucu-windows-aspnet.md](docs/cloud-link-sunucu-windows-aspnet.md) |


