# Rooms modulu

`Rooms` modulu virtual məkan/səhnə yaratmaq üçündür. Hər room-un əsas şəkli, əlavə qalereya şəkilləri və həmin şəkil üzərində məhsula yönləndirən hotspot-ları olur.

## Model və əlaqələr

```text
Room (1) ────< RoomImage
  │
  └────────< RoomHotspot >──── (1) Product
```

| Model | Məqsəd | Əsas sahələr |
| --- | --- | --- |
| `Room` | Səhnənin əsas məlumatı | `Name`, `Description`, `ImageUrl`, `IsActive`, `DisplayOrder` |
| `RoomImage` | Əlavə qalereya şəkli | `RoomId`, `ImageUrl`, `DisplayOrder`, `IsPrimary` |
| `RoomHotspot` | Səhnədə məhsulun kliklənən nöqtəsi | `RoomId`, `ProductId`, `Label`, `X`, `Y`, `Description` |

`RoomImage` və `RoomHotspot` room-a cascade əlaqəsi ilə bağlıdır. Hotspot-un məhsulu silməsi məhdudlaşdırılıb (`Restrict`): hotspot istifadə edən məhsul birbaşa silinə bilməz.

## Qiymət və hotspot məlumatı

Room detalları gətiriləndə hər hotspot məhsulun məlumatlarını da qaytarır:

- `ProductPrice`: məhsulun əsas qiyməti;
- `ProductDiscountedPrice`: nullable endirimli qiymət;
- `ProductDisplayPrice`: müştəri üçün son qiymət — `ProductDiscountedPrice ?? ProductPrice`;
- `ProductImageUrl`, `ProductName`.

Beləliklə frontend hotspot seçildikdə endirim varsa `ProductDisplayPrice`, yoxdursa adi qiyməti göstərə bilər.

## API endpointləri

Baza route: `/api/rooms`

| Metod | Endpoint | Təyinat |
| --- | --- | --- |
| `GET` | `/api/rooms?isDeleted=false&isActive=true` | Room siyahısı. `DisplayOrder`, sonra ad üzrə sıralanır. |
| `GET` | `/api/rooms/{id}` | Room, şəkillər və hotspot-larla birlikdə detal. |
| `POST` | `/api/rooms` | Yeni room yaradır (`multipart/form-data`). |
| `PUT` | `/api/rooms/{id}` | Room məlumatlarını yeniləyir (`multipart/form-data`). |
| `DELETE` | `/api/rooms/{id}` | Room-u silir. |
| `PATCH` | `/api/rooms/{id}/toggle-visibility` | `IsActive` dəyərini dəyişir. |
| `POST` | `/api/rooms/{roomId}/images` | Əlavə şəkil yükləyir (`multipart/form-data`). |
| `PUT` | `/api/rooms/images/{imageId}` | Şəklin sırasını və primary statusunu yeniləyir. |
| `DELETE` | `/api/rooms/images/{imageId}` | Əlavə şəkli silir. |
| `POST` | `/api/rooms/{roomId}/hotspots` | Məhsul hotspot-u yaradır. |
| `PUT` | `/api/rooms/hotspots/{hotspotId}` | Hotspot-u yeniləyir. |
| `DELETE` | `/api/rooms/hotspots/{hotspotId}` | Hotspot-u silir. |

## Sorğu nümunələri

### Room yaratmaq

`POST /api/rooms` üçün `multipart/form-data` göndərin:

```text
Name: Living room
Description: Müasir qonaq otağı
Image: <fayl>
IsActive: true
DisplayOrder: 1
```

### Əlavə şəkil yaratmaq

`POST /api/rooms/{roomId}/images` üçün `multipart/form-data`:

```text
Image: <fayl>
DisplayOrder: 2
IsPrimary: true
```

`IsPrimary: true` göndərildikdə həmin room-dakı digər primary şəkillərin statusu avtomatik `false` edilir.

### Hotspot yaratmaq

`POST /api/rooms/{roomId}/hotspots` üçün JSON:

```json
{
  "productId": "00000000-0000-0000-0000-000000000000",
  "label": "Divan",
  "x": 47.5,
  "y": 62.25,
  "description": "Məhsul detalına keçid"
}
```

`X` və `Y` verilənlər bazasında iki rəqəm dəqiqliyi ilə (`decimal(5,2)`) saxlanılır. Modul hazırda onların 0–100 aralığında olmasını ayrıca yoxlamır; frontend koordinat sisteminə uyğun dəyərlər göndərməlidir.

## İş qaydaları

- Yazma əməliyyatları (`POST`, `PUT`, `PATCH`, `DELETE`) daxil olmuş istifadəçi tələb edir. Bu yoxlama servis qatındadır.
- Hotspot əlavə və ya yenilənərkən həm room-un, həm də məhsulun mövcudluğu yoxlanılır.
- Room və əlavə şəkillər Cloudinary-də `Rooms` qovluğuna yüklənir.
- Şəkil üçün maksimum ölçü 2 MB-dir; `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp` formatları qəbul edilir.
- Room silinməsi auditable interceptor vasitəsilə `IsDeleted` əsaslı soft delete davranışından keçir. `GET /api/rooms?isDeleted=true` silinmiş room-ları görmək üçündür; modulda restore endpointi yoxdur.
- Room silinərkən əsas və əlavə şəkillərin URL-ləri Cloudinary-dən silinməyə göndərilir. Room şəkli yenilənəndə köhnə əsas şəkil də silinir.
- Room-un birbaşa şəkli (`ImageUrl`) ilə əlavə şəkilləri (`Images`) ayrı anlayışlardır. Əsas şəkil room yaradılarkən tələb olunur; əlavə şəkillər qalereyadır.

## Fayl xəritəsi

| Qat | Fayllar |
| --- | --- |
| API | `PalidArt.Admin.API/Controllers/RoomsController.cs` |
| BL | `PalidArt.Admin.BL/Services/Implements/Internal/RoomService.cs`, `DTOs/Room/*` |
| Core | `Entities/Room.cs`, `RoomImage.cs`, `RoomHotspot.cs` |
| DAL | `Configurations/RoomConfiguration.cs`, `RoomImageConfiguration.cs`, `RoomHotspotConfiguration.cs` |
