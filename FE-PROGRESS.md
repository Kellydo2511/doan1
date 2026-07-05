# FE Integration Progress

Theo dõi tiến trình tích hợp Frontend (Angular) với Backend (BookingOderApi).

**Cập nhật lần cuối:** 2026-07-04

---

## Phase 0 — Nền tảng

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 0.1 | Cấu hình `apiUrl` trong environment | ✅ Done | `http://localhost:5025` |
| 0.2 | Interface `ApiResponse<T>` | ✅ Done | `src/app/interfaces/api-response.ts` |
| 0.3 | Base `ApiService` | ✅ Done | `src/app/services/api.service.ts` |
| 0.4 | HTTP Interceptor (JWT + 401) | ✅ Done | `src/app/services/auth-interceptor.ts` |
| 0.5 | Loading global + error handling | ✅ Done | `LoadingService` + overlay trong `app.ts` |
| 0.6 | Route fixes | ✅ Done | `/no-access`, cart → `/customer/orders` |
| 0.7 | CORS BE cho Angular | ✅ Done | Thêm `http://localhost:4200` |
| 0.8 | Dev: tắt HTTPS redirect | ✅ Done | Tránh lỗi CORS/307 từ FE |

---

## Phase 1 — Auth

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 1.1 | AuthService gọi API | ✅ Done | `POST /api/auth/login`, `GET /api/auth/me` |
| 1.2 | Lưu JWT + user profile | ✅ Done | localStorage: token, role, user |
| 1.3 | Login page nối API | ✅ Done | Redirect theo role |
| 1.4 | Load profile ở admin layout | ✅ Done | Hiển thị tên + logout |
| 1.5 | Logout | ✅ Done | Xóa session + redirect `/login` |
| 1.6 | AuthGuard với JWT thật | ✅ Done | Giữ logic role hiện tại |
| 1.7 | Đổi mật khẩu | ⬜ Pending | `POST /api/auth/change-password` |

---

## Phase 2 — Categories & Products

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 2.1 | CategoryService | ✅ Done | CRUD `/api/categories` |
| 2.2 | Categories page + dialog | ✅ Done | Load/create/update/delete API |
| 2.3 | ProductService | ✅ Done | CRUD `/api/products` |
| 2.4 | Products page + dialog | ✅ Done | Phân trang + search server-side |
| 2.5 | Categories dropdown trong product dialog | ✅ Done | Load từ CategoryService |

**Test Phase 2:**
1. Login `admin` / `123`
2. `/admin/categories` — xem, thêm, sửa, xóa danh mục
3. `/admin/products` — xem, tìm, thêm, sửa, xóa sản phẩm

---

## Phase 3 — Users

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 3.1 | UserService | ✅ Done | CRUD + lock/unlock `/api/users` |
| 3.2 | Users page | ✅ Done | Phân trang, search, khóa/mở khóa |
| 3.3 | User dialog | ✅ Done | Tạo qua `POST /api/auth/register`, sửa qua PUT |
| 3.4 | Lock / Unlock | ✅ Done | Nút lock trên bảng |
| 3.5 | Xóa user | ✅ Done | Không cho xóa chính mình |

**Test Phase 3:**
1. Login `admin` / `123` → `/admin/users`
2. Xem danh sách staff seed
3. Thêm nhân viên mới (role Staff)
4. Sửa role / thông tin
5. Khóa/mở khóa tài khoản
6. Xóa user (không xóa được chính admin đang login)

---

## Phase 4 — Dashboard

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 4.1 | DashboardService | ✅ Done | `GET /api/dashboard` |
| 4.2 | Dashboard page | ✅ Done | Thay số hardcode bằng API |
| 4.3 | Biểu đồ doanh thu | ✅ Done | `revenueByMonth` |
| 4.4 | Top 5 sản phẩm | ✅ Done | Bảng `top5Products` |

**Test Phase 4:**
1. Login `admin` / `123` → `/admin/dashboard`
2. Kiểm tra 4 thẻ thống kê + đơn chờ/hủy
3. Biểu đồ doanh thu theo tháng
4. Bảng top 5 sản phẩm

