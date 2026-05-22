# LAB 9 - SOFTWARE TESTING SUMMARY REPORT

**Student ID:** [Điền MSSV của bạn]
**Student Name:** [Điền Tên của bạn]

---

## 1. INTRODUCTION

### Purpose of exercises
Mục đích của bài thực hành này là giúp sinh viên áp dụng các khái niệm kiểm thử phần mềm vào thực tế bằng cách xây dựng hệ thống unit tests tự động, thực hiện kiểm thử các giá trị biên, và tự động hóa kiểm thử giao diện người dùng (UI testing).

### Testing concepts learned
- **Unit Testing (.NET Core):** Cách thiết lập và viết test tự động bằng framework xUnit.
- **Equivalence Partitioning (EP) & Boundary Value Analysis (BVA):** Kỹ thuật phân hoạch tương đương và phân tích giá trị biên để bao phủ các trường hợp logic cốt lõi cũng như các lỗi tràn số (overflow/underflow).
- **Data-Driven Testing:** Sử dụng `CsvHelper` để đọc bộ dữ liệu kiểm thử trực tiếp từ các file `.csv`.
- **Exception Testing:** Kiểm tra mã nguồn có ném ra đúng các ngoại lệ (Exceptions) cần thiết khi luồng dữ liệu không hợp lệ hay không.
- **Web UI Automation:** Sử dụng Selenium WebDriver để tự động hóa trình duyệt và tương tác với các phần tử giao diện.
- **Test Reporting:** Sử dụng Allure để tự động xuất và cấu hình báo cáo trực quan về kết quả test.

---

## 2. EXERCISES SECTION

### Exercise 1 - BasicMath Class
- **What was done:** Xây dựng class `BasicMaths` chứa các phép toán cơ bản (Add, Subtract, Multiply, Divide). Triển khai Unit tests bao gồm các trường hợp EP (số dương, số âm, số 0) và BVA (`int.MaxValue`, `int.MinValue`). Bắt các ngoại lệ như `DivideByZeroException` khi chia cho 0.
- **What was learned:** Hiểu cách thiết lập project test xUnit, sử dụng các attributes như `[Theory]` và `[InlineData]` để thực thi một hàm test với nhiều dữ liệu khác nhau. Nhận biết tầm quan trọng của việc kiểm tra giá trị biên.
> 📸 **[CHÚ Ý CHÈN ẢNH TẠI ĐÂY]**
> - *Chụp màn hình file mã nguồn `BasicMaths.cs` và `BasicMathsTests.cs` trên Visual Studio.*

### Exercise 2 - Multiple Values and Data Source
- **What was done:** Mở rộng bài kiểm tra toán học bằng cách nạp dữ liệu kiểm thử từ các file CSV (`add_testdata.csv`, `subtract_testdata.csv`, v.v.). Sử dụng `[MemberData]` để liên kết file với hàm test.
- **What was learned:** Nắm được cách thực hiện Data-Driven Testing, giúp dễ dàng duy trì số lượng lớn các kịch bản test case bên ngoài mã nguồn.
> 📸 **[CHÚ Ý CHÈN ẢNH TẠI ĐÂY]**
> - *Chụp màn hình nội dung file CSV và class `CalculatorCsvTests.cs`.*
> - *Chụp màn hình cửa sổ **Test Explorer** hiển thị tất cả các test của BasicMath đều có dấu check xanh (Passed).*

### Exercise 3 - Bank Account
- **What was done:** Xây dựng class `BankAccount` giả lập tài khoản ngân hàng với các nghiệp vụ `Credit`, `Debit`, và `Withdraw`. Viết Unit test đảm bảo chương trình chặn và ném ra lỗi `InvalidOperationException: "Insufficient funds"` khi số dư không đủ. Kết hợp kiểm thử cả dữ liệu dạng Inline và dạng đọc từ file CSV.
- **What was learned:** Cách kiểm tra logic nghiệp vụ phức tạp, xử lý các test case theo "đường dẫn lỗi" (negative paths), và kiểm thử trạng thái dữ liệu thay đổi của đối tượng.
> 📸 **[CHÚ Ý CHÈN ẢNH TẠI ĐÂY]**
> - *Chụp màn hình file `BankAccount.cs` và `BankAccountTests.cs`.*
> - *Chụp màn hình **Test Explorer** hiển thị các test của BankAccount đều Pass.*

### Exercise 4 - Login Automation Test
- **What was done:** Cài đặt Selenium WebDriver để tự động tương tác với trang `login.html`. Tự động điền Username, Password, và click nút Login. Thêm thư viện báo cáo bằng Allure và gắn tag cho các hàm test (`[AllureFeature]`, `[AllureStory]`).
- **What was learned:** Cách định vị phần tử HTML qua Id, tự động hóa các thao tác trên trình duyệt, và cấu hình thư viện xuất báo cáo đồ họa phục vụ Automation Testing chuyên nghiệp.
> 📸 **[CHÚ Ý CHÈN ẢNH TẠI ĐÂY]**
> - *Chụp màn hình file `LoginTests.cs`.*
> - *Chụp màn hình (F5) lúc Selenium bật trình duyệt Chrome tự động đăng nhập.*
> - *Chụp màn hình **Test Explorer** hiển thị các test Login đều Pass.*
> - *Chụp màn hình giao diện Web Report của Allure sau khi chạy lệnh `allure serve`.*

---

## 3. SCREENSHOTS SUMMARY

*Lưu ý cho sinh viên: Toàn bộ ảnh chụp màn hình trong báo cáo cần được đánh chỉ mục rõ ràng (VD: Hình 1, Hình 2...).*

> 📸 **[CHÚ Ý CHÈN ẢNH TẠI ĐÂY]**
> - *Chụp màn hình kho lưu trữ **GitHub** thể hiện lịch sử commit và mã nguồn đã được đẩy lên đầy đủ.*

---

## 4. CONCLUSION

### Learning experience
Qua bài thực hành này, bản thân em đã trải nghiệm việc áp dụng các nguyên lý kiểm thử lý thuyết vào một dự án .NET thực tế. Chuyển đổi từ việc tự tay kiểm tra chương trình (Manual Testing) sang Kiểm thử tự động (Automated Testing) với xUnit và Selenium.

### Challenges
- Xử lý các lỗi mapping dữ liệu từ file CSV sang object trong C# (CsvHelper bắt buộc tên cột phải trùng khớp với tên thuộc tính nếu không có cấu hình Name Attribute cụ thể).
- Thiết lập đường dẫn môi trường (Path) thích hợp để Selenium tìm thấy file trang web `login.html` nội bộ.
- Hiểu và cấu hình chính xác cho Allure Report có thể bắt được logs của Test Explorer.

### Knowledge gained
- Có khả năng tự thiết lập cấu trúc của Test Project trong .NET.
- Có khả năng áp dụng thành thạo BVA và EP để tự viết các test cases đầy đủ độ bao phủ.
- Biết cách sử dụng CsvHelper để chạy test hàng loạt (Data-Driven Test).
- Thành thạo việc tạo script kiểm thử UI bằng Selenium.

---

## APPENDIX

- **GitHub Repository Link:** [ĐIỀN ĐƯỜNG DẪN GITHUB CỦA BẠN VÀO ĐÂY]
