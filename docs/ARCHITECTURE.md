# Kiến trúc

## 1. Native UI injection

`UIOptions.RefreshInspectedObjects()` được patch bằng Harmony. Khi category hiện tại chứa `Setting.Video`, injector thêm:

1. `AdvancedGraphicsSettings` — POCO được native `UIInspector` dựng thành field UI.
2. `Setting.Mirrors` — object setting thật của game, vì lớp này nhỏ và toàn bộ field đều liên quan chất lượng đồ họa.

Không clone hoặc sửa prefab. Việc này giữ nguyên navigation, gamepad support, tooltip, slider, enum popup, màu sắc và layout của game.

## 2. Unlock field bị ẩn

`AlwaysHiddenAttribute.SetFieldProperties()` được patch riêng cho `Setting.Video.CharacterTextureQuality`. Field tiếp tục sử dụng `SettingItemReference(typeof(Performance), "TextureQualities", false)` của game, nên dropdown và save logic hoàn toàn native.

## 3. Persistence

`ConfigStore` bind tự động tất cả public field kiểu primitive/enum của `AdvancedGraphicsSettings` vào BepInEx config. Action button không được serialize.

Native `Video` và `Mirrors` vẫn dùng hệ thống option mod của Paralives.

## 4. Application layers

`GraphicsController` điều phối bốn adapter:

- `GameSettingsAdapter`: field nội bộ của `Performance`, `Terrain`, `Gameplay`, `FreeCamera`.
- `UnityQualityAdapter`: `QualitySettings`.
- `UrpAdapter`: active render pipeline asset bằng reflection.
- `PostProcessingAdapter`: preset đang được Accessibility chọn.

## 5. Snapshot và restore

Mỗi adapter capture member trước lần sửa đầu tiên. Khi mod bị disable, chọn `GameDefault`, hoặc plugin unload, các snapshot được restore theo thứ tự ngược.

## 6. Compatibility strategy

- Các class bắt buộc cho UI patch được reference trực tiếp để lỗi phiên bản xuất hiện rõ khi build/runtime.
- Các property Unity/URP dễ đổi được truy cập bằng reflection với nhiều tên property/backing field dự phòng.
- Scene load và native Video/Post-processing update sẽ reapply đúng layer có khả năng bị game ghi đè.

## 7. Hướng mở rộng

Để thêm setting mới:

1. Thêm public field vào `AdvancedGraphicsSettings`.
2. Thêm apply/restore vào adapter phù hợp.
3. Nếu field là primitive hoặc enum, `ConfigStore` tự bind.
4. Dùng `Header`, `Tooltip`, `Slider`, `Round`, `VisibilityBasedOn...` để native inspector tự tạo UI.