---

## Phase 5 — Shop / POS

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 5.1 | Load products cho shop | ✅ Done | `ProductService`, filter active + còn stock |
| 5.2 | Chọn bàn / Take away | ✅ Done | `ShopService` shared state |
| 5.3 | Giỏ hàng + tạo đơn | ✅ Done | `POST /api/orders` |
| 5.4 | Thanh toán | ✅ Done | `POST /api/payments` (Cash / BankTransfer) |
| 5.5 | BE: Staff đọc products/categories | ✅ Done | GET mở cho Staff/Manager |

**Test Phase 5:**
1. Login `staff` / `123` → `/shop`
2. Chọn bàn hoặc Take away → click sản phẩm thêm vào giỏ
3. Nhấn **Tạo đơn** → hóa đơn hiện bên phải
4. **Thanh toán tiền mặt** hoặc **Chuyển khoản**
5. Admin cũng test được qua `/admin/shop`

---

## Phase 6 — Customer (QR)

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 6.1 | Menu công khai | ✅ Done | `GET /api/customer/menu` |
| 6.2 | Đặt món | ✅ Done | `POST /api/customer/orders` |
| 6.3 | Tracking đơn | ✅ Done | `GET /api/customer/orders/{orderCode}` |
| 6.4 | QR query `?table=` | ✅ Done | Lưu bàn vào localStorage |

**Test Phase 6:**
1. Restart BE (endpoint mới)
2. Mở `http://localhost:4200/customer/menu?table=3`
3. Thêm món → Giỏ hàng → **Gọi món**
4. Tab **Đơn hàng** xem trạng thái (Pending → Paid sau khi staff thanh toán ở POS)
5. Tra cứu bằng mã đơn `ORD...`

---

## Phase 7 — Admin Orders

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 7.1 | Route `/admin/orders` | ✅ Done | Thêm vào sidebar + app.routes |
| 7.2 | Danh sách đơn | ✅ Done | `GET /api/orders` phân trang |
| 7.3 | Tìm + lọc trạng thái | ✅ Done | search mã đơn, filter Pending/Paid/Cancelled |
| 7.4 | Chi tiết đơn | ✅ Done | Dialog `GET /api/orders/{id}` |

**Test Phase 7:**
1. Login `admin` / `123` → `/admin/orders`
2. Xem danh sách đơn (POS + QR customer)
3. Lọc theo trạng thái, tìm mã `ORD...`
4. Bấm icon mắt xem chi tiết món

---

## Phase 8 — Cleanup

| # | Đầu mục | Trạng thái | Ghi chú |
|---|---------|------------|---------|
| 8.1 | Interfaces cleanup | ✅ Done | `CartItem`, xóa `categories.ts` trùng |
| 8.2 | Xóa mock data | ✅ Done | `data.ts`, `Food`, `Tag` |
| 8.3 | Trang Bàn + QR | ✅ Done | 10 bàn, link `/customer/menu?table=` |
| 8.4 | `environment.appUrl` | ✅ Done | Dùng cho QR code |
| 8.5 | Rename `CustomerCart` | ✅ Done | Thay class `cart` |

**Test Phase 8:**
1. `/admin/tables` — xem QR 10 bàn, bấm **Mở menu**
2. Quét QR → mở đúng `/customer/menu?table=N`
3. Build FE không lỗi, không còn import mock cũ

---

## Test nhanh Phase 0 + 1

1. Chạy BE: `dotnet run --project BookingOderApi/BookingOderApi.API`
2. Chạy FE: `ng serve`
3. Mở `http://localhost:4200/login`
4. Đăng nhập `admin` / `123` → redirect `/admin/dashboard`
5. Đăng nhập `staff` / `123` → redirect `/shop`
6. Kiểm tra DevTools → Network: request có header `Authorization: Bearer ...`

---

## Tài khoản seed (BE)

| Username | Password | Role |
|----------|----------|------|
| admin | 123 | Admin |
| staff | 123 | Staff |
| staff2 | 123 | Staff |
| staff3 | 123 | Staff |
