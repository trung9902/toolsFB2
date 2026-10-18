using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

public static class ProfileInfoHub
{
    private static void Sleep(double seconds)
    {
        try { Thread.Sleep((int)(seconds * 1000)); } catch { }
    }

    private static void DismissPopups(Chrome chrome)
    {
        try { chrome?.DismissFacebookPopups(); } catch { }
    }

    private static IWebElement FindFirst(ChromeDriver driver, params string[] xpaths)
    {
        if (driver == null) return null;
        foreach (var xpath in xpaths)
        {
            try
            {
                var elements = driver.FindElements(By.XPath(xpath));
                foreach (var el in elements)
                {
                    if (el.Displayed && el.Enabled) return el;
                }
            }
            catch { }
        }
        return null;
    }

    private static bool ClickJs(ChromeDriver driver, IWebElement element)
    {
        if (driver == null || element == null) return false;
        try
        {
            driver.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
            Sleep(0.3);
            driver.ExecuteScript("arguments[0].click();", element);
            return true;
        }
        catch
        {
            try
            {
                element.Click();
                return true;
            }
            catch { return false; }
        }
    }

    private static bool SetInputText(ChromeDriver driver, IWebElement input, string text)
    {
        if (driver == null || input == null) return false;
        try
        {
            driver.ExecuteScript(@"
                arguments[0].focus();
                arguments[0].value = '';
                var isTextArea = arguments[0] instanceof HTMLTextAreaElement || (arguments[0].tagName && arguments[0].tagName.toUpperCase() === 'TEXTAREA');
                var proto = isTextArea ? window.HTMLTextAreaElement.prototype : window.HTMLInputElement.prototype;
                var setter = Object.getOwnPropertyDescriptor(proto, 'value')?.set;
                if (setter) {
                    setter.call(arguments[0], arguments[1]);
                } else {
                    arguments[0].value = arguments[1];
                }
                arguments[0].dispatchEvent(new Event('input', { bubbles: true }));
                arguments[0].dispatchEvent(new Event('change', { bubbles: true }));
            ", input, text ?? "");
            Sleep(0.5);
            return true;
        }
        catch
        {
            try
            {
                input.Clear();
                input.SendKeys(text ?? "");
                return true;
            }
            catch { return false; }
        }
    }

    private static bool HandlePasswordReauth(Chrome chrome, string password = "")
    {
        try
        {
            var driver = chrome?.ChromeDriver_0;
            if (driver == null) return false;
            string pass = !string.IsNullOrEmpty(password) ? password : chrome.C234EEAA;
            if (string.IsNullOrEmpty(pass)) return false;

            var pwdInputs = driver.FindElements(By.CssSelector("input[type='password']"));
            foreach (var input in pwdInputs)
            {
                if (input.Displayed && input.Enabled)
                {
                    SetInputText(driver, input, pass);
                    Sleep(0.5);
                    var submitBtn = FindFirst(driver,
                        "//div[@role='button'][.//*[contains(text(), 'Tiếp tục') or contains(text(), 'Continue') or contains(text(), 'Xác nhận') or contains(text(), 'Confirm') or contains(text(), 'Gửi') or contains(text(), 'Submit')]]",
                        "//button[@type='submit']");
                    if (submitBtn != null)
                    {
                        ClickJs(driver, submitBtn);
                        Sleep(2.5);
                        return true;
                    }
                }
            }
        }
        catch { }
        return false;
    }

    #region 1. Update Bio
    public static bool UpdateBio(Chrome chrome, string bio)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        if (string.IsNullOrEmpty(bio)) return true; // Cấu hình không có bio -> bỏ qua an toàn, không kẹt
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me");
            Sleep(2.5);
            DismissPopups(chrome);

            // 1. Kiểm tra xem textarea đã mở sẵn chưa, nếu chưa thì tìm và bấm Edit bio / Add bio
            for (int r = 0; r < 4; r++)
            {
                object openRes = chrome.method_14(@"
                    (() => {
                        var ta = document.querySelector('textarea');
                        if (ta && ta.offsetParent !== null) return 'already_open';

                        var buttons = Array.from(document.querySelectorAll('div[role=""button""], button, span'));
                        for (var b of buttons) {
                            var t = (b.innerText || b.getAttribute('aria-label') || '').trim().toLowerCase();
                            if (t === 'edit bio' || t === 'add bio' || 
                                t === 'chỉnh sửa tiểu sử' || t === 'thêm tiểu sử' || 
                                t === 'thêm phần giới thiệu' || t === 'chỉnh sửa phần giới thiệu' ||
                                t.includes('edit bio') || t.includes('add bio') || 
                                t.includes('chỉnh sửa tiểu sử') || t.includes('thêm tiểu sử')) {
                                var clickable = b.closest('div[role=""button""]') || b.closest('button') || b;
                                clickable.scrollIntoView({block: 'center'});
                                clickable.click();
                                return 'clicked';
                            }
                        }
                        return 'not_found';
                    })()
                ");

                if (openRes != null && (openRes.ToString() == "clicked" || openRes.ToString() == "already_open"))
                {
                    Sleep(1.5);
                    break;
                }
                Sleep(1.0);
            }

            // 2. Điền text vào textarea bằng JS
            string cleanBio = bio.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n");
            chrome.method_14(@"
                (() => {
                    var ta = document.querySelector('textarea');
                    if (!ta) return 'no_textarea';
                    ta.focus();
                    ta.scrollIntoView({block: 'center'});
                    var setter = Object.getOwnPropertyDescriptor(window.HTMLTextAreaElement.prototype, 'value')?.set;
                    if (setter) {
                        setter.call(ta, '" + cleanBio + @"');
                    } else {
                        ta.value = '" + cleanBio + @"';
                    }
                    ta.dispatchEvent(new Event('input', { bubbles: true }));
                    ta.dispatchEvent(new Event('change', { bubbles: true }));
                    return 'filled';
                })()
            ");

            // Fallback điền bằng Selenium
            var textarea = FindFirst(driver, "//textarea");
            if (textarea != null)
            {
                try
                {
                    textarea.Click();
                    textarea.SendKeys(Keys.Control + "a");
                    textarea.SendKeys(Keys.Backspace);
                    textarea.SendKeys(bio);
                }
                catch { }
            }
            Sleep(1.0);

            // 3. Bấm nút Save / Lưu
            bool saved = false;
            for (int wait = 0; wait < 8; wait++)
            {
                object clickSave = chrome.method_14(@"
                    (() => {
                        var ta = document.querySelector('textarea');
                        var container = ta ? (ta.closest('form') || ta.parentElement.parentElement.parentElement) : document;
                        var btns = Array.from((container || document).querySelectorAll('div[role=""button""], button'));
                        for (var b of btns) {
                            var t = (b.innerText || b.getAttribute('aria-label') || '').trim().toLowerCase();
                            if (t === 'save' || t === 'lưu' || t === 'lưu thay đổi' || t === 'save changes') {
                                if (b.getAttribute('aria-disabled') === 'true' || b.disabled) {
                                    return 'disabled';
                                }
                                b.scrollIntoView({block: 'center'});
                                b.click();
                                return 'clicked';
                            }
                        }
                        var allBtns = Array.from(document.querySelectorAll('div[role=""button""], button'));
                        for (var b of allBtns) {
                            var t = (b.innerText || b.getAttribute('aria-label') || '').trim().toLowerCase();
                            if (t === 'save' || t === 'lưu') {
                                if (b.getAttribute('aria-disabled') !== 'true' && !b.disabled) {
                                    b.scrollIntoView({block: 'center'});
                                    b.click();
                                    return 'clicked';
                                }
                            }
                        }
                        return 'not_found';
                    })()
                ");

                if (clickSave != null && clickSave.ToString() == "clicked")
                {
                    saved = true;
                    Sleep(2.0);
                    break;
                }
                Sleep(1.0);
            }

            if (!saved)
            {
                var btnSave = FindFirst(driver,
                    "//div[@role='button'][.//*[text()='Save' or text()='Lưu']]",
                    "//button[.//*[text()='Save' or text()='Lưu']]",
                    "//*[@aria-label='Save' or @aria-label='Lưu']");
                if (btnSave != null)
                {
                    ClickJs(driver, btnSave);
                    Sleep(2.0);
                    saved = true;
                }
            }

            // Chờ xác nhận textarea đóng
            for (int w = 0; w < 5; w++)
            {
                object taCheck = chrome.method_14("return document.querySelector('textarea') !== null ? 'yes' : 'no'");
                if (taCheck != null && taCheck.ToString() == "no")
                {
                    return true;
                }
                Sleep(1.0);
            }

            return saved;
        }
        catch { }
        return false;
    }
    #endregion

    #region 2. Update Work
    public static bool UpdateWork(Chrome chrome, string workName, int ifHaveAction)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_work_and_education");
            Sleep(2.5);
            DismissPopups(chrome);

            // Nếu đã có thông tin: 1 = Không thêm nữa, 2 = Xóa thông tin cũ
            bool hasWork = driver.FindElements(By.XPath("//*[contains(text(), 'Works at ') or contains(text(), 'Làm việc tại ') or contains(text(), 'Từng làm việc tại')]")).Any(e => e.Displayed);

            if (hasWork && ifHaveAction == 1)
            {
                return true; // Bỏ qua nếu đã có
            }

            if (hasWork && ifHaveAction == 2)
            {
                // Xóa công việc cũ
                DeleteWorkOrEduItem(driver, "Works at", "Làm việc tại", "Delete workplace", "Xóa nơi làm việc");
            }

            if (string.IsNullOrEmpty(workName)) return true;

            // Bấm nút "Add a workplace" / "Thêm nơi làm việc"
            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add a workplace') or contains(text(), 'Thêm nơi làm việc') or contains(text(), 'Thêm công việc')]]",
                "//*[text()='Add a workplace' or text()='Thêm nơi làm việc']");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);
            }

            // Nhập tên công ty
            var input = FindFirst(driver,
                "//input[contains(@aria-label, 'Company') or contains(@aria-label, 'Công ty')]",
                "//input[contains(@placeholder, 'What company') or contains(@placeholder, 'Công ty')]",
                "//div[@role='dialog']//input[@type='text']");

            if (input == null) return false;

            SetInputText(driver, input, workName);
            Sleep(1.5);

            // Chọn gợi ý đầu tiên nếu có listbox
            SelectFirstAutocompleteOption(driver);

            // Bấm Lưu
            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 3. Update High School
    public static bool UpdateHighSchool(Chrome chrome, string schoolName, int ifHaveAction)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_work_and_education");
            Sleep(2.5);
            DismissPopups(chrome);

            bool hasSchool = driver.FindElements(By.XPath("//*[contains(text(), 'Went to ') or contains(text(), 'Từng học tại ') or contains(text(), 'Học tại ')]")).Any(e => e.Displayed);

            if (hasSchool && ifHaveAction == 1) return true;
            if (hasSchool && ifHaveAction == 2)
            {
                DeleteWorkOrEduItem(driver, "Went to", "Từng học tại", "Delete school", "Xóa trường học");
            }

            if (string.IsNullOrEmpty(schoolName)) return true;

            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add high school') or contains(text(), 'Thêm trường trung học')]]",
                "//*[text()='Add high school' or text()='Thêm trường trung học']");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);
            }

            var input = FindFirst(driver,
                "//input[contains(@aria-label, 'School') or contains(@aria-label, 'Trường học')]",
                "//div[@role='dialog']//input[@type='text']");

            if (input == null) return false;

            SetInputText(driver, input, schoolName);
            Sleep(1.5);

            SelectFirstAutocompleteOption(driver);
            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 4. Update College
    public static bool UpdateCollege(Chrome chrome, string collegeName, int ifHaveAction)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_work_and_education");
            Sleep(2.5);
            DismissPopups(chrome);

            bool hasCollege = driver.FindElements(By.XPath("//*[contains(text(), 'Studied at ') or contains(text(), 'Học đại học tại ') or contains(text(), 'Đã học tại ')]")).Any(e => e.Displayed);

            if (hasCollege && ifHaveAction == 1) return true;
            if (hasCollege && ifHaveAction == 2)
            {
                DeleteWorkOrEduItem(driver, "Studied at", "Học đại học tại", "Delete school", "Xóa trường học");
            }

            if (string.IsNullOrEmpty(collegeName)) return true;

            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add college') or contains(text(), 'Thêm trường đại học') or contains(text(), 'Thêm trường cao đẳng')]]",
                "//*[text()='Add college' or text()='Thêm trường đại học']");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);
            }

            var input = FindFirst(driver,
                "//input[contains(@aria-label, 'School') or contains(@aria-label, 'Trường học')]",
                "//div[@role='dialog']//input[@type='text']");

            if (input == null) return false;

            SetInputText(driver, input, collegeName);
            Sleep(1.5);

            SelectFirstAutocompleteOption(driver);
            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 5. Update Current City
    public static bool UpdateCurrentCity(Chrome chrome, string cityName)
    {
        if (chrome?.ChromeDriver_0 == null || string.IsNullOrEmpty(cityName)) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_places");
            Sleep(2.5);
            DismissPopups(chrome);

            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add current city') or contains(text(), 'Thêm thành phố hiện tại') or contains(text(), 'Thêm nơi ở hiện tại')]]",
                "//div[@aria-label='Options' or @aria-label='Tùy chọn'][ancestor::*[contains(., 'Current city') or contains(., 'Thành phố hiện tại')]]");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);

                var editOption = FindFirst(driver, "//div[@role='menuitem'][.//*[contains(text(), 'Edit current city') or contains(text(), 'Chỉnh sửa')]]");
                if (editOption != null)
                {
                    ClickJs(driver, editOption);
                    Sleep(1.5);
                }
            }

            var input = FindFirst(driver,
                "//input[contains(@aria-label, 'Current city') or contains(@aria-label, 'Thành phố hiện tại') or contains(@aria-label, 'City')]",
                "//div[@role='dialog']//input[@type='text']");

            if (input == null) return false;

            SetInputText(driver, input, cityName);
            Sleep(1.5);

            SelectFirstAutocompleteOption(driver);
            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 6. Update Hometown
    public static bool UpdateHometown(Chrome chrome, string hometownName)
    {
        if (chrome?.ChromeDriver_0 == null || string.IsNullOrEmpty(hometownName)) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_places");
            Sleep(2.5);
            DismissPopups(chrome);

            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add hometown') or contains(text(), 'Thêm quê quán')]]",
                "//div[@aria-label='Options' or @aria-label='Tùy chọn'][ancestor::*[contains(., 'Hometown') or contains(., 'Quê quán')]]");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);

                var editOption = FindFirst(driver, "//div[@role='menuitem'][.//*[contains(text(), 'Edit hometown') or contains(text(), 'Chỉnh sửa quê quán')]]");
                if (editOption != null)
                {
                    ClickJs(driver, editOption);
                    Sleep(1.5);
                }
            }

            var input = FindFirst(driver,
                "//input[contains(@aria-label, 'Hometown') or contains(@aria-label, 'Quê quán')]",
                "//div[@role='dialog']//input[@type='text']");

            if (input == null) return false;

            SetInputText(driver, input, hometownName);
            Sleep(1.5);

            SelectFirstAutocompleteOption(driver);
            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 7. Update Relationship
    public static bool UpdateRelationship(Chrome chrome, string relCode)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        var map = new Dictionary<string, (string en, string vi)>
        {
            { "1", ("Single", "Độc thân") },
            { "2", ("In a relationship", "Hẹn hò") },
            { "3", ("In an open relationship", "Có mối quan hệ mở") },
            { "4", ("Married", "Đã kết hôn") },
            { "5", ("Engaged", "Đã đính hôn") },
            { "6", ("It's complicated", "Mối quan hệ phức tạp") },
            { "7", ("Widowed", "Góa") },
            { "8", ("Separated", "Ly thân") },
            { "9", ("Divorced", "Đã ly hôn") },
            { "10", ("In a civil union", "Đăng ký chung sống") },
            { "11", ("In a domestic partnership", "Chung sống như vợ chồng") }
        };

        if (string.IsNullOrEmpty(relCode) || relCode == "-1")
        {
            var keys = map.Keys.ToList();
            relCode = keys[new Random().Next(keys.Count)];
        }

        if (!map.ContainsKey(relCode)) relCode = "1";
        var pair = map[relCode];

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_family_and_relationships");
            Sleep(2.5);
            DismissPopups(chrome);

            var btnAdd = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add a relationship status') or contains(text(), 'Thêm tình trạng quan hệ')]]",
                "//div[contains(@aria-label, 'Edit relationship') or contains(@aria-label, 'Chỉnh sửa tình trạng quan hệ')]",
                "//div[@aria-label='Options' or @aria-label='Tùy chọn'][ancestor::*[contains(., 'Relationship') or contains(., 'Tình trạng quan hệ')]]");

            if (btnAdd != null)
            {
                ClickJs(driver, btnAdd);
                Sleep(1.5);
            }

            // Click mở combobox
            var combo = FindFirst(driver,
                "//div[@role='combobox' or @aria-haspopup='listbox']",
                "//div[@role='dialog']//div[@role='combobox']");

            if (combo != null)
            {
                ClickJs(driver, combo);
                Sleep(1.0);

                var option = FindFirst(driver,
                    $"//div[@role='option'][.//*[contains(text(), '{pair.en}') or contains(text(), '{pair.vi}')]]",
                    $"//*[text()='{pair.en}' or text()='{pair.vi}']");

                if (option != null)
                {
                    ClickJs(driver, option);
                    Sleep(1.0);
                }
            }

            return ClickSaveButton(driver);
        }
        catch { }
        return false;
    }
    #endregion

    #region 8. Update Gender
    public static bool UpdateGender(Chrome chrome, string genderCode)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        string targetEn = (genderCode == "2") ? "Male" : "Female";
        string targetVi = (genderCode == "2") ? "Nam" : "Nữ";

        if (genderCode == "-1" || string.IsNullOrEmpty(genderCode))
        {
            if (new Random().Next(2) == 0) { targetEn = "Male"; targetVi = "Nam"; }
            else { targetEn = "Female"; targetVi = "Nữ"; }
        }

        try
        {
            chrome.method_12("https://www.facebook.com/me/about_contact_and_basic_info");
            Sleep(2.5);
            DismissPopups(chrome);

            var btnEdit = FindFirst(driver,
                "//div[@role='button'][.//*[contains(text(), 'Edit') or contains(text(), 'Chỉnh sửa')] and ancestor::*[contains(., 'Gender') or contains(., 'Giới tính')]]",
                "//div[contains(@aria-label, 'Edit gender') or contains(@aria-label, 'Chỉnh sửa giới tính') or contains(@aria-label, 'Add your gender') or contains(@aria-label, 'Thêm giới tính')]",
                "//span[contains(text(), 'Add your gender') or contains(text(), 'Thêm giới tính')]");

            if (btnEdit != null)
            {
                ClickJs(driver, btnEdit);
                Sleep(1.5);

                var combo = FindFirst(driver, "//div[@role='combobox' or @aria-haspopup='listbox']");
                if (combo != null)
                {
                    ClickJs(driver, combo);
                    Sleep(1.0);
                }

                var genderOption = FindFirst(driver,
                    $"//div[@role='option'][.//*[contains(text(), '{targetEn}') or contains(text(), '{targetVi}')]]",
                    $"//label[.//*[contains(text(), '{targetEn}') or contains(text(), '{targetVi}')]]",
                    $"//input[@type='radio'][ancestor::*[contains(., '{targetEn}') or contains(., '{targetVi}')]]");

                if (genderOption != null)
                {
                    ClickJs(driver, genderOption);
                    Sleep(1.0);
                }

                return ClickSaveButton(driver);
            }
        }
        catch { }
        return false;
    }
    #endregion

    #region 9. Update Birthday (Accounts Center + Reauth Protection)
    public static bool UpdateBirthday(Chrome chrome, string day, string month, string year)
    {
        if (chrome?.ChromeDriver_0 == null) return false;
        var driver = chrome.ChromeDriver_0;

        var monthMap = new Dictionary<string, string>
        {
            { "1", "January" }, { "2", "February" }, { "3", "March" }, { "4", "April" },
            { "5", "May" }, { "6", "June" }, { "7", "July" }, { "8", "August" },
            { "9", "September" }, { "10", "October" }, { "11", "November" }, { "12", "December" }
        };

        day = (day ?? "").Trim();
        month = (month ?? "").Trim();
        year = (year ?? "").Trim();

        string monthName = monthMap.ContainsKey(month) ? monthMap[month] : "January";

        try
        {
            chrome.method_12("https://accountscenter.facebook.com/personal_info/birthday/?locale=en_US");
            Sleep(3.0);
            DismissPopups(chrome);

            // Kiểm tra và xử lý popup đòi lại mật khẩu
            HandlePasswordReauth(chrome);

            // Tìm nút Edit
            var btnEdit = FindFirst(driver,
                "//div[@role='button'][.//*[text()='Edit' or text()='Chỉnh sửa']]",
                "//*[@role='button'][.//*[contains(text(), 'Birthday') or contains(text(), 'Ngày sinh')]]");

            if (btnEdit != null)
            {
                ClickJs(driver, btnEdit);
                Sleep(2.0);
                HandlePasswordReauth(chrome);
            }

            // Chọn Month
            var comboMonth = FindFirst(driver, "//div[@role='combobox'][.//*[contains(text(), 'Month') or contains(text(), 'Tháng')]]");
            if (comboMonth != null)
            {
                ClickJs(driver, comboMonth);
                Sleep(1.0);
                var optMonth = FindFirst(driver, $"//div[@role='option'][.//*[contains(text(), '{monthName}') or contains(text(), 'Tháng {month}')]]");
                if (optMonth != null) ClickJs(driver, optMonth);
                Sleep(0.5);
            }

            // Chọn Day
            var comboDay = FindFirst(driver, "//div[@role='combobox'][.//*[contains(text(), 'Day') or contains(text(), 'Ngày')]]");
            if (comboDay != null)
            {
                ClickJs(driver, comboDay);
                Sleep(1.0);
                var optDay = FindFirst(driver, $"//div[@role='option'][.//*[text()='{day}']]");
                if (optDay != null) ClickJs(driver, optDay);
                Sleep(0.5);
            }

            // Chọn Year
            var comboYear = FindFirst(driver, "//div[@role='combobox'][.//*[contains(text(), 'Year') or contains(text(), 'Năm')]]");
            if (comboYear != null)
            {
                ClickJs(driver, comboYear);
                Sleep(1.0);
                var optYear = FindFirst(driver, $"//div[@role='option'][.//*[text()='{year}']]");
                if (optYear != null) ClickJs(driver, optYear);
                Sleep(0.5);
            }

            // Bấm Save
            var btnSave = FindFirst(driver,
                "//div[@role='button'][.//*[text()='Save' or text()='Lưu']]",
                "//button[contains(text(), 'Save') or contains(text(), 'Lưu')]");

            if (btnSave != null)
            {
                ClickJs(driver, btnSave);
                Sleep(2.0);

                // Xác nhận Confirm modal
                var btnConfirm = FindFirst(driver,
                    "//div[@role='dialog']//div[@role='button'][.//*[text()='Confirm' or text()='Xác nhận']]",
                    "//div[@role='button'][.//*[text()='Confirm' or text()='Xác nhận']]");

                if (btnConfirm != null)
                {
                    ClickJs(driver, btnConfirm);
                    Sleep(2.5);
                }

                HandlePasswordReauth(chrome);
                return true;
            }
        }
        catch { }
        return false;
    }
    #endregion

    #region 10. Update Nickname (Profile Nickname + Username Fallback)
    public static bool UpdateNickname(Chrome chrome, string nickname)
    {
        if (chrome?.ChromeDriver_0 == null || string.IsNullOrEmpty(nickname)) return false;
        var driver = chrome.ChromeDriver_0;

        try
        {
            // 1. Ưu tiên đặt Biệt danh hiển thị trên trang cá nhân (Other names / Nickname)
            chrome.method_12("https://www.facebook.com/me/about_details");
            Sleep(2.5);
            DismissPopups(chrome);

            var btnAddNick = FindFirst(driver,
                "//div[@role='button' or @role='link'][.//*[contains(text(), 'Add a nickname') or contains(text(), 'Thêm biệt danh') or contains(text(), 'Thêm tên thường gọi')]]",
                "//*[contains(text(), 'Add a nickname') or contains(text(), 'Thêm biệt danh')]");

            if (btnAddNick != null)
            {
                ClickJs(driver, btnAddNick);
                Sleep(1.5);

                var input = FindFirst(driver,
                    "//input[contains(@aria-label, 'Name') or contains(@aria-label, 'Tên')]",
                    "//input[contains(@placeholder, 'What is your nickname') or contains(@placeholder, 'Biệt danh')]",
                    "//div[@role='dialog']//input[@type='text']");

                if (input != null)
                {
                    SetInputText(driver, input, nickname);
                    Sleep(1.0);

                    // Tích checkbox hiển thị đầu trang cá nhân nếu có
                    var ckbShow = FindFirst(driver, "//input[@type='checkbox']");
                    if (ckbShow != null && !ckbShow.Selected)
                    {
                        ClickJs(driver, ckbShow);
                        Sleep(0.5);
                    }

                    return ClickSaveButton(driver);
                }
            }

            // 2. Fallback: Nếu không đặt được ở profile, đặt Username qua Accounts Center
            string uid = chrome.FB94939A();
            if (!string.IsNullOrEmpty(uid))
            {
                chrome.method_12($"https://accountscenter.facebook.com/profiles/{uid}/username/?entrypoint=fb_account_center&locale=en_US");
                Sleep(2.5);
                HandlePasswordReauth(chrome);

                var userInput = FindFirst(driver, "//input[./following-sibling::*[contains(text(), 'Username')]]", "//input[@name='username' or @type='text']");
                if (userInput != null)
                {
                    SetInputText(driver, userInput, nickname);
                    Sleep(1.5);

                    var btnDone = FindFirst(driver, "//div[@role='button'][.//*[text()='Done' or text()='Xong']]");
                    if (btnDone != null && btnDone.Enabled)
                    {
                        ClickJs(driver, btnDone);
                        Sleep(2.5);
                        HandlePasswordReauth(chrome);
                        return true;
                    }
                }
            }
        }
        catch { }
        return false;
    }
    #endregion

    #region Helper Functions
    private static void SelectFirstAutocompleteOption(ChromeDriver driver)
    {
        try
        {
            var option = FindFirst(driver,
                "//div[@role='listbox']//div[@role='option']",
                "//ul[@role='listbox']//li",
                "//div[@role='listbox']//div[@role='button']",
                "//div[@role='listbox']//div[contains(@class, 'x1i10hfl')]");

            if (option != null)
            {
                ClickJs(driver, option);
                Sleep(1.5);
            }
        }
        catch { }
    }

    private static bool ClickSaveButton(ChromeDriver driver)
    {
        try
        {
            var btnSave = FindFirst(driver,
                "//div[@role='button'][.//*[text()='Save' or text()='Lưu']]",
                "//button[contains(text(), 'Save') or contains(text(), 'Lưu')]",
                "//*[@aria-label='Save' or @aria-label='Lưu']");

            if (btnSave != null)
            {
                ClickJs(driver, btnSave);
                Sleep(2.5);
                return true;
            }
        }
        catch { }
        return false;
    }

    private static void DeleteWorkOrEduItem(ChromeDriver driver, string enAnchor, string viAnchor, string enDelete, string viDelete)
    {
        try
        {
            var menuBtn = FindFirst(driver,
                $"//div[@aria-label='Options' or @aria-label='Tùy chọn'][ancestor::*[contains(., '{enAnchor}') or contains(., '{viAnchor}')]]",
                $"//div[@role='button'][.//*[contains(@class, 'x1i10hfl')] and ancestor::*[contains(., '{enAnchor}') or contains(., '{viAnchor}')]]");

            if (menuBtn != null)
            {
                ClickJs(driver, menuBtn);
                Sleep(1.5);

                var deleteItem = FindFirst(driver,
                    $"//div[@role='menuitem'][.//*[contains(text(), '{enDelete}') or contains(text(), '{viDelete}') or contains(text(), 'Delete') or contains(text(), 'Xóa')]]");

                if (deleteItem != null)
                {
                    ClickJs(driver, deleteItem);
                    Sleep(1.5);

                    var confirmBtn = FindFirst(driver,
                        "//div[@role='dialog']//div[@role='button'][.//*[contains(text(), 'Confirm') or contains(text(), 'Xác nhận') or contains(text(), 'Delete') or contains(text(), 'Xóa')]]");
                    if (confirmBtn != null)
                    {
                        ClickJs(driver, confirmBtn);
                        Sleep(2.0);
                    }
                }
            }
        }
        catch { }
    }
    #endregion

    #region Action 11: UploadAvatar (Meta Comet WWW & mbasic)
    public static bool UploadAvatar(Chrome chrome, string imagePath, bool skipIfHave = false, bool preferMbasic = false, Action<string> log = null)
    {
        if (chrome == null)
        {
            log?.Invoke("Lỗi: Chrome chưa khởi tạo!");
            return false;
        }

        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            log?.Invoke("Lỗi: File ảnh không tồn tại: " + imagePath);
            return false;
        }

        try
        {
            // 1. Nếu ưu tiên mbasic, thử chạy qua mbasic trước
            if (preferMbasic)
            {
                log?.Invoke("Đang tải ảnh qua mbasic...");
                if (UploadAvatarMbasic(chrome, imagePath, log))
                {
                    log?.Invoke("Up avatar mbasic thành công!");
                    return true;
                }
                log?.Invoke("mbasic không khả dụng, chuyển sang Meta Comet WWW...");
            }

            // 2. Tải ảnh qua Meta Comet WWW (facebook.com/me)
            return UploadAvatarWWW(chrome, imagePath, skipIfHave, log);
        }
        catch (Exception ex)
        {
            log?.Invoke("Ngoại lệ Up Avatar: " + ex.Message);
            return false;
        }
    }

    private static bool UploadAvatarWWW(Chrome chrome, string imagePath, bool skipIfHave, Action<string> log)
    {
        log?.Invoke("Mở trang cá nhân...");
        chrome.method_12("https://www.facebook.com/me");
        Sleep(3.5);
        DismissPopups(chrome);

        // 1. Kiểm tra nếu đã có avatar và người dùng chọn bỏ qua
        if (skipIfHave)
        {
            log?.Invoke("Kiểm tra avatar hiện tại...");
            try
            {
                object hasAvt = chrome.method_14(@"
                    (() => {
                        var img = document.querySelector('svg image, div[aria-label*=""đại diện""] img, div[aria-label*=""profile""] img');
                        if (img) {
                            var src = img.getAttribute('xlink:href') || img.getAttribute('href') || img.src || '';
                            if (src && !src.includes('rsrc.php') && !src.includes('silhouette') && (src.includes('scontent') || src.includes('fbcdn.net'))) {
                                return 'yes';
                            }
                        }
                        return 'no';
                    })()
                ");
                if (hasAvt != null && hasAvt.ToString() == "yes")
                {
                    log?.Invoke("Tài khoản đã có avatar, bỏ qua...");
                    return true;
                }
            }
            catch { }
        }

        // 2. Mở popup / menu đổi ảnh đại diện
        log?.Invoke("Mở hộp thoại chọn avatar...");
        object clickCam = chrome.method_14(@"
            (() => {
                var buttons = Array.from(document.querySelectorAll('div[role=""button""], button'));
                for (var b of buttons) {
                    var aria = (b.getAttribute('aria-label') || '').toLowerCase();
                    if (aria.includes('cập nhật ảnh đại diện') || aria.includes('update profile picture') || 
                        aria.includes('chỉnh sửa ảnh đại diện') || aria.includes('edit profile picture') ||
                        aria.includes('hành động với ảnh đại diện') || aria.includes('profile picture actions')) {
                        b.click();
                        return 'clicked_aria';
                    }
                }
                var svgs = document.querySelectorAll('svg');
                for (var s of svgs) {
                    var btn = s.closest('div[role=""button""]');
                    if (btn) {
                        var rect = btn.getBoundingClientRect();
                        if (rect.top > 20 && rect.top < 650 && rect.left > 0 && rect.left < 800) {
                            var text = (btn.getAttribute('aria-label') || '').toLowerCase();
                            if (text.includes('ảnh') || text.includes('photo') || text.includes('picture') || text.includes('avatar')) {
                                btn.click();
                                return 'clicked_svg';
                            }
                        }
                    }
                }
                return 'not_found';
            })()
        ");

        Sleep(2.0);

        // 2b. Nếu mở ra menu (chọn ảnh đại diện / xem ảnh đại diện)
        chrome.method_14(@"
            (() => {
                var items = Array.from(document.querySelectorAll('div[role=""menuitem""], div[role=""button""], span'));
                for (var it of items) {
                    var text = (it.innerText || '').toLowerCase();
                    if (text.includes('chọn ảnh đại diện') || text.includes('choose profile picture') || 
                        text.includes('cập nhật ảnh đại diện') || text.includes('update profile picture') ||
                        text.includes('tải ảnh lên') || text.includes('upload photo')) {
                        var clickable = it.closest('div[role=""menuitem""]') || it.closest('div[role=""button""]') || it;
                        clickable.click();
                        return 'clicked_menu';
                    }
                }
                return 'none';
            })()
        ");
        Sleep(2.0);

        // 3. Hiển thị input[type='file'] để tương tác qua Selenium
        log?.Invoke("Đang tải ảnh lên...");
        chrome.method_14(@"
            (() => {
                var inputs = document.querySelectorAll('input[type=""file""]');
                for (var i = 0; i < inputs.length; i++) {
                    inputs[i].style.display = 'block';
                    inputs[i].style.visibility = 'visible';
                    inputs[i].style.opacity = '1';
                    inputs[i].style.position = 'fixed';
                    inputs[i].style.top = '10px';
                    inputs[i].style.left = '10px';
                    inputs[i].style.width = '120px';
                    inputs[i].style.height = '40px';
                    inputs[i].style.zIndex = '9999999';
                }
            })()
        ");

        // Nếu chưa có file input, thử bấm nút "Tải ảnh lên"
        int fileCount = 0;
        int.TryParse(chrome.method_14("return document.querySelectorAll('input[type=\"file\"]').length")?.ToString(), out fileCount);
        if (fileCount == 0)
        {
            chrome.method_14(@"
                (() => {
                    var btns = Array.from(document.querySelectorAll('div[role=""dialog""] div[role=""button""], div[role=""dialog""] button, div[role=""dialog""] span'));
                    for (var b of btns) {
                        var t = (b.innerText || '').toLowerCase();
                        if (t.includes('tải ảnh lên') || t.includes('upload photo') || t.includes('tải ảnh') || t.includes('upload')) {
                            var clickable = b.closest('div[role=""button""]') || b;
                            clickable.click();
                            return 'clicked';
                        }
                    }
                    return 'none';
                })()
            ");
            Sleep(1.5);
            chrome.method_14(@"
                (() => {
                    var inputs = document.querySelectorAll('input[type=""file""]');
                    for (var i = 0; i < inputs.length; i++) {
                        inputs[i].style.display = 'block';
                        inputs[i].style.visibility = 'visible';
                        inputs[i].style.opacity = '1';
                        inputs[i].style.position = 'fixed';
                        inputs[i].style.top = '10px';
                        inputs[i].style.left = '10px';
                        inputs[i].style.width = '120px';
                        inputs[i].style.height = '40px';
                        inputs[i].style.zIndex = '9999999';
                    }
                })()
            ");
        }

        var driver = chrome.ChromeDriver_0;
        if (driver == null)
        {
            log?.Invoke("Lỗi: Không tìm thấy ChromeDriver!");
            return false;
        }

        var fileInputs = driver.FindElements(By.CssSelector("div[role='dialog'] input[type='file'], input[type='file'][accept*='image'], input[type='file']"));
        if (fileInputs.Count == 0)
        {
            log?.Invoke("Không tìm thấy ô chọn file ảnh!");
            return false;
        }

        try
        {
            IWebElement targetInput = fileInputs[fileInputs.Count - 1];
            for (int i = fileInputs.Count - 1; i >= 0; i--)
            {
                try
                {
                    var parent = fileInputs[i].FindElement(By.XPath("ancestor::div[@role='dialog']"));
                    if (parent != null)
                    {
                        targetInput = fileInputs[i];
                        break;
                    }
                }
                catch { }
            }
            targetInput.SendKeys(imagePath);
        }
        catch (Exception ex)
        {
            try
            {
                fileInputs[0].SendKeys(imagePath);
            }
            catch
            {
                log?.Invoke("Lỗi gửi đường dẫn ảnh: " + ex.Message);
                return false;
            }
        }

        log?.Invoke("Chờ xử lý ảnh & bấm Lưu...");
        Sleep(4.0);

        // 4. Bấm nút Lưu / Save trong popup Cắt ảnh đại diện
        bool clickedSave = false;
        for (int i = 0; i < 15; i++)
        {
            object res = chrome.method_14(@"
                (() => {
                    var dialogs = document.querySelectorAll('div[role=""dialog""]');
                    for (var d of dialogs) {
                        var btns = Array.from(d.querySelectorAll('div[role=""button""], button'));
                        for (var b of btns) {
                            var t = (b.innerText || b.getAttribute('aria-label') || '').trim().toLowerCase();
                            if (t === 'lưu' || t === 'save' || t === 'lưu thay đổi' || t === 'save changes' || t === 'xong' || t === 'done') {
                                b.click();
                                return 'clicked_dialog';
                            }
                        }
                    }
                    var allBtns = Array.from(document.querySelectorAll('div[role=""button""], button'));
                    for (var b of allBtns) {
                        var t = (b.innerText || b.getAttribute('aria-label') || '').trim().toLowerCase();
                        if (t === 'lưu' || t === 'save' || t === 'lưu thay đổi' || t === 'save changes') {
                            b.click();
                            return 'clicked_all';
                        }
                    }
                    return 'waiting';
                })()
            ");

            if (res != null && res.ToString().StartsWith("clicked"))
            {
                clickedSave = true;
                log?.Invoke("Đã bấm Lưu avatar, chờ xử lý...");
                Sleep(3.0);
                break;
            }

            Sleep(1.5);
        }

        // 5. Chờ modal đóng xác nhận hoàn tất
        for (int wait = 0; wait < 10; wait++)
        {
            int openDialogCount = 0;
            int.TryParse(chrome.method_14("return document.querySelectorAll('div[role=\"dialog\"]').length")?.ToString(), out openDialogCount);
            if (openDialogCount == 0)
            {
                log?.Invoke("Cập nhật Avatar thành công!");
                return true;
            }
            Sleep(1.0);
        }

        if (clickedSave)
        {
            log?.Invoke("Cập nhật Avatar thành công!");
            return true;
        }

        log?.Invoke("Không tìm thấy nút Lưu avatar.");
        return false;
    }

    private static bool UploadAvatarMbasic(Chrome chrome, string imagePath, Action<string> log)
    {
        try
        {
            chrome.method_12("https://mbasic.facebook.com/profile.php");
            Sleep(2.5);

            object clickRes = chrome.method_14(@"
                (() => {
                    var links = Array.from(document.querySelectorAll('a'));
                    for (var a of links) {
                        var h = (a.getAttribute('href') || '').toLowerCase();
                        if (h.includes('/photos/upload/?profile_pic') || h.includes('/profile_picture/') || h.includes('view_profile_pic')) {
                            a.click();
                            return 'clicked';
                        }
                    }
                    return 'none';
                })()
            ");

            Sleep(2.0);

            var driver = chrome.ChromeDriver_0;
            if (driver == null) return false;

            var fileInputs = driver.FindElements(By.CssSelector("input[type='file'][name='pic'], input[type='file']"));
            if (fileInputs.Count == 0) return false;

            fileInputs[0].SendKeys(imagePath);
            Sleep(1.5);

            var submitBtns = driver.FindElements(By.CssSelector("input[type='submit']"));
            if (submitBtns.Count > 0)
            {
                submitBtns[0].Click();
                Sleep(3.0);

                var confirmBtns = driver.FindElements(By.CssSelector("input[type='submit']"));
                if (confirmBtns.Count > 0)
                {
                    confirmBtns[0].Click();
                    Sleep(2.0);
                }
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }
    #endregion
}
