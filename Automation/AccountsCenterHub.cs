using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;

public static class AccountsCenterHub
{
    /// <summary>
    /// Static entrypoint for Meta Accounts Center and Facebook WWW Desktop automation.
    /// </summary>
    /// <param name="chrome">Chrome instance running the session</param>
    /// <param name="actionName">Target action name</param>
    /// <param name="paramJson">Parameters as JSON array, JSON object, or string</param>
    /// <returns>Result string (JSON string or status string based on action specification)</returns>
    public static string Execute(Chrome chrome, string actionName, string paramJson)
    {
        if (chrome == null || chrome.ChromeDriver_0 == null || chrome.CD930D04() || chrome.E184CD03())
        {
            return FormatError(actionName, "chrome_closed_or_null");
        }

        try
        {
            string cleanAction = (actionName ?? "").Trim();
            switch (cleanAction)
            {
                case "ChangePass":
                case "DoiMatKhau":
                    return ExecuteChangePass(chrome, paramJson);

                case "TurnOn2FA":
                case "Bat2FA":
                    return ExecuteTurnOn2FA(chrome, paramJson);

                case "TurnOff2FA":
                case "Tat2FA":
                    return ExecuteTurnOff2FA(chrome, paramJson);

                case "AddMailAccountCenter":
                case "AddMail":
                case "AddEmail":
                case "AddEmail2":
                    return ExecuteAddMail(chrome, paramJson);

                case "SubmitOtpAddMail":
                case "ConfirmAddMail":
                    return ExecuteSubmitOtpAddMail(chrome, paramJson);

                case "DeletePhone":
                case "XoaSdt":
                case "RemovePhone":
                    return ExecuteDeletePhone(chrome, paramJson);

                case "DeleteOtherEmail":
                case "DeleteMail":
                case "XoaMail":
                case "RemoveEmailMfb":
                case "RemoveEmail":
                    return ExecuteDeleteOtherEmail(chrome, paramJson);

                case "Rename":
                case "DoiTen":
                    return ExecuteRename(chrome, paramJson);

                case "UpAvatarWWW":
                case "UpAvatar":
                    return ExecuteUpAvatarWWW(chrome, paramJson);

                case "UpAvatarMbasic":
                    return ExecuteUpAvatarMbasic(chrome, paramJson);

                case "UpCoverWWW":
                case "UpCover":
                case "UpCoverMbasic":
                    return ExecuteUpCoverWWW(chrome, paramJson);

                case "DangStoryWWW":
                case "DangStory":
                    return ExecuteDangStoryWWW(chrome, paramJson);

                case "UnlockProfile":
                case "MoKhoaProfile":
                    return ExecuteUnlockProfile(chrome, paramJson, unlock: true);

                case "LockProfile":
                case "KhoaProfile":
                    return ExecuteUnlockProfile(chrome, paramJson, unlock: false);

                case "ProfessionalMode":
                case "BatCheDoChuyenNghiep":
                    return ExecuteProfessionalMode(chrome, paramJson);

                default:
                    return "";
            }
        }
        catch (Exception ex)
        {
            return FormatError(actionName, ex.Message);
        }
    }

