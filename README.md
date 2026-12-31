# PHẦN MỀM QUẢN LÝ NGHỈ PHÉP

Phần mềm quản lý nghỉ phép phục vụ nghiệp vụ của Tổ Chính trị, trong thời gian đi lính khóa 2025-2027.

## Mục lục

- [Cài đặt](#cai-dat)
- [Chuẩn bị dữ liệu](#chuan-bi-du-lieu)
- [Chạy dự án](#chay-du-an)
  - [run](#run)
  - [watch](#watch)
  - [build](#build)
- [Phát hành](#phat-hanh)
  - [Thư mục chứa phần mềm](#thu-muc-chua-phan-mem)
- [Đăng nhập](#dang-nhap)

<a name="cai-dat"></a>
## Cài đặt

```bash
git clone https://github.com
cd QuanLyNghiPhep/
mkdir data/
```

<a name="chuan-bi-du-lieu"></a>
## Chuẩn bị dữ liệu

- Đặt file Excel vào thư mục: `data/[tên file].xlsx`
- Cấu trúc các cột trong file Excel:

| Id | Họ và tên | Ngày sinh | Vào CAND | Quê quán | Nơi ở hiện nay | Cấp bậc | Chức vụ | Đơn vị | CCCD | Dân tộc | Số điện thoại |
| :--- | :---: | :---: | :--- | :--- | :---: | :--- | :--- | :---: | :---: | :---: | :---: |


**Lưu ý định dạng dữ liệu:**
1. Số hiệu CAND
2. Ngày sinh:
   - Định dạng ngày `dd/mm/yyyy`
   - Nếu tháng nhỏ hơn 10 phải thêm số `'0'` ở trước (ví dụ: `05/09/2000`)
3. Vào CAND: định dạng tương tự mục 2.
4. CCCD, Số điện thoại: định dạng chuỗi (Text) để giữ lại số `'0'` ở đầu.

<a name="chay-du-an"></a>
## Chạy dự án

<a name="run"></a>
### run
```bash
make
```

<a name="watch"></a>
### watch
```bash
make watch
```

<a name="build"></a>
### build
```bash
make build
```

<a name="phat-hanh"></a>
## Phát hành

- **Windows:**
```bash
make release-window
```

- **Linux:**
```bash
make release-linux
```

<a name="thu-muc-chua-phan-mem"></a>
### Thư mục chứa phần mềm

- **Windows:**
```bash
cd release/bin/windows
```

- **Linux:**
```bash
cd release/bin/linux
```

<a name="dang-nhap"></a>
## Đăng nhập

- **User name:** `admin`
- **Password:** `123`

---
Happy coding!

