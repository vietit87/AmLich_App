<div align="center">

# 🌙 Âm Lịch — AmLich_App

**Lịch Việt Nam nhỏ, nhanh, nhẹ cho Windows — một file `.exe` duy nhất, chạy ngay không cần cài đặt.**

Ngày dương chữ lớn · Ngày âm ngay bên dưới · Ngày lễ · Giỗ & sinh nhật · Nhắc nhở · Giờ hoàng đạo · Thời tiết

![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows&logoColor=white)
![Portable](https://img.shields.io/badge/portable-1%20file%20exe-2ea44f)
![Version](https://img.shields.io/badge/version-1.0.6-blue)
![License](https://img.shields.io/badge/license-GPL--3.0-lightgrey)

<!-- Thêm ảnh chụp màn hình vào thư mục docs/ rồi bỏ comment dòng dưới -->
<!-- ![Giao diện Âm Lịch](docs/screenshot-dark.png) -->
[Giao diện Âm Lịch](docs/1.png)
[Giao diện nhắc nhở](docs/2.png)
[Giao diện Giỗ/sinh nhật](docs/3.png)
[Giao diện Hiển thị Windows](docs/4.png)
[RAM](docs/5.png)
</div>

---

<img width="1167" height="821" alt="image" src="https://github.com/user-attachments/assets/65dca201-1a6a-4f0a-9aec-14d4bc07322c" />


## ✨ Giới thiệu

**Âm Lịch** là ứng dụng lịch vạn niên dành cho người Việt, thiết kế theo triết lý **đơn giản – nhanh – gọn – nhẹ**: mọi chức năng nằm trên **một cửa sổ duy nhất**; cần thì xổ xuống hoặc mở rộng ngang, **không bật thêm cửa sổ mới**. Giao diện hiện đại, bo góc, nền tối/sáng, lấy cảm hứng từ phong cách *Modern Clock & Calendar*.

- 📦 **Chỉ một file `.exe`** — chép đi đâu cũng chạy, không cần cài đặt, không cần quyền Admin, không cần cài thêm .NET.
- 🪶 **Nhẹ RAM** — mục tiêu 10–20 MB khi đang hiện, vài MB khi thu về khay hệ thống.
- 🔒 **Riêng tư** — dữ liệu giỗ, sinh nhật, nhắc nhở nằm trên máy bạn; chỉ gọi mạng để lấy thời tiết.

## 🧭 Tính năng

| Nhóm | Chức năng |
|---|---|
| **Lịch tháng** | Số **dương lịch chữ lớn**, **âm lịch `ngày/tháng` chữ nhỏ ngay bên dưới**; tuần luôn bắt đầu từ **Thứ Hai**; Thứ Bảy và Chủ nhật có màu và nền riêng; hiển thị **tuần/tháng thứ mấy trong năm**, Can Chi, tên năm âm lịch |
| **Ngày lễ Việt Nam** | Lễ dương lịch và âm lịch; **ngày được nghỉ hiển thị chữ đỏ đậm**; có sẵn các ngày trọng đại (19/5, 3/2, 2/9, 30/4…); ghi rõ **DL/ÂL** trong mục *Sắp tới* |
| **Ngày thập trai** | 10 ngày ăn chay mỗi tháng âm lịch (tự bù đúng cho tháng đủ/thiếu), **gạch chân dòng âm lịch** và có tooltip *“Ngày thập trai”* |
| **Giỗ – Sinh nhật – Kỷ niệm** | **Dán nội dung** theo mẫu có sẵn vào ô lớn rồi bấm *Nhập* (thay thế dữ liệu cũ); ngày giỗ có **ngày chiều và ngày chính**, nhắc nhở lấy **ngày chính** |
| **Nhắc nhở / báo thức** | Đặt theo **dương lịch hoặc âm lịch**, lặp một lần / ngày / tháng / năm; thông báo ở khay hệ thống; tạm hoãn nhanh; giờ mặc định 06:00 |
| **Giờ tốt xấu** | Giờ hoàng đạo – hắc đạo (12 canh giờ), Trực, việc nên / không nên làm trong ngày |
| **Thời tiết** | Dự báo theo **xã/phường mới của Việt Nam** (34 tỉnh/thành sau sáp nhập), có gợi ý khi gõ; hai nguồn **Open-Meteo** và **WeatherAPI.com**; tự lùi về nơi gần nhất/tỉnh nếu không tìm thấy; hỗ trợ proxy của Windows |
| **Đồng hồ** | Hiển thị giây (tuỳ chọn), **múi giờ thứ 2**, giờ 12/24 (SA/CH) |
| **Câu nói hay** | Mỗi lần mở/làm mới hiện một câu: tục ngữ, thành ngữ, ca dao, kệ Kinh Pháp Cú, 14 vị anh hùng dân tộc…; ghi **loại ở cuối câu**; thêm câu của riêng bạn bằng file `CauNoiHay.txt` |
| **Windows** | Biểu tượng khay hiện **số ngày hôm nay**, thanh mini luôn trên cùng, khởi động cùng Windows, hướng dẫn cài **mod âm lịch cho Windhawk** |
| **Cấu hình** | `Cauhinh.txt` dễ đọc/sửa; **Lưu cấu hình, Khôi phục mặc định, Sao lưu, Khôi phục** ngay trong ứng dụng; giao diện sáng/tối/tự động theo Windows |

## ⬇️ Tải về và chạy

1. Vào mục **[Releases](../../releases)** và tải file `AmLich_App_v<phiên bản>.exe` mới nhất.
2. Bấm đúp để chạy. Đó là tất cả.

> **Lưu ý SmartScreen:** file được ký số bằng chứng chỉ cá nhân (tự ký) nên Windows có thể hiện cảnh báo “Windows protected your PC” ở lần chạy đầu. Chọn **More info → Run anyway** nếu bạn tin tưởng nguồn tải. Xem mục [Kiểm tra tính toàn vẹn](#-kiểm-tra-tính-toàn-vẹn-của-file).

**Yêu cầu:** Windows 10 hoặc 11, 64-bit.

## 🖱️ Sử dụng nhanh

- **← → ↑ ↓**, **PageUp/PageDown**, **Home**, lăn chuột: chuyển ngày/tháng; **Hôm nay** để quay về hôm nay.
- Bấm một ngày để mở **panel chi tiết** (âm lịch đầy đủ, giờ hoàng đạo, việc nên/không nên, sự kiện).
- Hàng nút phía dưới: **⚙ Cài đặt · ⏰ Nhắc nhở · 📥 Giỗ/sinh nhật · 🧩 Hiển thị Windows**. Bấm nút `«` để thu gọn.
- **⟳** cạnh câu nói hay: đổi câu khác và nạp lại dữ liệu.

### Nhập ngày giỗ / sinh nhật

Dán nội dung vào ô theo mẫu, bấm **Nhập** (sẽ thay thế dữ liệu cũ):

```text
Tháng 1:
- 1, 2/1: Giỗ nhà ông A (mùng 2 Tết)   # ngày 1 = buổi chiều, ngày 2 = ngày chính
- 24, 25/1: Giỗ bà B
Tháng 3:
- 10/3: Giỗ sư thầy C
```

```text
Tháng 1:
- 13/01: sinh nhật Nguyễn Văn A       # mặc định tính theo dương lịch
- 05/02 (ÂL): sinh nhật Trần Thị B    # thêm (ÂL) để tính theo âm lịch
```

## 🪟 Mod âm lịch trên thanh tác vụ (Windhawk)

Ứng dụng kèm sẵn mã mod hiển thị âm lịch trong **bảng lịch của Windows 11** thông qua [Windhawk](https://windhawk.net). Trong mục **🧩 Hiển thị Windows**, ứng dụng hướng dẫn 3 bước:

1. **Tải và cài Windhawk** từ trang chính thức (<https://windhawk.net> hoặc [GitHub Releases của Windhawk](https://github.com/ramensoftware/windhawk/releases)).
2. **Mở Windhawk**, copy mã từ file `.wh.cpp` mà ứng dụng chỉ đường dẫn, bấm **Tạo Mod Mới** (góc dưới bên phải) và dán mã vào.
3. Bấm **Biên dịch mod**, chờ xong rồi thoát chế độ chỉnh sửa để mod được bật.

> Không muốn dùng Windhawk? Bật **thanh mini** hoặc dùng **biểu tượng khay** là đủ để thấy âm lịch cạnh đồng hồ.

## 📁 Dữ liệu và tệp cấu hình

Ứng dụng **chạy được chỉ với file `.exe`**. Mọi dữ liệu mặc định đã nhúng sẵn; các file `.txt` bên cạnh (nếu có) chỉ **bổ sung/tuỳ chỉnh**, thiếu file không bao giờ gây lỗi.

| File | Tác dụng |
|---|---|
| `Cauhinh.txt` | Thiết lập người dùng |
| `NgayLe.txt`, `NghiBu.txt` | Thêm ngày lễ, ngày nghỉ bù |
| `Gio.txt`, `SinhNhat.txt` | Ngày giỗ, sinh nhật đã nhập |
| `BaoThuc.txt` | Danh sách nhắc nhở |
| `CauNoiHay.txt` | Thêm câu nói hay (mỗi dòng `Nội dung — Nhãn`, dùng ` | ` để tách hàng thơ) |
| `SaoLuu\` | Các bản sao lưu `.zip` |

Dùng nút **Sao lưu / Khôi phục** trong Cài đặt thay vì chép tay.

## 🔐 Kiểm tra tính toàn vẹn của file

Exe phát hành được **ký số** bằng chứng chỉ cá nhân *Le Quoc Viet* (chứng chỉ tự ký). Chữ ký giúp **phát hiện file bị chỉnh sửa sau khi ký**; vì là chứng chỉ tự ký nên Windows chưa tự tin tưởng — hãy **đối chiếu vân tay (thumbprint)** và **SHA-256** công bố trong từng bản phát hành (`HASHES.txt`):

```powershell
Get-FileHash .\AmLich_App_v1.0.3.exe -Algorithm SHA256
Get-AuthenticodeSignature .\AmLich_App_v1.0.3.exe | Format-List *
```

Trong ứng dụng: **Cài đặt → Giới thiệu → Kiểm tra chữ ký**.

## 🛠️ Tự build từ mã nguồn

Mỗi bản phát hành kèm **bản sao mã nguồn tự chứa** trong `releases_v<phiên bản>\src\` và có thể build độc lập:

```powershell
cd releases_v1.0.3\src
.\build.ps1 -Version 1.0.3        # build + đóng gói một file exe
.\build.ps1 -Version 1.0.3 -Verify # build lại trong thư mục tạm để kiểm chứng
```

Cần: Windows 10/11 và bộ công cụ nêu trong `HUONG_DAN.md` (phiên bản SDK ghi rõ ở đó). Tuỳ chọn ký số cần `signtool.exe` (Windows SDK) và chứng chỉ trong kho *Current User → Personal*.

## 🗺️ Cấu trúc thư mục

```text
AmLich_App/
├─ releases_v1.0.3/
│  ├─ AmLich_App_v1.0.3.exe     ← file duy nhất cần để chạy
│  ├─ src/                      ← mã nguồn của đúng phiên bản này
│  ├─ HASHES.txt  KiemTraBuild.txt  LeQuocViet.cer
│  └─ Tuy_chon/CauNoiHay.txt    ← bộ câu nói hay đầy đủ (tuỳ chọn)
├─ CHANGELOG.md
├─ HUONG_DAN.md
└─ YEU_CAU.md
```

## 📝 Lịch sử phiên bản

Xem chi tiết trong [`CHANGELOG.md`](CHANGELOG.md). Gần đây:

- **v1.0.3** — nút thu gọn dạng mũi tên `«`, hiển thị giây / múi giờ thứ 2 / giờ 12–24 (SA–CH), giờ nhắc mặc định 06:00, sửa lỗi bẻ chữ giữa từ, viết lại hướng dẫn Windhawk.
- **v1.0.2** — nền xám phân biệt Thứ Bảy, Chủ nhật; gạch chân ngày thập trai kèm chú thích; sửa lỗi bẻ chữ ở *Lời nói hay* và *Sắp tới*.

## 🙏 Ghi công

- **Thuật toán âm lịch**: Hồ Ngọc Đức — <https://www.xemamlich.uhm.vn/>.
- **Mod âm lịch cho Windhawk** (logic Can Chi, Trực, giờ hoàng đạo được chuyển sang ứng dụng): tác giả **A hiệp Ba vì**, giấy phép GPL-3.0 — dự án dựa trên mã này nên cũng phát hành theo **GPL-3.0**.
- **Windhawk**: [ramensoftware/windhawk](https://github.com/ramensoftware/windhawk).
- **Thời tiết**: [Open-Meteo](https://open-meteo.com/) và [WeatherAPI.com](https://www.weatherapi.com/).
- **Câu nói hay**: tục ngữ – thành ngữ – ca dao dân gian, lời Kinh Pháp Cú (bản dịch HT. Thích Minh Châu / Tâm Minh Ngô Tằng Giao), các câu về đất nước từ [vanvn.net](https://vanvn.net/nhung-cau-noi-ve-dat-nuoc-viet-nam/), [THCS Bình Tân](https://thcsbinhtan.hcm.edu.vn/) và [Diệu Pháp Âm](https://dieuphapam.net/).
- Ý tưởng giao diện: *Modern Clock & Calendar* (KDE) — chỉ tham khảo phong cách, không sao chép mã.

## 📜 Giấy phép

Phát hành theo **GNU General Public License v3.0** (xem [`LICENSE`](LICENSE)). Phần dữ liệu câu nói hay, bản dịch kinh và nội dung trích từ các trang web thuộc quyền của chủ sở hữu tương ứng và chỉ được dùng ở dạng trích ngắn, ghi rõ nguồn.

## 👤 Tác giả

**Lê Quốc Việt** — nếu thấy ứng dụng hữu ích, hãy cho dự án một ⭐ và gửi góp ý/lỗi qua mục **[Issues](../../issues)**.
