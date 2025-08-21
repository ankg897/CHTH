using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework.Legacy;
using OfficeOpenXml;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;
using NUnit.Framework.Interfaces;
using TestContext = NUnit.Framework.TestContext;
using OpenQA.Selenium.Edge;

namespace MinhTuTest
{
    public class NUnitTestItemMinhTu
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            // 1. Initialize Edge browser
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://localhost:44373/");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

        [Test]
        public void XemChiTietDonHang()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Click vào nút Đăng nhập
            driver.FindElement(By.CssSelector("a.nav-link.py-3.px-0.px-lg-3.rounded[href='/User/Dangnhap']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 6. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);


            // 8. Bấm vào 1 mặt hàng bất kì
            driver.FindElement(By.CssSelector("a[href='/sanpham/xemchitiet?MaSP=1']")).Click();
            Thread.Sleep(750);

            // 9. Kiểm tra xem trang chi tiết sản phẩm đã load chưa
            IWebElement check4 = driver.FindElement(By.CssSelector("h1.display-5.fw-bolder"));
            Assert.That(check4, Is.Not.Null);
            Thread.Sleep(750);

            Assert.That(driver.FindElement(By.CssSelector("div.small.mb-1")).Displayed, Is.True, "Tên Loại hàng và nhà cung cấp không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("h1.display-5.fw-bolder")).Displayed, Is.True, "Tên sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("div.fs-5.mb-5")).Displayed, Is.True, "Giá sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("p.lead")).Displayed, Is.True, "Mô tả sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.Id("bgnGioHang")).Displayed, Is.True, "Nút thêm vào giỏ hàng không tồn tại.");

            // 10. Click vào "Thêm vào giỏ hàng"
            driver.FindElement(By.Id("bgnGioHang")).Click();
            Thread.Sleep(750);

            // 11. Kiểm tra xem đã thêm vào giỏ hàng thành công chưa
            IWebElement check5 = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.That(check5, Is.Not.Null);
            Thread.Sleep(750);

            // 12. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 13.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            IWebElement check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 14. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 15. Click vào "Đặt hàng"
            driver.FindElement(By.XPath("//input[@type='submit' and @value='Đặt hàng' and contains(@class, 'btn btn-success')]")).Click();
            Thread.Sleep(750);

            // 16. Kiểm tra xem đã chuyển qua trang đặt hàng chưa
            IWebElement check7 = driver.FindElement(By.XPath("//h2[contains(text(), 'Trang thanh toán')]"));
            Assert.That(check7, Is.Not.Null);
            Thread.Sleep(750);

            // 17. Điền địa chỉ đặt hàng
            driver.FindElement(By.Id("DiaChiNhanHang")).SendKeys("123 Đường ABC, Quận XYZ, TP.HCM");
            Thread.Sleep(750);

            // 18. Click vào "Đặt hàng ngay"
            driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input")).Click();
            Thread.Sleep(750);

            // 19. Kiểm tra xem đã chuyển qua trang danh sách đơn hàng hay chưa
            IWebElement check8 = driver.FindElement(By.XPath("//h2[contains(text(), 'Danh sách đơn hàng')]"));
            Assert.That(check8, Is.Not.Null);
            Thread.Sleep(750);

            // 20. Bấm vào nút chi tiết
            driver.FindElement(By.CssSelector("body > center > table > tbody > tr:nth-child(2) > td:nth-child(7) > button")).Click();
            Thread.Sleep(750);

            // 21. Kiểm tra xem đã chuyển qua trang chi tiết đơn hàng hay chưa
            IWebElement check9 = driver.FindElement(By.XPath("//h2[contains(text(), 'Chi tiết đơn hàng')]"));
            Assert.That(check9, Is.Not.Null);
            Thread.Sleep(750);

