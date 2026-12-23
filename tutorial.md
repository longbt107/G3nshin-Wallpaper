# Make your first character wallpaper / Tự làm hình nền nhân vật đầu tiên

## English

1. **Draw the still.** In a layered image editor, create a 1920 × 1080 canvas. Draw or import your permitted character artwork. Keep a layered master. Duplicate the artwork and separate one lock of hair and the hem of the coat. Paint in the background behind those pieces. See [created_rules.md](created_rules.md) for framing and permissions.
2. **Build a loop.** In a video editor with keyframes, create a 6-second, 60 fps project. Put the background and body on fixed tracks. Place the pivot of the hair at its root. At 0 s set rotation to 0°, at 1.5 s to +3°, at 3 s to 0°, at 4.5 s to −3° and at 6 s back to 0°. Smooth the transitions. Use a smaller swing for the coat. These are starting values you can adjust.
3. **Add life.** On a separate layer, gently fade a small reflection in each eye. For snow, animate several white dots moving down at different speeds; fade each dot out before it returns to the top. Export frames 0–359 once as a silent H.264 MP4. Play it on repeat and check the jump from frame 359 to frame 0.
4. **Try a still first.** If you have FFmpeg, the command below turns your PNG into a six-second static MP4. To make a thumbnail for an animated export, use the second command.
5. **Import and apply.** Open G3nshin Wallpaper → **Import MP4 / Nhập MP4**, choose your video, select its name under a display, then press **Apply / Áp dụng**. Use **Identify / Nhận diện** to match numbers to screens. Importing copies the file into your own library. If a name already exists, rename your new MP4 and import again.
6. **Optional preview.** After importing, open the library folder below in Explorer and place the same-name JPEG beside the MP4. Select another wallpaper and then select the character again. You can share the MP4 and JPEG together if your permissions allow it.

## Tiếng Việt

1. **Vẽ ảnh tĩnh.** Tạo tranh 1920 × 1080 trong phần mềm hỗ trợ nhiều lớp. Tự vẽ hoặc nhập ảnh bạn có quyền sử dụng. Giữ một bản gốc còn nguyên lớp. Tách một lọn tóc và vạt áo, rồi vẽ bù nền ở phía sau. Xem [created_rules.md](created_rules.md) để căn khung và kiểm tra quyền chia sẻ.
2. **Tạo vòng lặp.** Trong phần mềm dựng có hỗ trợ khung hình chính (keyframe), tạo dự án 6 giây ở 60 fps. Cố định lớp nền và thân. Đặt tâm xoay lọn tóc ở chân tóc. Ví dụ ở giây 0 đặt 0°, giây 1,5 đặt +3°, giây 3 về 0°, giây 4,5 đặt −3° và giây 6 về 0°. Làm mềm đường chuyển động. Áp dụng cách tương tự cho vạt áo với góc nhỏ hơn.
3. **Thêm mắt và tuyết.** Tăng giảm nhẹ độ sáng của chấm phản chiếu trong mắt trên lớp riêng. Tạo vài chấm tuyết rơi với tốc độ khác nhau, cho mờ đi trước khi quay về đầu đường rơi. Xuất các khung từ 0 đến 359 thành MP4 H.264 không tiếng. Phát lặp để kiểm tra lúc chuyển từ khung 359 về khung 0.
4. **Thử nhanh với ảnh tĩnh.** Nếu đã có FFmpeg, dùng lệnh đầu bên dưới để biến PNG thành MP4 tĩnh dài 6 giây. Lệnh thứ hai lấy ảnh xem trước từ MP4.
5. **Nhập và áp dụng.** Mở G3nshin Wallpaper → **Import MP4 / Nhập MP4**, chọn video, chọn tên nhân vật dưới màn hình mong muốn rồi bấm **Apply / Áp dụng**. Nút **Identify / Nhận diện** hiện số lên từng màn. Ứng dụng sao chép video vào thư viện cá nhân. Nếu trùng tên, đổi tên MP4 mới rồi nhập lại.
6. **Thêm ảnh xem trước.** Sau khi nhập video, mở đường dẫn thư viện bên dưới bằng File Explorer, đặt JPEG cùng tên cạnh MP4. Chọn hình nền khác rồi chọn lại nhân vật để thấy ảnh. Bạn có thể chia sẻ bộ MP4 và JPEG nếu có quyền phân phối.

### FFmpeg

```sh
ffmpeg -loop 1 -framerate 60 -i "MyCharacter.png" -t 6 -vf "scale=trunc(iw/2)*2:trunc(ih/2)*2" -an -c:v libx264 -pix_fmt yuv420p -movflags +faststart "MyCharacter.mp4"
ffmpeg -ss 1 -i "MyCharacter.mp4" -frames:v 1 -vf "scale=480:-2" "MyCharacter.jpg"
```

### Library / Thư viện

```text
%LOCALAPPDATA%\G3nshinWallpaperSettings\Characters
    MyCharacter.mp4
    MyCharacter.jpg
```

