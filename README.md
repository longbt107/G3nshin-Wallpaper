# G3nshin Wallpaper

Choose a live wallpaper for each Windows display. The app detects connected screens and their resolutions, including mixed sizes and ultrawide layouts. Each control shows English and Vietnamese together.

Chọn hình nền động riêng cho từng màn hình Windows. Ứng dụng tự nhận các màn đang kết nối và độ phân giải, kể cả khi ghép màn khác kích thước hoặc màn siêu rộng. Mỗi nút hiển thị cả tiếng Anh và tiếng Việt.

**[Download for Windows x64 / Tải bộ cài Windows x64](https://github.com/longbt107/G3nshin-Wallpaper/releases/latest/download/G3nshin-Wallpaper-x64.msi)**

## Start / Bắt đầu

1. Run the MSI on Windows 10/11 x64 and open **G3nshin Wallpaper** from Start. / Chạy MSI trên Windows 10/11 x64 và mở **G3nshin Wallpaper** từ Start.
2. Choose **Snowfall / Tuyết rơi** or import your own MP4. / Chọn **Snowfall / Tuyết rơi** hoặc nhập MP4 của bạn.
3. Select a wallpaper for each display and click **Apply / Áp dụng**. Use **All off / Tắt tất cả** to restore your Windows background. / Chọn hình cho từng màn rồi bấm **Apply / Áp dụng**. Dùng **All off / Tắt tất cả** để trở về nền Windows.
4. To uninstall, turn off playback, close the picker and use Windows Settings → Apps. Your imported videos stay in your personal library. / Để gỡ cài đặt, tắt hình nền động, đóng ứng dụng rồi vào Cài đặt Windows → Ứng dụng. Video đã nhập vẫn còn trong thư viện cá nhân.

The public edition includes an original animated winter landscape. Bring your own character art or videos. / Bản công khai kèm một phong cảnh mùa đông tự tạo. Bạn có thể thêm tranh hoặc video nhân vật của riêng mình theo hướng dẫn.

- [Character creation rules / Quy tắc tạo nhân vật](created_rules.md)
- [Step-by-step tutorial / Hướng dẫn từng bước](tutorial.md)
- [Frame playback engine / Trình phát Frame](https://github.com/aliumutidiz/frame-rust)

## Build / Tạo bộ cài

On Windows x64, use Python 3.12 with msilib and the .NET Framework 4.x C# compiler. Generate the sample with Pillow, NumPy and FFmpeg, then build with the official Frame v2.3.3 portable ZIP and the Microsoft x64 VC143 redistributable CRT folder. The build verifies the Frame ZIP against its pinned SHA-256.

Trên Windows x64, dùng Python 3.12 có msilib và trình biên dịch C# của .NET Framework 4.x. Tạo cảnh mẫu bằng Pillow, NumPy và FFmpeg, rồi đóng gói với ZIP portable chính thức của Frame v2.3.3 cùng thư mục CRT phân phối lại của Microsoft VC143 x64. Công cụ đối chiếu SHA-256 của ZIP trước khi tạo bộ cài.

```powershell
python make_sample.py
py -3.12 build.py "frame-rust-v2.3.3-win64-portable.zip" "C:\path\to\x64\Microsoft.VC143.CRT"
```

Windows supplies its installer dialogs in the Windows display language. / Các hộp thoại hệ thống của bộ cài dùng ngôn ngữ hiển thị của Windows.

