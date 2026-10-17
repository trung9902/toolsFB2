using System;
using System.Linq;
using OpenQA.Selenium;

internal sealed class FacebookLoginAutofill
{
    private readonly Func<string, bool> isTrusted;
    public bool Attempted { get; private set; }
    public bool TwoFaAttempted { get; private set; }
    private string lastFilledOtp = "";
    private DateTime lastOtpTime = DateTime.MinValue;

    public FacebookLoginAutofill() : this(IsFacebookUrl) { }
    internal FacebookLoginAutofill(Func<string, bool> isTrusted) { this.isTrusted = isTrusted; }

    internal static bool IsFacebookUrl(string address)
    {
        Uri uri;
        return Uri.TryCreate(address, UriKind.Absolute, out uri) && uri.Scheme == "https"
            && (uri.Host.Equals("facebook.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.EndsWith(".facebook.com", StringComparison.OrdinalIgnoreCase));
    }

    public string TryLogin(IWebDriver driver, string account, string password)
    {
        if (Attempted) return "Đã gửi đăng nhập một lần; đang chờ Facebook. Nếu báo sai thông tin, hãy kiểm tra dữ liệu tài khoản.";
        if (!isTrusted(driver.Url)) return "Chờ trang đăng nhập Facebook.";
        if (string.IsNullOrWhiteSpace(account) || string.IsNullOrEmpty(password))
            return "Thiếu UID/email hoặc mật khẩu trong dòng tài khoản. Bổ sung dữ liệu rồi chạy lại.";

        var login = driver.FindElements(By.CssSelector("input[name='email'],input[name='login'],input[autocomplete='username'],input[type='email'],#m_login_email"))
            .FirstOrDefault(e => e.Displayed && e.Enabled);
        var secret = driver.FindElements(By.CssSelector("input[name='pass'],input[type='password'],#m_login_password"))
            .FirstOrDefault(e => e.Displayed && e.Enabled);
        if (login == null || secret == null) return "Đang chờ ô tài khoản và mật khẩu Facebook...";

        ISearchContext scope = secret.FindElements(By.XPath("ancestor::form[1]")).FirstOrDefault();
        if (scope == null) scope = driver;
        var submit = scope.FindElements(By.CssSelector("button[name='login'],button[type='submit'],input[type='submit'],[role='button'][aria-label='Log in'],[role='button'][aria-label='Đăng nhập']"))
            .FirstOrDefault(e => e.Displayed && e.Enabled);
        if (submit == null) return "Chưa tìm thấy nút đăng nhập; bạn có thể bấm trực tiếp trên Facebook.";
        // One attempt per opened profile, including a click whose response is interrupted.
        Attempted = true;
        try
        {
            if (!isTrusted(driver.Url)) return "Trang đã chuyển hướng; không điền thông tin đăng nhập.";
            login.Clear();
            login.SendKeys(account.Trim());
            secret.Clear();
            secret.SendKeys(password);
            if (!isTrusted(driver.Url)) return "Trang đã chuyển hướng; không gửi đăng nhập.";
            submit.Click();
            return "Đã điền tài khoản/mật khẩu và bấm đăng nhập. Đang chờ Facebook...";
        }
        catch (WebDriverException)
        {
            return "Không hoàn tất thao tác đăng nhập. Kiểm tra cửa sổ Facebook hoặc đóng và mở lại profile để thử lại.";
        }
    }

    public string TryFill2FA(IWebDriver driver, string twoFaSecret)
    {
        if (string.IsNullOrWhiteSpace(twoFaSecret))
        {
            return "Facebook yêu cầu xác thực 2FA nhưng tài khoản chưa có khóa 2FA (cFa2). Vui lòng nhập mã trên trình duyệt.";
        }

        if (!isTrusted(driver.Url))
        {
            return "Chờ trang xác thực Facebook.";
        }

        try
        {
            // First check if there's a continue button for post-2FA (e.g. "Save Browser" / "Lưu trình duyệt")
            var continueBtn = driver.FindElements(By.CssSelector(
                "button[id='checkpointSubmitButton'],#checkpointSubmitButton button,button[name='submit[Continue]'],button[name='submit[This was me]'],[role='button'][aria-label='Tiếp tục'],[role='button'][aria-label='Continue'],[role='button'][aria-label='Đây là tôi']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);

            // Find 2FA OTP input field
            var otpInput = driver.FindElements(By.CssSelector(
                "input[name='approvals_code'],input[id='approvals_code'],input[autocomplete='one-time-code'],input[inputmode='numeric'],input[name='code'],input[placeholder*='code'],input[placeholder*='mã'],input[aria-label*='code'],input[aria-label*='mã']"))
                .FirstOrDefault(e => e.Displayed && e.Enabled);

            if (otpInput != null)
            {
                // Only fill once every 12 seconds to avoid spamming if OTP is still being processed
                if ((DateTime.Now - lastOtpTime).TotalSeconds < 12 && !string.IsNullOrEmpty(lastFilledOtp))
                {
                    return $"Đã gửi mã 2FA ({lastFilledOtp}); đang chờ Facebook xử lý...";
                }

                string otp = Commom.smethod_62(twoFaSecret.Trim().Replace(" ", ""));
                if (string.IsNullOrEmpty(otp))
                {
                    return "Không thể tạo mã OTP từ khóa 2FA. Kiểm tra lại chuỗi bí mật 2FA của tài khoản.";
                }

                otpInput.Clear();
                otpInput.SendKeys(otp);
                lastFilledOtp = otp;
                lastOtpTime = DateTime.Now;
                TwoFaAttempted = true;

                // Find submit button
                var submit = driver.FindElements(By.CssSelector(
                    "button[id='checkpointSubmitButton'],#checkpointSubmitButton button,button[name='submit[Continue]'],button[type='submit'],input[type='submit'],[role='button'][aria-label='Tiếp tục'],[role='button'][aria-label='Continue'],[role='button'][aria-label='Submit'],[role='button'][aria-label='Xác nhận']"))
                    .FirstOrDefault(e => e.Displayed && e.Enabled);

                if (submit != null)
                {
                    submit.Click();
                    return $"Đã tự động lấy mã 2FA ({otp}) và bấm xác nhận. Đang chờ Facebook...";
                }
                else
                {
                    // Fallback: try pressing Enter in the OTP field
                    otpInput.SendKeys(Keys.Enter);
                    return $"Đã tự động lấy mã 2FA ({otp}) và gửi phím Enter. Đang chờ Facebook...";
                }
            }
            else if (continueBtn != null)
            {
                // On checkpoint continue screens (like "Save browser" or "Someone tried to log in")
                continueBtn.Click();
                return "Đã tự động bấm Tiếp tục trên màn hình xác thực Facebook.";
            }

            return "Facebook yêu cầu xác thực 2FA. Đang tìm ô nhập mã OTP...";
        }
        catch (WebDriverException)
        {
            return "Đang chờ hoàn tất xác thực 2FA trên trình duyệt...";
        }
    }
}