    #region Action 1: ChangePass
    private static string ExecuteChangePass(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string curPass = GetParam(p, "password", "pass", "current_password", "old_password");
        if (string.IsNullOrEmpty(curPass))
        {
            curPass = chrome.C234EEAA;
        }

        string newPass = GetParam(p, "newpassword", "new_password", "newpass", "txtNewPass");
        if (string.IsNullOrEmpty(newPass))
        {
            return "fail (empty new password)";
        }

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/password_and_security/password_change", 4);
        chrome.DismissFacebookPopups();

        HandleReauth(chrome, curPass);
        SelectProfileAccount(driver);
        HandleReauth(chrome, curPass);

        int maxWait = 15;
        int start = Environment.TickCount;
        IList<IWebElement> pwdInputs = null;

        while (Environment.TickCount - start < maxWait * 1000)
        {
            pwdInputs = driver.FindElements(By.CssSelector("input[type='password']"));
            if (pwdInputs != null && pwdInputs.Count >= 3)
            {
                break;
            }
            if (pwdInputs != null && pwdInputs.Count == 1)
            {
                HandleReauth(chrome, curPass);
            }
            SelectProfileAccount(driver);
            Sleep(1.0);
        }

        if (pwdInputs == null || pwdInputs.Count < 3)
        {
            return "fail (password fields not found)";
        }

        // Fill current password
        JsSetInputValue(driver, pwdInputs[0], curPass);
        Sleep(0.5);

        // Fill new password
        JsSetInputValue(driver, pwdInputs[1], newPass);
        Sleep(0.5);

        // Confirm new password
        JsSetInputValue(driver, pwdInputs[2], newPass);
        Sleep(1.0);

        // Click Change password button
        var submitButtons = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(translate(text(), 'ĐỔI MẬT KHẨU', 'đổi mật khẩu'), 'đổi mật khẩu') or contains(translate(text(), 'CHANGE PASSWORD', 'change password'), 'change password') or contains(text(), 'Đổi mật khẩu') or contains(text(), 'Change password')]] | //button[@type='submit']"));
        bool clicked = false;
        foreach (var btn in submitButtons)
        {
            if (btn.Displayed && btn.Enabled)
            {
                clicked = ClickElement(driver, btn);
                if (clicked) break;
            }
        }

        if (!clicked)
        {
            // Fallback click last button in dialog
            var lastBtn = driver.FindElements(By.XPath("(//div[@role='button'])[last()]")).FirstOrDefault();
            if (lastBtn != null)
            {
                clicked = ClickElement(driver, lastBtn);
            }
        }

        if (!clicked)
        {
            return "fail (submit button not found)";
        }

        // Check result
        int checkStart = Environment.TickCount;
        while (Environment.TickCount - checkStart < 15000)
        {
            Sleep(1.5);
            string url = chrome.GetURL();

            // Check if stay logged in modal appears
            var stayLoggedInButtons = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Duy trì đăng nhập') or contains(text(), 'Stay logged in') or contains(text(), 'Tiếp tục') or contains(text(), 'Continue') or contains(text(), 'Xong') or contains(text(), 'Done')]]"));
            foreach (var sbtn in stayLoggedInButtons)
            {
                if (sbtn.Displayed && sbtn.Enabled)
                {
                    if (ClickElement(driver, sbtn))
                    {
                        Sleep(1.0);
                        chrome.C234EEAA = newPass;
                        return "success";
                    }
                }
            }

            // Check for error text
            string pageText = driver.FindElement(By.TagName("body")).Text;
            if (pageText.Contains("Mật khẩu hiện tại không chính xác") || pageText.ToLower().Contains("incorrect current password") || pageText.ToLower().Contains("current password is incorrect"))
            {
                return "wrong_password";
            }
            if (pageText.Contains("Mật khẩu mới không được") || pageText.ToLower().Contains("new password cannot be"))
            {
                return "same_password";
            }
            if (pageText.Contains("Bạn đã nhập sai") || pageText.ToLower().Contains("too many attempts"))
            {
                return "too_many_attempts";
            }

            // If navigated away or inputs gone
            var remainingPwd = driver.FindElements(By.CssSelector("input[type='password']"));
            if (remainingPwd.Count == 0 || !url.Contains("password_change"))
            {
                chrome.C234EEAA = newPass;
                return "success";
            }
        }

        return "fail (change password verification timeout)";
    }
    #endregion

    #region Action 2: TurnOn2FA & TurnOff2FA
    private static string ExecuteTurnOn2FA(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;
        string otp = GetParam(p, "otp", "code");

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/password_and_security/two_factor", 4);
        chrome.DismissFacebookPopups();

        HandleReauth(chrome, pass);
        SelectProfileAccount(driver);
        HandleReauth(chrome, pass);

        // Check if 2FA is already turned on
        string bodyText = driver.FindElement(By.TagName("body")).Text;
        if (bodyText.Contains("Bảo mật hai lớp đang bật") || bodyText.ToLower().Contains("two-factor authentication is on") || bodyText.Contains("Tắt tính năng xác thực") || bodyText.ToLower().Contains("turn off two-factor"))
        {
            return "success";
        }

        // Select Authenticator App method
        var authOptions = driver.FindElements(By.XPath("//div[@role='button' or @role='radio' or @role='checkbox'][.//*[contains(text(), 'Ứng dụng xác thực') or contains(text(), 'Authentication app') or contains(text(), 'Authenticator')]]"));
        if (authOptions.Count > 0)
        {
            if (!ClickElement(driver, authOptions[0]))
            {
                return "fail (cannot click authenticator option)";
            }
            Sleep(1.5);
            var nextButtons = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp') or contains(text(), 'Next') or contains(text(), 'Continue')]]"));
            if (nextButtons.Count == 0 || !ClickElement(driver, nextButtons[0]))
            {
                return "fail (next button not found after selecting authenticator)";
            }
            Sleep(2.5);
        }

        HandleReauth(chrome, pass);

        // Look for "Cannot scan QR code?" or "Can't scan QR"
        var cantScanButtons = driver.FindElements(By.XPath("//div[@role='button' or @role='link'][.//*[contains(text(), 'Không thể quét') or contains(text(), 'Can\'t scan') or contains(text(), 'Sao chép') or contains(text(), 'Copy key') or contains(text(), 'Thiết lập trên cùng thiết bị')]]"));
        if (cantScanButtons.Count > 0)
        {
            ClickElement(driver, cantScanButtons[0]);
            Sleep(1.5);
        }

        // Extract secret key from DOM
        string secretKey = "";
        try
        {
            object keyObj = driver.ExecuteScript(@"
                var spans = Array.from(document.querySelectorAll('span, div, code, p'));
                for (var s of spans) {
                    var t = s.innerText.trim();
                    var m = t.match(/^([A-Z2-7]{4}\s?){4,8}$/);
                    if (m && t.replace(/\s+/g, '').length >= 16) {
                        return t.replace(/\s+/g, '');
                    }
                }
                return '';
            ");
            secretKey = keyObj?.ToString() ?? "";
        }
        catch { }

        if (string.IsNullOrEmpty(secretKey))
        {
            string currentText = driver.FindElement(By.TagName("body")).Text;
            var match = Regex.Match(currentText, @"\b([A-Z2-7]{4}\s?){4,8}\b");
            if (match.Success)
            {
                secretKey = match.Value.Replace(" ", "").Trim();
            }
        }

        // Without a confirmed OTP the key is NOT active on Facebook -> generate it from the secret
        if (string.IsNullOrEmpty(otp) && !string.IsNullOrEmpty(secretKey))
        {
            try { otp = Commom.smethod_62(secretKey); } catch { otp = ""; }
        }
        if (string.IsNullOrEmpty(secretKey))
        {
            return "fail (2fa secret key not found)";
        }
        if (string.IsNullOrEmpty(otp))
        {
            return "fail (2fa otp not available, enrollment not confirmed)";
        }
        // Finish the 2FA enrollment
        if (!string.IsNullOrEmpty(otp))
        {
            var nextBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp') or contains(text(), 'Next') or contains(text(), 'Continue')]]"));
            if (nextBtns.Count > 0)
            {
                ClickElement(driver, nextBtns[0]);
                Sleep(2.0);
            }

            var otpInputs = driver.FindElements(By.CssSelector("input[type='text'], input[inputmode='numeric']"));
            if (otpInputs.Count == 0)
            {
                return "fail (2fa otp input not found)";
            }
            JsSetInputValue(driver, otpInputs[0], otp);
            Sleep(1.0);
            var confirmBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp') or contains(text(), 'Next') or contains(text(), 'Xác nhận') or contains(text(), 'Confirm') or contains(text(), 'Xong') or contains(text(), 'Done')]]"));
            if (confirmBtns.Count == 0 || !ClickElement(driver, confirmBtns[0]))
            {
                return "fail (2fa otp confirm button not found)";
            }
            Sleep(3.0);
            string after = "";
            try { after = driver.FindElement(By.TagName("body")).Text; } catch { }
            string al = after.ToLower();
            bool wrongCode = al.Contains("mã không đúng") || al.Contains("incorrect") || al.Contains("không hợp lệ") || al.Contains("invalid code");
            bool inputGone = false;
            try { inputGone = !otpInputs[0].Displayed; } catch (StaleElementReferenceException) { inputGone = true; } catch { }
            if (wrongCode || otpInputsStillThere(driver) || !inputGone)
            {
                return "fail (2fa otp not accepted)";
            }
            // Positive confirmation: 2FA page must now say it is ON
            Navigate(chrome, "https://accountscenter.facebook.com/password_and_security/two_factor", 4);
            HandleReauth(chrome, pass);
            string bodyOn = "";
            try { bodyOn = driver.FindElement(By.TagName("body")).Text; } catch { }
            string bl = bodyOn.ToLower();
            bool isOn = bodyOn.Contains("Bảo mật hai lớp đang bật") || bl.Contains("two-factor authentication is on") || bodyOn.Contains("Tắt tính năng xác thực") || bl.Contains("turn off two-factor") || bl.Contains("xác thực 2 yếu tố đang bật");
            if (!isOn)
            {
                return "fail (2fa not confirmed on)";
            }
        }

        if (!string.IsNullOrEmpty(secretKey))
        {
            return secretKey;
        }

        return "fail (2fa secret key not found)";
    }

    private static bool otpInputsStillThere(IWebDriver driver)
    {
        try
        {
            foreach (var e in driver.FindElements(By.CssSelector("input[inputmode='numeric']")))
            {
                if (e.Displayed) return true;
            }
        }
        catch { }
        return false;
    }

    private static string ExecuteTurnOff2FA(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/password_and_security/two_factor", 4);
        chrome.DismissFacebookPopups();

        HandleReauth(chrome, pass);
        SelectProfileAccount(driver);
        HandleReauth(chrome, pass);

        // Click Turn Off button
        var turnOffButtons = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tắt') or contains(text(), 'Turn off') or contains(text(), 'Turn Off')]]"));
        if (turnOffButtons.Count == 0 || !ClickElement(driver, turnOffButtons[0]))
        {
            return "fail (turn off 2fa button not found)";
        }
        Sleep(1.5);

        // Confirm Turn Off
        var confirmButtons = driver.FindElements(By.XPath("//div[@role='dialog']//div[@role='button'][.//*[contains(text(), 'Tắt') or contains(text(), 'Turn off') or contains(text(), 'Turn Off')]]"));
        if (confirmButtons.Count == 0 || !ClickElement(driver, confirmButtons[0]))
        {
            return "fail (confirm turn off 2fa button not found)";
        }
        Sleep(2.5);

        HandleReauth(chrome, pass);
        return "success";
    }
    #endregion

    #region Action 3: AddMailAccountCenter & SubmitOtpAddMail
    private static string ExecuteAddMail(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string email = GetParam(p, "email", "mail", "txtEmail");
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;
        string otp = GetParam(p, "otp", "code");

        if (string.IsNullOrEmpty(email))
        {
            return "fail (empty email)";
        }

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/personal-info/contact-points", 4);
        chrome.DismissFacebookPopups();
        HandleReauth(chrome, pass);

        // Click Add new contact
        var addContactBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Thêm thông tin liên hệ mới') or contains(text(), 'Add new contact')]] | //a[contains(@href, 'add_contact')]"));
        if (addContactBtns.Count == 0 || !ClickElement(driver, addContactBtns[0]))
        {
            return "fail (add contact button not found)";
        }
        Sleep(2.0);

        // Click Add email
        var addEmailBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Thêm email') or contains(text(), 'Add email')]] | //a[contains(@href, 'add_email')]"));
        if (addEmailBtns.Count == 0 || !ClickElement(driver, addEmailBtns[0]))
        {
            return "fail (add email button not found)";
        }
        Sleep(2.0);

        // Type email
        var emailInputs = driver.FindElements(By.CssSelector("input[type='text'], input[type='email']"));
        if (emailInputs.Count == 0)
        {
            return "fail (email input not found)";
        }
        JsSetInputValue(driver, emailInputs[0], email);
        Sleep(1.0);

        // Check account checkbox
        var checkboxes = driver.FindElements(By.XPath("//div[@role='checkbox' or @role='radio'] | //input[@type='checkbox']"));
        if (checkboxes.Count > 0)
        {
            ClickElement(driver, checkboxes[0]);
            Sleep(1.0);
        }

        // Click Next / Gửi
        var nextBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp') or contains(text(), 'Next') or contains(text(), 'Gửi') or contains(text(), 'Send')]]"));
        if (nextBtns.Count == 0 || !ClickElement(driver, nextBtns[0]))
        {
            return "fail (next/send button not found)";
        }
        Sleep(3.0);

        HandleReauth(chrome, pass);

        // If OTP provided, submit it
        if (!string.IsNullOrEmpty(otp))
        {
            return ExecuteSubmitOtpAddMail(chrome, paramJson);
        }

        return "success";
    }

    private static string ExecuteSubmitOtpAddMail(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string otp = GetParam(p, "otp", "code", "confirmation_code");
        if (string.IsNullOrEmpty(otp))
        {
            return "fail (empty otp)";
        }

        var driver = chrome.ChromeDriver_0;
        Sleep(1.5);

        var otpInputs = driver.FindElements(By.CssSelector("input[type='text'], input[inputmode='numeric']"));
        if (otpInputs.Count > 0)
        {
            JsSetInputValue(driver, otpInputs[0], otp);
            Sleep(1.0);

            var confirmBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp') or contains(text(), 'Next') or contains(text(), 'Xác nhận') or contains(text(), 'Confirm') or contains(text(), 'Xong') or contains(text(), 'Done')]]"));
            if (confirmBtns.Count == 0 || !ClickElement(driver, confirmBtns[0]))
            {
                return "fail (otp confirm button not found)";
            }
            Sleep(3.0);
            return "success";
        }

        return "fail (otp input not found)";
    }
    #endregion

    #region Action 4: DeletePhone & DeleteOtherEmail
    // Returns "success" only after every targeted phone was deleted AND re-reading contact-points shows it gone.
    // Returns "not_found_phone" (logged) when the loaded contact-points page has no phone at all.
    private static string ExecuteDeletePhone(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string phone = GetParam(p, "phone", "sdt", "phoneNumber");
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;

        var driver = chrome.ChromeDriver_0;
        string wanted = PhoneDigits(phone);

        List<string> phones = OpenContactPointsAndReadPhones(chrome, driver, pass);
        if (phones == null)
        {
            Commom.Log("XoaSdt: khong mo/doc duoc trang contact-points (reauth, checkpoint hoac giao dien la) -> fail");
            return "fail (contact points page not loaded)";
        }
        List<string> targets = phones.Where(d => wanted.Length == 0 || PhoneDigitsMatch(d, wanted)).ToList();
        if (targets.Count == 0)
        {
            Commom.Log("XoaSdt: contact-points khong co so dien thoai nao" + (wanted.Length > 0 ? " khop" : "") + " -> not_found_phone (khong co gi de xoa)");
            return "not_found_phone";
        }

        for (int round = 0; round < 5 && targets.Count > 0; round++)
        {
            string target = targets[0];
            string err = DeleteOnePhone(chrome, driver, pass, target);
            if (err.Length > 0)
            {
                Commom.Log("XoaSdt: " + err + " (sdt ..." + MaskPhone(target) + ") -> fail");
                return "fail (" + err + ")";
            }
            phones = OpenContactPointsAndReadPhones(chrome, driver, pass);
            if (phones == null)
            {
                Commom.Log("XoaSdt: da bam xoa nhung khong tai lai duoc contact-points de xac minh -> fail");
                return "fail (cannot verify after delete)";
            }
            if (phones.Any(d => PhoneDigitsMatch(d, target)))
            {
                Commom.Log("XoaSdt: sdt ..." + MaskPhone(target) + " van con tren contact-points sau khi xoa -> fail");
                return "fail (phone still present after delete)";
            }
            Commom.Log("XoaSdt: da xoa va xac minh sdt ..." + MaskPhone(target) + " khong con tren contact-points");
            targets = phones.Where(d => wanted.Length == 0 || PhoneDigitsMatch(d, wanted)).ToList();
        }
        if (targets.Count > 0)
        {
            Commom.Log("XoaSdt: van con " + targets.Count + " sdt sau 5 vong xoa -> fail");
            return "fail (phones remain)";
        }
        return "success";
    }

    private static readonly Regex PhoneInTextRegex = new Regex(@"(?<![\w@.+\-/])(?:\+\d[\d \(\)\u00A0\-]{6,18}|0\d[\d \(\)\u00A0]{6,18})\d(?![\w@\-/])", RegexOptions.Compiled);

    private const string DeletePhoneSpecificPredicate = "[@role='button' or self::button][not(@aria-disabled='true')][@aria-label='Xóa số' or @aria-label='Xoá số' or @aria-label='Delete number' or @aria-label='Xóa số điện thoại' or @aria-label='Delete phone number' or .//*[normalize-space(text())='Xóa số' or normalize-space(text())='Xoá số' or normalize-space(text())='Delete number' or normalize-space(text())='Xóa số điện thoại' or normalize-space(text())='Delete phone number']]";
    private const string DeletePhoneBtnPredicate = "[@role='button' or self::button][not(@aria-disabled='true')][@aria-label='Xóa số' or @aria-label='Xoá số' or @aria-label='Delete number' or @aria-label='Xóa' or @aria-label='Xoá' or @aria-label='Delete' or .//*[normalize-space(text())='Xóa số' or normalize-space(text())='Xoá số' or normalize-space(text())='Delete number' or normalize-space(text())='Xóa số điện thoại' or normalize-space(text())='Delete phone number' or normalize-space(text())='Xóa' or normalize-space(text())='Xoá' or normalize-space(text())='Delete']]";

    private static string PhoneDigits(string s)
    {
        return Regex.Replace(s ?? "", @"\D", "");
    }

    private static bool PhoneDigitsMatch(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
        int n = Math.Min(9, Math.Min(a.Length, b.Length));
        if (n < 7) return false;
        return a.Substring(a.Length - n) == b.Substring(b.Length - n);
    }

    private static string MaskPhone(string d)
    {
        d = d ?? "";
        return d.Length > 3 ? d.Substring(d.Length - 3) : d;
    }

    private static List<string> ExtractPhones(string text)
    {
        var list = new List<string>();
        foreach (Match m in PhoneInTextRegex.Matches(text ?? ""))
        {
            string d = PhoneDigits(m.Value);
            if (d.Length >= 8 && d.Length <= 15 && !list.Contains(d)) list.Add(d);
        }
        return list;
    }

    // null = contact-points page not reached/ready (reauth stuck, checkpoint, unknown UI); otherwise digits of every phone on it
    private static List<string> OpenContactPointsAndReadPhones(Chrome chrome, ChromeDriver driver, string pass)
    {
        Navigate(chrome, "https://accountscenter.facebook.com/personal-info/contact-points", 4);
        chrome.DismissFacebookPopups();
        int start = Environment.TickCount;
        while (Environment.TickCount - start < 25000)
        {
            if (chrome.CD930D04() || chrome.E184CD03()) return null;
            HandleReauth(chrome, pass);
            string url = chrome.GetURL() ?? "";
            bool pwdVisible = false;
            try { pwdVisible = driver.FindElements(By.CssSelector("input[type='password']")).Any(e => e.Displayed); } catch { }
            string body = "";
            try { body = driver.FindElement(By.TagName("body")).Text ?? ""; } catch { }
            string bl = body.ToLower();
            bool onPage = url.IndexOf("contact-points", StringComparison.OrdinalIgnoreCase) >= 0 || url.IndexOf("contact_points", StringComparison.OrdinalIgnoreCase) >= 0;
            bool ready = onPage && !pwdVisible && (bl.Contains("thông tin liên hệ") || bl.Contains("contact info") || bl.Contains("contact point"));
            if (ready)
            {
                // header can render before the list: wait until an email or phone is visible (max ~8s)
                List<string> found = new List<string>();
                for (int i = 0; i < 8; i++)
                {
                    Sleep(1.0);
                    try { body = driver.FindElement(By.TagName("body")).Text ?? ""; } catch { return null; }
                    found = ExtractPhones(body);
                    if (found.Count > 0 || body.Contains("@")) break;
                }
                return found;
            }
            Sleep(1.0);
        }
        return null;
    }

    private static IWebElement FindDisplayed(ChromeDriver driver, string xpath, bool last)
    {
        IWebElement found = null;
        try
        {
            foreach (var e in driver.FindElements(By.XPath(xpath)))
            {
                bool vis = false;
                try { vis = e.Displayed; } catch { }
                if (!vis) continue;
                found = e;
                if (!last) break;
            }
        }
        catch { }
        return found;
    }

    // "" = delete + confirm clicked (caller must still verify); otherwise the failure reason
    private static string DeleteOnePhone(Chrome chrome, ChromeDriver driver, string pass, string targetDigits)
    {
        IWebElement row = null;
        int bestLen = int.MaxValue;
        try
        {
            foreach (var el in driver.FindElements(By.XPath("//*[@role='button'] | //a[@href] | //div[@role='listitem']")))
            {
                string t = "";
                try
                {
                    if (!el.Displayed) continue;
                    t = el.Text ?? "";
                }
                catch { continue; }
                if (t.Length == 0 || t.Length >= bestLen) continue;
                if (ExtractPhones(t).Any(d => PhoneDigitsMatch(d, targetDigits)))
                {
                    row = el;
                    bestLen = t.Length;
                }
            }
        }
        catch { }
        if (row == null) return "phone row not found on contact points";
        if (!ClickElement(driver, row)) return "cannot click phone row";
        Sleep(2.5);
        HandleReauth(chrome, pass);

        IWebElement del = null;
        int start = Environment.TickCount;
        while (del == null && Environment.TickCount - start < 10000)
        {
            del = FindDisplayed(driver, "//*" + DeletePhoneSpecificPredicate, false);
            if (del == null) Sleep(1.0);
        }
        if (del == null || !ClickElement(driver, del)) return "delete phone button (Xóa số/Delete number) not found";
        Sleep(2.0);

        // Confirmation dialog if FB shows one: newest dialog's Xóa/Delete button, never the button just clicked
        for (int i = 0; i < 3; i++)
        {
            HandleReauth(chrome, pass);
            IWebElement confirm = FindDisplayed(driver, "//div[@role='dialog']//*" + DeletePhoneBtnPredicate, true);
            bool same = false;
            try { same = confirm != null && confirm.Equals(del); } catch { }
            if (confirm != null && !same)
            {
                ClickElement(driver, confirm);
                Sleep(2.5);
                HandleReauth(chrome, pass);
                break;
            }
            Sleep(1.5);
        }
        Sleep(1.5);
        return "";
    }

    // old implementation (returned success without verifying), no longer called
    private static string ExecuteDeletePhone_Old(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string phone = GetParam(p, "phone", "sdt", "phoneNumber");
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/personal-info/contact-points", 4);
        chrome.DismissFacebookPopups();
        HandleReauth(chrome, pass);

        // Find phone item in contact points
        IWebElement targetItem = null;
        var items = driver.FindElements(By.XPath("//div[@role='list']//div[@role='listitem'] | //div[@role='button']"));
        foreach (var item in items)
        {
            string t = item.Text;
            if (!string.IsNullOrEmpty(phone) && t.Contains(phone))
            {
                targetItem = item;
                break;
            }
            else if (string.IsNullOrEmpty(phone) && Regex.IsMatch(t, @"\+?\d{8,15}"))
            {
                targetItem = item;
                break;
            }
        }

        if (targetItem == null)
        {
            return "success"; // Phone not present
        }

        if (!ClickElement(driver, targetItem))
        {
            return "fail (cannot click phone item)";
        }
        Sleep(2.5);

        // Click Delete number
        var delBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Xóa số') or contains(text(), 'Delete number') or contains(text(), 'Xóa') or contains(text(), 'Delete')]]"));
        if (delBtns.Count == 0 || !ClickElement(driver, delBtns[0]))
        {
            return "fail (delete phone button not found)";
        }
        Sleep(1.5);

        // Confirm delete
        var confirmBtns = driver.FindElements(By.XPath("//div[@role='dialog']//div[@role='button'][.//*[contains(text(), 'Xóa') or contains(text(), 'Delete')]]"));
        if (confirmBtns.Count == 0 || !ClickElement(driver, confirmBtns[0]))
        {
            return "fail (confirm delete phone button not found)";
        }
        Sleep(2.5);

        HandleReauth(chrome, pass);
        return "success";
    }

    private static string ExecuteDeleteOtherEmail(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string email = GetParam(p, "email", "mail");
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://accountscenter.facebook.com/personal-info/contact-points", 4);
        chrome.DismissFacebookPopups();
        HandleReauth(chrome, pass);

        if (string.IsNullOrEmpty(email))
        {
            return "fail (empty email)";
        }

        IWebElement targetItem = null;
        var items = driver.FindElements(By.XPath("//div[@role='list']//div[@role='listitem'] | //div[@role='button']"));
        foreach (var item in items)
        {
            if (item.Text.ToLower().Contains(email.ToLower()))
            {
                targetItem = item;
                break;
            }
        }

        if (targetItem == null)
        {
            return "success"; // Already removed
        }

        if (!ClickElement(driver, targetItem))
        {
            return "fail (cannot click email item)";
        }
        Sleep(2.5);

        // Click Delete email
        var delBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Xóa email') or contains(text(), 'Delete email') or contains(text(), 'Xóa') or contains(text(), 'Delete')]]"));
        if (delBtns.Count == 0 || !ClickElement(driver, delBtns[0]))
        {
            return "fail (delete email button not found)";
        }
        Sleep(1.5);

        // Confirm delete
        var confirmBtns = driver.FindElements(By.XPath("//div[@role='dialog']//div[@role='button'][.//*[contains(text(), 'Xóa') or contains(text(), 'Delete')]]"));
        if (confirmBtns.Count == 0 || !ClickElement(driver, confirmBtns[0]))
        {
            return "fail (confirm delete email button not found)";
        }
        Sleep(2.5);

        HandleReauth(chrome, pass);
        return "success";
    }
    #endregion

    #region Action 5: Rename
    private static string ExecuteRename(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string fullName = GetParam(p, "name", "fullname", "txtTen");
        string firstName = GetParam(p, "firstName", "first_name");
        string lastName = GetParam(p, "lastName", "last_name");
        string middleName = GetParam(p, "middleName", "middle_name");
        string pass = GetParam(p, "password", "pass");
        if (string.IsNullOrEmpty(pass)) pass = chrome.C234EEAA;

        if (string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(fullName))
        {
            var parts = fullName.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                firstName = parts[0];
                lastName = parts[0];
            }
            else if (parts.Length == 2)
            {
                lastName = parts[0];
                firstName = parts[1];
            }
            else if (parts.Length == 3)
            {
                lastName = parts[0];
                middleName = parts[1];
                firstName = parts[2];
            }
            else
            {
                lastName = parts[0];
                middleName = string.Join(" ", parts.Skip(1).Take(parts.Length - 2));
                firstName = parts.Last();
            }
        }

        string uid = GetParam(p, "uid");
        if (string.IsNullOrEmpty(uid)) uid = chrome.B4208531;
        if (string.IsNullOrEmpty(uid)) uid = chrome.FB94939A();

        var driver = chrome.ChromeDriver_0;
        string targetUrl = string.IsNullOrEmpty(uid) ?
            "https://accountscenter.facebook.com/" :
            $"https://accountscenter.facebook.com/profiles/{uid}/name/?entrypoint=fb_account_center";

        Navigate(chrome, targetUrl, 4);
        chrome.DismissFacebookPopups();
        HandleReauth(chrome, pass);
        SelectProfileAccount(driver);

        // Find name inputs
        var inputs = driver.FindElements(By.CssSelector("[role='dialog'] input[type='text'], input[type='text']"));
        var activeInputs = inputs.Where(i => i.Displayed && i.Enabled).ToList();

        if (activeInputs.Count >= 3)
        {
            JsSetInputValue(driver, activeInputs[0], firstName);
            Sleep(0.5);
            JsSetInputValue(driver, activeInputs[1], string.IsNullOrEmpty(middleName) ? "" : middleName);
            Sleep(0.5);
            JsSetInputValue(driver, activeInputs[2], lastName);
            Sleep(1.0);
        }
        else if (activeInputs.Count == 2)
        {
            JsSetInputValue(driver, activeInputs[0], firstName);
            Sleep(0.5);
            JsSetInputValue(driver, activeInputs[1], lastName);
            Sleep(1.0);
        }
        else if (activeInputs.Count == 1)
        {
            JsSetInputValue(driver, activeInputs[0], fullName);
            Sleep(1.0);
        }
        else
        {
            // Inputs might be disabled (60-day limit)
            var disabled = driver.FindElements(By.CssSelector("input[type='text'][disabled]"));
            if (disabled.Count > 0)
            {
                return ErrorJson("name_change_locked_60_days");
            }
            return ErrorJson("name_inputs_not_found");
        }

        // Click Review Change / Xem lại thay đổi
        var reviewBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Xem lại thay đổi') or contains(text(), 'Review change') or contains(text(), 'Review Change')]] | (//div[@role='dialog']//div[@role='button'])[last()]"));
        if (reviewBtns.Count == 0 || !ClickElement(driver, reviewBtns[0]))
        {
            return ErrorJson("review_change_button_not_found");
        }
        Sleep(3.0);

        // Select preview display option
        var radioOptions = driver.FindElements(By.XPath("//div[@role='radio'] | //input[@type='radio']"));
        if (radioOptions.Count > 0)
        {
            ClickElement(driver, radioOptions[0]);
            Sleep(1.0);
        }

        // Click Save Changes / Lưu thay đổi
        var saveBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Lưu thay đổi') or contains(text(), 'Save changes') or contains(text(), 'Save Changes') or contains(text(), 'Lưu') or contains(text(), 'Save')]]"));
        if (saveBtns.Count == 0 || !ClickElement(driver, saveBtns[0]))
        {
            return ErrorJson("save_changes_button_not_found");
        }
        Sleep(3.0);

        HandleReauth(chrome, pass);
        return SuccessJson();
    }
    #endregion

    #region Action 6: UpAvatarWWW & UpCoverWWW
    private static string ExecuteUpAvatarWWW(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string imagePath = GetParam(p, "image", "imagePath", "path", "file", "value");

        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            return ErrorJson("image_file_not_found: " + imagePath);
        }

        bool ok = ProfileInfoHub.UploadAvatar(chrome, imagePath, false, false);
        return ok ? SuccessJson() : ErrorJson("upload_avatar_failed");
    }

    private static string ExecuteUpAvatarMbasic(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string imagePath = GetParam(p, "image", "imagePath", "path", "file", "value");

        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            return ErrorJson("image_file_not_found: " + imagePath);
        }

        bool ok = ProfileInfoHub.UploadAvatar(chrome, imagePath, false, true);
        return ok ? SuccessJson() : ErrorJson("upload_avatar_mbasic_failed");
    }

    private static string ExecuteUpCoverWWW(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string imagePath = GetParam(p, "image", "imagePath", "path", "file", "value");

        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            return ErrorJson("image_file_not_found: " + imagePath);
        }

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://www.facebook.com/me", 4);
        chrome.DismissFacebookPopups();

        // 1. Click Cover edit button
        var coverBtns = driver.FindElements(By.XPath("//div[contains(@aria-label, 'ảnh bìa') or contains(@aria-label, 'cover photo')][@role='button'] | //span[contains(text(), 'ảnh bìa') or contains(text(), 'cover photo')]/ancestor::div[@role='button']"));
        if (coverBtns.Count == 0 || !ClickElement(driver, coverBtns[0]))
        {
            return ErrorJson("cover_edit_button_not_found");
        }
        Sleep(1.5);

        // Click "Tải ảnh lên" / "Upload photo" if menu opened
        var uploadMenu = driver.FindElements(By.XPath("//div[@role='menuitem'][.//*[contains(text(), 'Tải ảnh lên') or contains(text(), 'Upload photo')]] | //span[contains(text(), 'Tải ảnh lên') or contains(text(), 'Upload photo')]"));
        if (uploadMenu.Count > 0)
        {
            ClickElement(driver, uploadMenu[0]);
            Sleep(1.5);
        }

        // 2. Unhide file inputs
        UnhideFileInputs(driver);

        // 3. Find input[type='file']
        var fileInputs = driver.FindElements(By.CssSelector("input[type='file'][accept*='image'], input[type='file']"));
        if (fileInputs.Count == 0)
        {
            return ErrorJson("file_input_not_found");
        }

        fileInputs[0].SendKeys(imagePath);
        Sleep(4.0);

        // 4. Click Save changes / Lưu thay đổi
        var saveBtns = driver.FindElements(By.XPath("//div[contains(@aria-label, 'Lưu') or contains(@aria-label, 'Save')][@role='button'] | //div[@role='button'][.//*[contains(text(), 'Lưu thay đổi') or contains(text(), 'Save changes') or text()='Lưu' or text()='Save']]"));
        if (saveBtns.Count > 0)
        {
            if (!ClickElement(driver, saveBtns[0]))
            {
                return ErrorJson("save_cover_button_click_failed");
            }
            Sleep(4.0);
        }
        else
        {
            bool jsClicked = false;
            try
            {
                object res = driver.ExecuteScript(@"
                    var btns = Array.from(document.querySelectorAll('div[role=""button""]'));
                    for (var b of btns) {
                        var t = (b.innerText || b.getAttribute('aria-label') || '').toLowerCase();
                        if (t.includes('lưu thay đổi') || t.includes('save changes') || t === 'lưu' || t === 'save') {
                            b.click();
                            return true;
                        }
                    }
                    return false;
                ");
                jsClicked = res is bool b && b;
            }
            catch { }
            if (!jsClicked)
            {
                return ErrorJson("save_cover_button_not_found");
            }
            Sleep(4.0);
        }

        return SuccessJson();
    }
    #endregion

    #region Action 7: DangStoryWWW
    public static string ExecuteDangStoryWWW(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        string imagePath = GetParam(p, "image", "imagePath", "path", "file", "value");

        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
        {
            return ErrorJson("image_file_not_found: " + imagePath);
        }

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://www.facebook.com/stories/create", 4);
        chrome.DismissFacebookPopups();

        // Unhide file input
        UnhideFileInputs(driver);

        var fileInputs = driver.FindElements(By.CssSelector("input[type='file'][accept*='image'], input[type='file']"));
        if (fileInputs.Count == 0)
        {
            // Click "Tạo tin ảnh" / "Create a photo story"
            var photoStoryBtns = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tạo tin ảnh') or contains(text(), 'Create a photo story')]]"));
            if (photoStoryBtns.Count > 0)
            {
                ClickElement(driver, photoStoryBtns[0]);
                Sleep(2.0);
                UnhideFileInputs(driver);
                fileInputs = driver.FindElements(By.CssSelector("input[type='file']"));
            }
        }

        if (fileInputs.Count == 0)
        {
            return ErrorJson("file_input_not_found");
        }

        fileInputs[0].SendKeys(imagePath);
        Sleep(4.0);

        // Click "Chia sẻ lên tin" / "Share to story"
        var shareBtns = driver.FindElements(By.XPath("//div[@aria-label='Chia sẻ lên tin' or @aria-label='Share to story' or contains(@aria-label, 'Chia sẻ lên tin') or contains(@aria-label, 'Share to story')][@role='button'] | //div[@role='button'][.//*[contains(text(), 'Chia sẻ lên tin') or contains(text(), 'Share to story')]]"));
        if (shareBtns.Count > 0)
        {
            if (!ClickElement(driver, shareBtns[0]))
            {
                return ErrorJson("share_story_button_click_failed");
            }
            Sleep(4.0);
        }
        else
        {
            bool jsClicked = false;
            try
            {
                object res = driver.ExecuteScript(@"
                    var btns = Array.from(document.querySelectorAll('div[role=""button""]'));
                    for (var b of btns) {
                        var t = (b.innerText || b.getAttribute('aria-label') || '').toLowerCase();
                        if (t.includes('chia sẻ lên tin') || t.includes('share to story')) {
                            b.click();
                            return true;
                        }
                    }
                    return false;
                ");
                jsClicked = res is bool b && b;
            }
            catch { }
            if (!jsClicked)
            {
                return ErrorJson("share_story_button_not_found");
            }
            Sleep(4.0);
        }

        return SuccessJson();
    }
    #endregion

    #region Action 8: UnlockProfile & ProfessionalMode
    private static string ExecuteUnlockProfile(Chrome chrome, string paramJson, bool unlock = true)
    {
        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://www.facebook.com/me", 4);
        chrome.DismissFacebookPopups();

        // 1. Open 3 dots menu on profile header
        var threeDotsBtns = driver.FindElements(By.XPath("//div[@aria-label='Xem thêm' or @aria-label='More' or contains(@aria-label, 'tùy chọn trang cá nhân') or contains(@aria-label, 'Profile settings')][@role='button'] | //div[@role='button'][.//*[name()='svg'] and (contains(@aria-label, 'Xem thêm') or contains(@aria-label, 'More'))]"));
        if (threeDotsBtns.Count == 0 || !ClickElement(driver, threeDotsBtns[0]))
        {
            return ErrorJson("profile_menu_button_not_found");
        }
        Sleep(1.5);

        // 2. Click Unlock/Lock profile menuitem
        string keyword = unlock ? "Mở khóa" : "Khóa trang cá nhân";
        string keywordEn = unlock ? "Unlock" : "Lock profile";

        var menuItems = driver.FindElements(By.XPath($"//div[@role='menuitem'][.//*[contains(text(), '{keyword}') or contains(text(), '{keywordEn}')]]"));
        if (menuItems.Count == 0 || !ClickElement(driver, menuItems[0]))
        {
            return ErrorJson(unlock ? "unlock_profile_menuitem_not_found" : "lock_profile_menuitem_not_found");
        }
        Sleep(2.0);

        // Confirm inside dialog
        var confirmBtns = driver.FindElements(By.XPath($"//div[@role='dialog']//div[@role='button'][.//*[contains(text(), '{keyword}') or contains(text(), '{keywordEn}') or contains(text(), 'OK')]]"));
        if (confirmBtns.Count == 0 || !ClickElement(driver, confirmBtns[0]))
        {
            return ErrorJson(unlock ? "unlock_profile_confirm_not_found" : "lock_profile_confirm_not_found");
        }
        Sleep(2.0);

        return SuccessJson();
    }

    private static string ExecuteProfessionalMode(Chrome chrome, string paramJson)
    {
        var p = ParseParams(paramJson);
        bool isEnable = true;
        if (p.ContainsKey("isEnable"))
        {
            bool.TryParse(p["isEnable"], out isEnable);
        }

        var driver = chrome.ChromeDriver_0;
        Navigate(chrome, "https://www.facebook.com/me", 4);
        chrome.DismissFacebookPopups();

        // 1. Open 3 dots menu
        var threeDotsBtns = driver.FindElements(By.XPath("//div[@aria-label='Xem thêm' or @aria-label='More' or contains(@aria-label, 'tùy chọn trang cá nhân') or contains(@aria-label, 'Profile settings')][@role='button'] | //div[@role='button'][.//*[name()='svg'] and (contains(@aria-label, 'Xem thêm') or contains(@aria-label, 'More'))]"));
        if (threeDotsBtns.Count == 0 || !ClickElement(driver, threeDotsBtns[0]))
        {
            return ErrorJson("profile_menu_button_not_found");
        }
        Sleep(1.5);

        // 2. Click Professional mode menuitem
        var menuItems = driver.FindElements(By.XPath("//div[@role='menuitem'][.//*[contains(text(), 'chế độ chuyên nghiệp') or contains(text(), 'Professional mode') or contains(text(), 'professional mode')]]"));
        if (menuItems.Count == 0 || !ClickElement(driver, menuItems[0]))
        {
            return ErrorJson("professional_mode_menuitem_not_found");
        }
        Sleep(2.0);

        // 3. Confirm inside dialog (Turn on / Turn off)
        string btnText = isEnable ? "Bật" : "Tắt";
        string btnTextEn = isEnable ? "Turn on" : "Turn off";
        var actionBtns = driver.FindElements(By.XPath($"//div[@role='dialog']//div[@role='button'][.//*[contains(text(), '{btnText}') or contains(text(), '{btnTextEn}') or contains(text(), 'Tiếp tục') or contains(text(), 'Continue')]]"));
        if (actionBtns.Count == 0 || !ClickElement(driver, actionBtns[0]))
        {
            return ErrorJson("professional_mode_confirm_not_found");
        }
        Sleep(3.0);

        return SuccessJson();
    }
    #endregion

    #region Helper Methods
    public static Dictionary<string, string> ParseParams(string paramJson)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(paramJson))
            return dict;

        try
        {
            string trimmed = paramJson.Trim();
            if (trimmed.StartsWith("["))
            {
                var arr = JArray.Parse(trimmed);
                foreach (var item in arr)
                {
                    string name = item["name"]?.ToString();
                    string val = item["value"]?.ToString();
                    if (!string.IsNullOrEmpty(name))
                    {
                        dict[name] = val ?? "";
                    }
                }
            }
            else if (trimmed.StartsWith("{"))
            {
                var obj = JObject.Parse(trimmed);
                foreach (var prop in obj.Properties())
                {
                    dict[prop.Name] = prop.Value?.ToString() ?? "";
                }
            }
            else
            {
                dict["value"] = trimmed;
                dict["image"] = trimmed;
            }
        }
        catch { }
        return dict;
    }

    private static string GetParam(Dictionary<string, string> dict, params string[] keys)
    {
        if (dict == null || keys == null) return "";
        foreach (var k in keys)
        {
            if (dict.ContainsKey(k) && !string.IsNullOrEmpty(dict[k]))
            {
                return dict[k].Trim();
            }
        }
        return "";
    }

    private static void Navigate(Chrome chrome, string url, int waitSeconds = 3)
    {
        chrome.method_12(url, FC3A841F: true);
        Sleep(waitSeconds);
    }

    private static void Sleep(double seconds)
    {
        Thread.Sleep((int)(seconds * 1000));
    }

    private static bool ClickElement(ChromeDriver driver, IWebElement element)
    {
        if (element == null) return false;
        try
        {
            element.Click();
            return true;
        }
        catch
        {
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'}); arguments[0].click();", element);
                return true;
            }
            catch
            {
                try
                {
                    new Actions(driver).MoveToElement(element).Click().Perform();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }

    private static void JsSetInputValue(ChromeDriver driver, IWebElement element, string value)
    {
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0];
                var val = arguments[1];
                el.focus();
                var setter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value') ?
                             Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set : null;
                if (setter) {
                    setter.call(el, val);
                } else {
                    el.value = val;
                }
                el.dispatchEvent(new Event('input', { bubbles: true }));
                el.dispatchEvent(new Event('change', { bubbles: true }));
            ", element, value ?? "");
        }
        catch
        {
            try
            {
                element.Clear();
                element.SendKeys(value ?? "");
            }
            catch { }
        }
    }

    private static bool HandleReauth(Chrome chrome, string password)
    {
        try
        {
            var driver = chrome.ChromeDriver_0;
            if (driver == null) return false;
            if (string.IsNullOrEmpty(password))
            {
                password = chrome.C234EEAA;
            }
            if (string.IsNullOrEmpty(password)) return false;

            var pwdInputs = driver.FindElements(By.CssSelector("input[type='password']"));
            if (pwdInputs.Count == 1)
            {
                var input = pwdInputs[0];
                if (input.Displayed && input.Enabled)
                {
                    JsSetInputValue(driver, input, password);
                    Sleep(0.5);

                    var buttons = driver.FindElements(By.XPath("//div[@role='button'][.//*[contains(text(), 'Tiếp tục') or contains(text(), 'Continue') or contains(text(), 'Xác nhận') or contains(text(), 'Confirm') or contains(text(), 'Gửi') or contains(text(), 'Submit')]] | //button[@type='submit']"));
                    foreach (var btn in buttons)
                    {
                        if (btn.Displayed && btn.Enabled)
                        {
                            ClickElement(driver, btn);
                            Sleep(2.0);
                            return true;
                        }
                    }
                }
            }
        }
        catch { }
        return false;
    }

    private static bool SelectProfileAccount(ChromeDriver driver)
    {
        try
        {
            var items = driver.FindElements(By.XPath("//div[@role='list']//div[@role='listitem'] | //div[contains(@class, 'x1i10hfl') and @role='button' and .//span[contains(text(), 'Facebook')]]"));
            if (items.Count > 0)
            {
                foreach (var item in items)
                {
                    if (item.Displayed)
                    {
                        ClickElement(driver, item);
                        Sleep(2.0);
                        return true;
                    }
                }
            }
        }
        catch { }
        return false;
    }

    private static void UnhideFileInputs(ChromeDriver driver)
    {
        try
        {
            driver.ExecuteScript(@"
                var inputs = document.querySelectorAll('input[type=""file""]');
                for (var i = 0; i < inputs.length; i++) {
                    inputs[i].style.display = 'block';
                    inputs[i].style.visibility = 'visible';
                    inputs[i].style.opacity = '1';
                    inputs[i].style.position = 'fixed';
                    inputs[i].style.top = '0';
                    inputs[i].style.left = '0';
                    inputs[i].style.zIndex = '999999';
                }
            ");
        }
        catch { }
    }

    public static bool IsSuccess(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return false;
        string trimmed = json.Trim();
        if (trimmed.Equals("success", StringComparison.OrdinalIgnoreCase)) return true;
        return trimmed.IndexOf("\"success\":true", StringComparison.OrdinalIgnoreCase) >= 0
            || trimmed.IndexOf("\"success\": true", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static string SuccessJson()
    {
        return "{\"success\": true, \"error\": \"\"}";
    }

    private static string ErrorJson(string error)
    {
        string safeErr = (error ?? "unknown_error").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ");
        return "{\"success\": false, \"error\": \"" + safeErr + "\"}";
    }

    private static string FormatError(string actionName, string error)
    {
        string safeErr = (error ?? "unknown_error").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ");
        switch (actionName)
        {
            case "Rename":
            case "UpAvatarWWW":
            case "UpCoverWWW":
            case "DangStoryWWW":
            case "UnlockProfile":
            case "LockProfile":
            case "ProfessionalMode":
                return "{\"success\": false, \"error\": \"" + safeErr + "\"}";
            default:
                return safeErr;
        }
    }
    #endregion
}
