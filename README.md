### Unity Save Service v1.0.0

A simple and lightweight save system for Unity.

### Features
- Developed with Zenject integration.
- JSON-based data persistence.
- Supports multiple save data types.
- Easy to extend with custom save classes (classes only, structs are not supported).

### Usage Notes
- Add new save types to the `SaveType` enum.
- Create new save classes for additional data types.
- Register all new save classes and their corresponding `SaveType` entries in the `InitializeMapping` method.
- Using `SaveService` at the `ProjectContext` level with Zenject is recommended.

### Limitations
- JSON data encryption is not implemented.

---

- ### Unity Save Service v1.0.0

Unity için basit ve hafif bir kayıt sistemi.

### Özellikler
- Zenject entegrasyonu ile geliştirilmiştir.
- JSON tabanlı veri kaydı.
- Birden fazla kayıt veri türünü destekler.
- Özel save class'ları eklenerek kolayca genişletilebilir (yalnızca class desteklenir, struct desteklenmez).

### Kullanım Notları
- Yeni kayıt türleri için `SaveType` enum'una yeni değerler ekleyin.
- Yeni veri türleri için save class'ları oluşturun.
- Eklediğiniz save class'ları ve karşılık gelen `SaveType` değerlerini `InitializeMapping` metodundaki dictionary'ye eklemeyi unutmayın.
- `SaveService` servisinin Zenject ile `ProjectContext` seviyesinde kullanılması önerilir.

### Kısıtlamalar
- JSON verileri için şifreleme desteği bulunmamaktadır.