            // 21. Kiểm tra xem đơn hàng đã xuất hiện chưa
            for (int i = 2; i < 10; i++)
            {
                IWebElement check10 = driver.FindElement(By.XPath("/html/body/center/table/tbody/tr[" + i + "]"));
                Assert.That(check10, Is.Not.Null);
                break;
            }
        }

        [Test]
        public void XemChiTietDonHangKhongDN()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Bấm vào 1 mặt hàng bất kì
            driver.FindElement(By.CssSelector("a[href='/sanpham/xemchitiet?MaSP=1']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra xem trang chi tiết sản phẩm đã load chưa
            IWebElement check4 = driver.FindElement(By.CssSelector("h1.display-5.fw-bolder"));
            Assert.That(check4, Is.Not.Null);
            Thread.Sleep(750);

            Assert.That(driver.FindElement(By.CssSelector("div.small.mb-1")).Displayed, Is.True, "Tên Loại hàng và nhà cung cấp không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("h1.display-5.fw-bolder")).Displayed, Is.True, "Tên sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("div.fs-5.mb-5")).Displayed, Is.True, "Giá sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("p.lead")).Displayed, Is.True, "Mô tả sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.Id("bgnGioHang")).Displayed, Is.True, "Nút thêm vào giỏ hàng không tồn tại.");

            // 6. Click vào "Thêm vào giỏ hàng"
            driver.FindElement(By.Id("bgnGioHang")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra xem đã thêm vào giỏ hàng thành công chưa
            IWebElement check5 = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.That(check5, Is.Not.Null);
            Thread.Sleep(750);

            // 8. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 9.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            IWebElement check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 10. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 11. Click vào "Đặt hàng"
            driver.FindElement(By.XPath("//input[@type='submit' and @value='Đặt hàng' and contains(@class, 'btn btn-success')]")).Click();
            Thread.Sleep(750);

            // 12. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 13. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 14. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);

            // 15. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 16.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 17. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            check6 = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 18. Click vào "Đặt hàng"
            driver.FindElement(By.XPath("//input[@type='submit' and @value='Đặt hàng' and contains(@class, 'btn btn-success')]")).Click();
            Thread.Sleep(750);

            // 19. Kiểm tra xem đã chuyển qua trang đặt hàng chưa
            IWebElement check7 = driver.FindElement(By.XPath("//h2[contains(text(), 'Trang thanh toán')]"));
            Assert.That(check7, Is.Not.Null);
            Thread.Sleep(750);

            // 20. Điền địa chỉ đặt hàng
            driver.FindElement(By.Id("DiaChiNhanHang")).SendKeys("123 Đường ABC, Quận XYZ, TP.HCM");
            Thread.Sleep(750);

            // 21. Click vào "Đặt hàng ngay"
            driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input")).Click();
            Thread.Sleep(750);

            // 22. Kiểm tra xem đã chuyển qua trang danh sách đơn hàng hay chưa
            IWebElement check8 = driver.FindElement(By.XPath("//h2[contains(text(), 'Danh sách đơn hàng')]"));
            Assert.That(check8, Is.Not.Null);
            Thread.Sleep(750);

            // 23. Bấm vào nút chi tiết
            driver.FindElement(By.CssSelector("body > center > table > tbody > tr:nth-child(2) > td:nth-child(7) > button")).Click();
            Thread.Sleep(750);

            // 24. Kiểm tra xem đã chuyển qua trang chi tiết đơn hàng hay chưa
            IWebElement check9 = driver.FindElement(By.XPath("//h2[contains(text(), 'Chi tiết đơn hàng')]"));
            Assert.That(check9, Is.Not.Null);
            Thread.Sleep(750);

            // 25. Kiểm tra xem đơn hàng đã xuất hiện chưa
            for (int i = 2; i < 10; i++)
            {
                IWebElement check10 = driver.FindElement(By.XPath("/html/body/center/table/tbody/tr[" + i + "]"));
                Assert.That(check10, Is.Not.Null);
                break;
            }
        }
        [Test]
        public void KhongNhapDiaChi()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Click vào nút Đăng nhập
            driver.FindElement(By.CssSelector("a.nav-link.py-3.px-0.px-lg-3.rounded[href='/User/Dangnhap']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 6. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);


            // 8. Bấm vào 1 mặt hàng bất kì
            driver.FindElement(By.CssSelector("a[href='/sanpham/xemchitiet?MaSP=1']")).Click();
            Thread.Sleep(750);

            // 9. Kiểm tra xem trang chi tiết sản phẩm đã load chưa
            IWebElement check4 = driver.FindElement(By.CssSelector("h1.display-5.fw-bolder"));
            Assert.That(check4, Is.Not.Null);
            Thread.Sleep(750);

            Assert.That(driver.FindElement(By.CssSelector("div.small.mb-1")).Displayed, Is.True, "Tên Loại hàng và nhà cung cấp không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("h1.display-5.fw-bolder")).Displayed, Is.True, "Tên sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("div.fs-5.mb-5")).Displayed, Is.True, "Giá sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.CssSelector("p.lead")).Displayed, Is.True, "Mô tả sản phẩm không tồn tại.");
            Assert.That(driver.FindElement(By.Id("bgnGioHang")).Displayed, Is.True, "Nút thêm vào giỏ hàng không tồn tại.");

            // 10. Click vào "Thêm vào giỏ hàng"
            driver.FindElement(By.Id("bgnGioHang")).Click();
            Thread.Sleep(750);

            // 11. Kiểm tra xem đã thêm vào giỏ hàng thành công chưa
            IWebElement check5 = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.That(check5, Is.Not.Null);
            Thread.Sleep(750);

            // 12. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 13.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            IWebElement check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 14. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 15. Click vào "Đặt hàng"
            driver.FindElement(By.XPath("//input[@type='submit' and @value='Đặt hàng' and contains(@class, 'btn btn-success')]")).Click();
            Thread.Sleep(750);

            // 16. Kiểm tra xem đã chuyển qua trang đặt hàng chưa
            IWebElement check7 = driver.FindElement(By.XPath("//h2[contains(text(), 'Trang thanh toán')]"));
            Assert.That(check7, Is.Not.Null);
            Thread.Sleep(750);

            // 17. Click vào "Đặt hàng ngay"
            driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input")).Click();
            Thread.Sleep(750);

            // 18. Xác nhận rằng thông báo lỗi hiển thị
            try
            {
                IWebElement check8 = driver.FindElement(By.XPath("//h2[contains(text(), 'Trang thanh toán')]"));
                Assert.That(check8, Is.Not.Null);
            }
            catch (NoSuchElementException ex)
            {
                TestContext.WriteLine("ERROR: Could not find the element 'Trang thanh toán'. Exception: " + ex.Message);
                throw; // Ensure test fails
            }
            catch (Exception ex)
            {
                TestContext.WriteLine("ERROR: Unexpected exception occurred. " + ex.Message);
                throw;
            }
            finally
            {
                Thread.Sleep(750);
            }

        }

        [Test]
        public void ChonDanhMucDatHang()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Click vào nút Đăng nhập
            driver.FindElement(By.CssSelector("a.nav-link.py-3.px-0.px-lg-3.rounded[href='/User/Dangnhap']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 6. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);

            // 8. Bấm vào danh mục sản phẩm
            driver.FindElement(By.Id("navbarDropdown")).Click();
            IWebElement itemdrop = driver.FindElement(By.XPath("//*[@id=\"navbarSupportedContent\"]/ul/li[3]/ul/li[6]"));
            itemdrop.Click();
            Thread.Sleep(750);

            // 9. Kiểm tra đã chuyển qua trang danh mục sản phẩm chưa
            IWebElement check4 = driver.FindElement(By.XPath("//h3[contains(text(), 'Danh mục sản phẩm')]"));
            Assert.That(check4, Is.Not.Null);

            // 10. Click vào sản phẩm
            driver.FindElement(By.Id("bgnGioHang")).Click();


            // 11. Kiểm tra xem đã thêm vào giỏ hàng thành công chưa
            IWebElement check5 = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.That(check5, Is.Not.Null);
            Thread.Sleep(750);

            // 12. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 13.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            IWebElement check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 14. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 15. Click vào "Đặt hàng"
            driver.FindElement(By.XPath("//input[@type='submit' and @value='Đặt hàng' and contains(@class, 'btn btn-success')]")).Click();
            Thread.Sleep(750);

            // 16. Kiểm tra xem đã chuyển qua trang đặt hàng chưa
            IWebElement check7 = driver.FindElement(By.XPath("//h2[contains(text(), 'Trang thanh toán')]"));
            Assert.That(check7, Is.Not.Null);
            Thread.Sleep(750);

            // 17. Điền địa chỉ đặt hàng
            driver.FindElement(By.Id("DiaChiNhanHang")).SendKeys("123 Đường ABC, Quận XYZ, TP.HCM");
            Thread.Sleep(750);

            // 18. Click vào "Đặt hàng ngay"
                driver.FindElement(By.XPath("/html/body/center/form/div/div[7]/div/input")).Click();
            Thread.Sleep(750);

            // 19. Kiểm tra xem đã chuyển qua trang danh sách đơn hàng hay chưa
            IWebElement check8 = driver.FindElement(By.XPath("//h2[contains(text(), 'Danh sách đơn hàng')]"));
            Assert.That(check8, Is.Not.Null);
            Thread.Sleep(750);

            // 20. Bấm vào nút chi tiết
            driver.FindElement(By.CssSelector("body > center > table > tbody > tr:nth-child(2) > td:nth-child(7) > button")).Click();
            Thread.Sleep(750);

            // 21. Kiểm tra xem đã chuyển qua trang chi tiết đơn hàng hay chưa
            IWebElement check9 = driver.FindElement(By.XPath("//h2[contains(text(), 'Chi tiết đơn hàng')]"));
            Assert.That(check9, Is.Not.Null);
            Thread.Sleep(750);

            // 21. Kiểm tra xem đơn hàng đã xuất hiện chưa
            for (int i = 2; i < 10; i++)
            {
                IWebElement check10 = driver.FindElement(By.XPath("/html/body/center/table/tbody/tr[" + i + "]"));
                Assert.That(check10, Is.Not.Null);
                break;
            }
        }
        [Test]
        public void ThemXoaSua()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Click vào nút Đăng nhập
            driver.FindElement(By.CssSelector("a.nav-link.py-3.px-0.px-lg-3.rounded[href='/User/Dangnhap']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 6. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);

            // 8. Chọn mặt hàng thứ 2 (thử nghiệm)
            driver.FindElement(By.CssSelector("a[href='/sanpham/xemchitiet?MaSP=2']")).Click();
            driver.FindElement(By.Id("bgnGioHang")).Click();
            Thread.Sleep(750);

            // 9. Kiểm tra mặt hàng
            IWebElement check4 = driver.FindElement(By.CssSelector("span.badge.bg-dark.text-white.ms-1.rounded-pill"));
            Assert.That(check4, Is.Not.Null);
            Thread.Sleep(750);

            // 10. Click vào "Giỏ hàng"
            driver.FindElement(By.CssSelector("a[href='/GioHang/GioHang']")).Click();
            Thread.Sleep(750);

            // 13.Kiểm tra xem đã chuyển qua trang giỏ hàng chưa
            IWebElement check6 = driver.FindElement(By.XPath("/html/body/center/h2"));
            Assert.That(check6, Is.Not.Null);
            Thread.Sleep(750);

            // 14. Kiểm tra xem hàng đã xuất hiện trên giỏ hàng chưa
            IWebElement cartItem = driver.FindElement(By.CssSelector("tr.font-italic"));
            Assert.That(cartItem, Is.Not.Null);
            Thread.Sleep(750);

            // 15. Click vào chỉnh sửa giỏ hàng
            driver.FindElement(By.CssSelector("a[href='/GioHang/SuaGioHang']")).Click();
            Thread.Sleep(750);

            // 16. Kiểm tra đã chuyển qua trang chỉnh sửa giỏ hàng chưa
            IWebElement check7 = driver.FindElement(By.XPath("//h2[contains(text(), 'Chỉnh sửa giỏ hàng')]"));
            Assert.That(check7, Is.Not.Null);
            Thread.Sleep(750);

            // 17. Sửa giỏ hàng
            driver.FindElement(By.Id("txtSoLuong")).Clear();
            driver.FindElement(By.Id("txtSoLuong")).SendKeys("2");
            Thread.Sleep(750);

            // 18. Bấm cập nhật
            IWebElement button = driver.FindElement(By.XPath("//input[@value='Cập nhật']"));
            button.Click();
            Thread.Sleep(750);

            // 19. Kiểm tra đã cập nhật thành công chưa
            IWebElement check8 = driver.FindElement(By.XPath("//td[contains(text(), '2')]"));
            Assert.That(check8, Is.Not.Null);
            TestContext.WriteLine("Đã kiểm tra thành công thay đổi");
            Thread.Sleep(750);

            // 20. Xoá giỏ hàng
            driver.FindElement(By.CssSelector("a[href='/GioHang/SuaGioHang']")).Click();
            Thread.Sleep(750);
            IWebElement delete = driver.FindElement(By.XPath("//a[@href='/GioHang/XoaGioHang?iMaSP=2']"));
            delete.Click();
            Thread.Sleep(750);
        }

        [Test]
        public void ChinhSuaTaiKhoan()
        {
            // 3. Kiểm tra trang chủ đã load chưa
            IWebElement check1 = driver.FindElement(By.CssSelector("a.navbar-brand[href='/']"));
            Assert.That(check1, Is.Not.Null);
            Thread.Sleep(750);

            // 4. Click vào nút Đăng nhập
            driver.FindElement(By.CssSelector("a.nav-link.py-3.px-0.px-lg-3.rounded[href='/User/Dangnhap']")).Click();
            Thread.Sleep(750);

            // 5. Kiểm tra trang đăng nhập đã load chưa
            IWebElement check2 = driver.FindElement(By.CssSelector("h3.text-center.font-weight-light.my-4"));
            Assert.That(check2, Is.Not.Null);
            Thread.Sleep(750);

            // 6. Điền thông tin đăng nhập và bấm đăng nhập
            driver.FindElement(By.Name("userMail")).SendKeys("An0409@gmail.com");
            Thread.Sleep(750);
            driver.FindElement(By.Name("password")).SendKeys("123456");
            Thread.Sleep(750);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Đăng nhập'].btn.btn-primary")).Click();
            Thread.Sleep(750);

            // 7. Kiểm tra tài khoản đã được đăng nhập chưa
            /*IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/Profile/26']"));
            Assert.That(check3.Text, Is.EqualTo("Xin chào : An0409@gmail.com"));
            Thread.Sleep(750);*/

            // Trường hợp nếu tài khoản không có trong dữ liệu sẵn
            IWebElement check3 = driver.FindElement(By.CssSelector("a[href='/User/DangXuat']"));
            Assert.That(check3, Is.Not.Null);

            // 8. Bấm vào tài khoản của bản thân
            driver.FindElement(By.XPath("//*[@id=\"navbarSupportedContent\"]/form/ul/li/a[1]")).Click();
            Thread.Sleep(750);

            // 9. Kiểm tra đã chuyển qua trang thông tin cá nhân chưa
            IWebElement check4 = driver.FindElement(By.XPath("//h2[contains(text(), 'Thông tin cá nhân khách hàng')]"));
            Assert.That(check4, Is.Not.Null);
            Thread.Sleep(750);

            // 10. Bấm chỉnh sửa hồ sơ
            driver.FindElement(By.XPath("//a[contains(text(), 'Chỉnh sửa hồ sơ')]")).Click();
            Thread.Sleep(750);

            // 11. Điều chỉnh hồ sơ theo test case
            string newFullName = "Nguyen Van A";
            string newEmail = "An0409@gmail.com";
            string newPhone = "0123456789";
            string newPassword = "123456";
            string newAddress = "456 Đường DEF, Quận UVW, TP.HCM";

            driver.FindElement(By.Id("HoTen")).Clear();
            driver.FindElement(By.Id("HoTen")).SendKeys(newFullName);
            driver.FindElement(By.Id("Email")).Clear();
            driver.FindElement(By.Id("Email")).SendKeys(newEmail);
            driver.FindElement(By.Id("Dienthoai")).Clear();
            driver.FindElement(By.Id("Dienthoai")).SendKeys(newPhone);
            driver.FindElement(By.Id("Matkhau")).Clear();
            driver.FindElement(By.Id("Matkhau")).SendKeys(newPassword);
            driver.FindElement(By.Id("Diachi")).Clear();
            driver.FindElement(By.Id("Diachi")).SendKeys(newAddress);

            // 12. Bấm lưu thay đổi
            driver.FindElement(By.CssSelector("input[type='submit'][value='Lưu thông tin']")).Click();
            Thread.Sleep(750);

            // 13. Kiểm tra xem thay đổi đã được lưu chưa
            IWebElement check5 = driver.FindElement(By.XPath("//h2[contains(text(), 'Thông tin cá nhân khách hàng')]"));
            Assert.That(check5, Is.Not.Null);

            // Assuming the table row is the one containing the customer information
            IWebElement customerRow = driver.FindElement(By.XPath("//tr[@class='font-italic']"));

            // Get the text from each cell in the row
            Assert.That(customerRow.FindElements(By.TagName("td"))[0].Text.Trim(), Is.EqualTo(newFullName));
            Assert.That(customerRow.FindElements(By.TagName("td"))[1].FindElement(By.TagName("a")).Text.Trim(), Is.EqualTo(newEmail));
            Assert.That(customerRow.FindElements(By.TagName("td"))[2].Text.Trim(), Is.EqualTo(newPhone));
            Assert.That(customerRow.FindElements(By.TagName("td"))[4].Text.Trim(), Is.EqualTo(newAddress));
            Thread.Sleep(750);
        }
    }
}