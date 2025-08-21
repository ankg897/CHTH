using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using System.Threading;
using NUnit.Framework;

namespace DangKhoiTest
{
    public class NUnitTestItemNguyenKhoi
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://localhost:44373/");
            LoginAsAdmin();
        }

        private void LoginAsAdmin()
        {
            // Điều hướng đến trang đăng nhập
            driver.FindElement(By.CssSelector("a[href='/User/Dangnhap']")).Click();
            Thread.Sleep(1000);

            // Nhập thông tin đăng nhập admin
            driver.FindElement(By.Name("userMail")).SendKeys("Admin@gmail.com");
            driver.FindElement(By.Name("password")).SendKeys("123456");
            driver.FindElement(By.CssSelector("input[value='Đăng nhập']")).Click();
            Thread.Sleep(2000);
        }
        private void LoginAsUser(string email, string password)
        {
            driver.FindElement(By.CssSelector("a[href='/User/Dangnhap']")).Click();
            Thread.Sleep(1000);
            driver.FindElement(By.Name("userMail")).SendKeys(email);
            driver.FindElement(By.Name("password")).SendKeys(password);
            driver.FindElement(By.CssSelector("input[value='Đăng nhập']")).Click();
            Thread.Sleep(2000);
        }

        private void Logout()
        {
            driver.FindElement(By.LinkText("Đăng xuất")).Click();
            Thread.Sleep(1000);
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            driver.Close();
        }

        [Test]
        public void Test_CreateNewOrder()
        {
            // Điều hướng đến trang tạo đơn hàng
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/DonHangs/Create");
            Thread.Sleep(1000);

            // Điền thông tin đơn hàng
            driver.FindElement(By.Id("NgayDat")).SendKeys("2023-10-10");
            driver.FindElement(By.Id("TinhTrang")).SendKeys("1");
            driver.FindElement(By.Id("ThanhToan")).SendKeys("2");
            driver.FindElement(By.Id("DiaChiNhanHang")).SendKeys("123 Test Street");
            driver.FindElement(By.Id("MaNguoiDung")).SendKeys("1");
            driver.FindElement(By.Id("TongTien")).SendKeys("1000000");

            // Submit form
            driver.FindElement(By.CssSelector("input[value='Tạo']")).Click();
            Thread.Sleep(2000);

            // Verify chuyển hướng về trang Index
            Assert.IsTrue(driver.Url.Contains("/Admin/DonHangs"));
        }

        [Test]
        public void Test_EditOrder()
        {
            // Điều hướng đến trang quản lý đơn hàng
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/DonHangs");
            Thread.Sleep(2000);

            // Click nút Sửa đầu tiên
            var editButtons = driver.FindElements(By.LinkText("Sửa"));
            if (editButtons.Count > 0)
            {
                editButtons[0].Click();
                Thread.Sleep(1000);

                // Sửa thông tin
                var addressField = driver.FindElement(By.Id("DiaChiNhanHang"));
                addressField.Clear();
                addressField.SendKeys("456 Updated Address");
                driver.FindElement(By.CssSelector("input[value='Lưu']")).Click();
                Thread.Sleep(2000);

                // Verify cập nhật thành công
                Assert.IsTrue(driver.PageSource.Contains("456 Updated Address"));
            }
        }

        [Test]
        public void Test_DeleteOrder()
        {
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/DonHangs");
            Thread.Sleep(2000);

            var deleteButtons = driver.FindElements(By.LinkText("Xóa"));
            if (deleteButtons.Count > 0)
            {
                deleteButtons[0].Click();
                Thread.Sleep(1000);

                // Xác nhận xóa
                driver.FindElement(By.CssSelector("input[value='Xóa']")).Click();
                Thread.Sleep(2000);

                // Verify xóa thành công
                Assert.IsFalse(driver.PageSource.Contains(deleteButtons[0].GetAttribute("data-order-id")));
            }
        }

        [Test]
        public void Test_ViewOrderDetails()
        {
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/DonHangs");
            Thread.Sleep(2000);

            var viewButtons = driver.FindElements(By.LinkText("Xem"));
            if (viewButtons.Count > 0)
            {
                viewButtons[0].Click();
                Thread.Sleep(2000);

                // Verify hiển thị chi tiết
                Assert.IsTrue(driver.PageSource.Contains("Chi tiết đơn hàng"));
                Assert.IsTrue(driver.FindElement(By.ClassName("table")).Displayed);
            }
        }

        [Test]
        public void Test_ExportPDF()
        {
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/DonHangs");
            Thread.Sleep(2000);

            var pdfButtons = driver.FindElements(By.LinkText("Xuất PDF"));
            if (pdfButtons.Count > 0)
            {
                string mainWindow = driver.CurrentWindowHandle;
                pdfButtons[0].Click();
                Thread.Sleep(5000); // Thời gian download

                // Verify không có lỗi
                Assert.AreEqual(1, driver.WindowHandles.Count); // Không mở tab mới
            }
        }
        [Test]
        public void Test_AddAdminAccount()
        {
            // Điều hướng đến trang quản lý tài khoản
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/TaiKhoans/Create");
            Thread.Sleep(1000);

            // Điền thông tin tài khoản mới
            driver.FindElement(By.Id("HoTen")).SendKeys("New Admin");
            driver.FindElement(By.Id("Email")).SendKeys("newadmin@test.com");
            driver.FindElement(By.Id("Password")).SendKeys("SecurePass123!");
            driver.FindElement(By.Id("ConfirmPassword")).SendKeys("SecurePass123!");
            driver.FindElement(By.Id("PhoneNumber")).SendKeys("0912345678");
            driver.FindElement(By.Id("Role")).SendKeys("Admin"); // Chọn role Admin

            // Submit form
            driver.FindElement(By.CssSelector("input[value='Tạo']")).Click();
            Thread.Sleep(2000);

            // Verify
            Assert.IsTrue(driver.PageSource.Contains("newadmin@test.com"));
        }

        [Test]
        public void Test_EditAdminAccount()
        {
            // Điều hướng đến danh sách tài khoản
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/TaiKhoans");
            Thread.Sleep(2000);

            // Tìm và click Edit cho tài khoản admin
            var editButtons = driver.FindElements(By.XPath("//tr[td[contains(.,'Admin')]]//a[contains(text(),'Sửa')]"));
            if (editButtons.Count > 0)
            {
                editButtons[0].Click();
                Thread.Sleep(1000);

                // Cập nhật thông tin
                var phoneField = driver.FindElement(By.Id("PhoneNumber"));
                phoneField.Clear();
                phoneField.SendKeys("0987654321");
                driver.FindElement(By.CssSelector("input[value='Lưu']")).Click();
                Thread.Sleep(2000);

                // Verify
                Assert.IsTrue(driver.PageSource.Contains("0987654321"));
            }
        }

        [Test]
        public void Test_DeleteAdminAccount()
        {
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/TaiKhoans");
            Thread.Sleep(2000);

            // Tìm các tài khoản không phải admin chính
            var deleteButtons = driver.FindElements(By.XPath("//tr[td[contains(.,'Admin') and not(contains(.,'Admin@gmail.com'))]]//a[contains(text(),'Xóa')]"));
            if (deleteButtons.Count > 0)
            {
                string targetEmail = deleteButtons[0].FindElement(By.XPath("../preceding-sibling::td[2]")).Text;

                deleteButtons[0].Click();
                Thread.Sleep(1000);

                // Xác nhận xóa
                driver.FindElement(By.CssSelector("input[value='Xóa']")).Click();
                Thread.Sleep(2000);

                // Verify
                Assert.IsFalse(driver.PageSource.Contains(targetEmail));
            }
        }

        [Test]
        public void Test_AdminAccountValidation()
        {
            // Kiểm tra validation form
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/TaiKhoans/Create");
            Thread.Sleep(1000);

            // Submit form trống
            driver.FindElement(By.CssSelector("input[value='Tạo']")).Click();
            Thread.Sleep(1000);

            // Verify các thông báo lỗi
            Assert.IsTrue(driver.PageSource.Contains("Họ tên là bắt buộc"));
            Assert.IsTrue(driver.PageSource.Contains("Email là bắt buộc"));
        }

        [Test]
        public void Test_EditCategoryAndVerifyProducts()
        {
            // Chỉnh sửa loại hàng
            EditCategory("Rượu", " Nước - Cập nhật 2024");

            // Kiểm tra trong sản phẩm
            VerifyProductCategoryUpdate("Rượu đế", "Nước - Cập nhật 2024");
        }

        [Test]
        public void Test_EditSupplierAndVerifyProducts()
        {
            // Chỉnh sửa nhà cung cấp
            EditSupplier("Công Ty TNHH Shopee.", "Công Ty TNHH Nước giải khát");

            // Kiểm tra trong sản phẩm
            VerifyProductSupplierUpdate("Rượu đế", "Công Ty TNHH Nước giải khát");
        }

        private void EditCategory(string originalName, string newName)
        {
            // Điều hướng đến quản lý loại hàng
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/LoaiHangs");
            Thread.Sleep(2000);

            // Tìm và click nút sửa
            var editButton = driver.FindElement(By.XPath($"//tr[td[text()='{originalName}']]//a[contains(@href,'Edit')]"));
            editButton.Click();
            Thread.Sleep(1000);

            // Cập nhật tên loại hàng
            var categoryField = driver.FindElement(By.Id("TenLoai"));
            categoryField.Clear();
            categoryField.SendKeys(newName);
            driver.FindElement(By.CssSelector("input[value='Lưu']")).Click();
            Thread.Sleep(2000);
        }

        private void VerifyProductCategoryUpdate(string productName, string expectedCategory)
        {
            // Điều hướng đến sản phẩm
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/SanPhams");
            Thread.Sleep(2000);

            // Tìm sản phẩm và kiểm tra loại hàng
            var categoryCell = driver.FindElement(By.XPath($"//tr[td[text()='{productName}']]/td[contains(@class,'category')]"));
            Assert.AreEqual(expectedCategory, categoryCell.Text);
        }

        private void EditSupplier(string originalName, string newName)
        {
            // Điều hướng đến quản lý nhà cung cấp
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/NhaCungCaps");
            Thread.Sleep(2000);

            // Tìm và click nút sửa
            var editButton = driver.FindElement(By.XPath($"//tr[td[text()='{originalName}']]//a[contains(@href,'Edit')]"));
            editButton.Click();
            Thread.Sleep(1000);

            // Cập nhật tên nhà cung cấp
            var supplierField = driver.FindElement(By.Id("TenNCC"));
            supplierField.Clear();
            supplierField.SendKeys(newName);
            driver.FindElement(By.CssSelector("input[value='Lưu']")).Click();
            Thread.Sleep(2000);
        }

        private void VerifyProductSupplierUpdate(string productName, string expectedSupplier)
        {
            // Điều hướng đến sản phẩm
            driver.Navigate().GoToUrl("https://localhost:44373/Admin/SanPhams");
            Thread.Sleep(2000);

            // Tìm sản phẩm và kiểm tra nhà cung cấp
            var supplierCell = driver.FindElement(By.XPath($"//tr[td[text()='{productName}']]/td[contains(@class,'supplier')]"));
            Assert.AreEqual(expectedSupplier, supplierCell.Text);
        }

        [Test]
        public void Test_AddToCartAndEditQuantity()
        {
            // Login as normal user
            LoginAsUser("Thanhdien@gmail.com", "123456");

            // Add product to cart
            driver.Navigate().GoToUrl("https://localhost:44373/Product/Detail/1");
            driver.FindElement(By.CssSelector("form[action='/Cart/AddItem'] button")).Click();
            Thread.Sleep(2000);

            // Edit quantity
            driver.Navigate().GoToUrl("https://localhost:44373/Cart");
            var quantityInput = driver.FindElement(By.Name("Quantity"));
            quantityInput.Clear();
            quantityInput.SendKeys("2");
            driver.FindElement(By.CssSelector("input[value='Cập nhật']")).Click();
            Thread.Sleep(2000);

            // Verify
            var updatedQuantity = driver.FindElement(By.Name("Quantity")).GetAttribute("value");
            Assert.AreEqual("2", updatedQuantity);
        }

        [Test]
        public void Test_AddToCartAndRemoveItem()
        {
            LoginAsUser("Thanhdien@gmail.com", "123456");

            // Add product to cart
            driver.Navigate().GoToUrl("https://localhost:44373/Product/Detail/1");
            driver.FindElement(By.CssSelector("form[action='/Cart/AddItem'] button")).Click();
            Thread.Sleep(2000);

            // Remove item
            driver.Navigate().GoToUrl("https://localhost:44373/Cart");
            driver.FindElement(By.LinkText("Xóa")).Click();
            Thread.Sleep(2000);

            // Verify
            Assert.IsTrue(driver.PageSource.Contains("Giỏ hàng của bạn đang trống"));
        }

        [Test]
        public void Test_ViewOrderHistory()
        {
            LoginAsUser("Thanhdien@gmail.com", "123456");

            // View order history
            driver.FindElement(By.LinkText("Đơn hàng")).Click();
            Thread.Sleep(2000);

            // Verify orders exist
            var orderRows = driver.FindElements(By.CssSelector(".order-history tr"));
            if (orderRows.Count <= 1)
            {
                Assert.Fail("The order should be greater than 1");
            }
        }

        [Test]
        public void Test_EditAccountInfo()
        {
            LoginAsUser("Thanhdien@gmail.com", "123456");

            // Edit profile
            driver.FindElement(By.LinkText("Thông tin tài khoản")).Click();
            Thread.Sleep(1000);

            var phoneField = driver.FindElement(By.Id("PhoneNumber"));
            phoneField.Clear();
            phoneField.SendKeys("0987654321");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            Thread.Sleep(2000);

            // Verify
            Assert.IsTrue(driver.PageSource.Contains("0987654321"));
        }
    }
}



