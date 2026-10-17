using System;

internal sealed class FacebookLoginAutofill
{
    private readonly Func<string, bool> isTrusted;
    public bool Attempted { get; private set; }
    public bool TwoFaAttempted { get; private set; }
    private string lastFilledOtp = "";
    private DateTime lastOtpTime = DateTime.MinValue;

    public FacebookLoginAutofill() : this(IsFacebookUrl) { }
    internal FacebookLoginAutofill(Func<string, bool> isTrusted) { this.isTrusted = isTrusted; }

    public string DismissModalsAndAlerts(Chrome browser)
    {
        if (browser == null) return "";
        try
        {
            if (!isTrusted(browser.GetURL())) return "";
            string script = @"
(function() {
    var handled = [];
    try {
        var alertBtns = document.querySelectorAll('button[name*=""This was me""], button[name*=""submit[This was me]""], button[name*=""submit[Continue]""], [role=""button""], button');
        for (var i = 0; i < alertBtns.length; i++) {
            var b = alertBtns[i];
            var name = (b.getAttribute('name') || '').toLowerCase();
            var aria = (b.getAttribute('aria-label') || '').toLowerCase();
            var txt = (b.innerText || '').trim().toLowerCase();
            if (name.indexOf('this was me') !== -1 || aria.indexOf('this was me') !== -1 || txt === 'this was me'
                || aria.indexOf('đúng là tôi') !== -1 || txt === 'đúng là tôi'
                || aria.indexOf('đây là tôi') !== -1 || txt === 'đây là tôi') {
                b.click();
                handled.push('confirmed_this_was_me');
                break;
            }
        }
        var dialogs = document.querySelectorAll('[role=""dialog""], [data-dialog=""1""]');
        for (var j = 0; j < dialogs.length; j++) {
            var d = dialogs[j];
            var dText = (d.innerText || '').toLowerCase();
            if (dText.indexOf('remember password') !== -1 || dText.indexOf('lưu mật khẩu') !== -1 
                || dText.indexOf('click your picture') !== -1 || dText.indexOf('nhấp vào ảnh') !== -1) {
                var dBtns = d.querySelectorAll('[role=""button""], button');
                for (var k = 0; k < dBtns.length; k++) {
                    var btn = dBtns[k];
                    var btnAria = (btn.getAttribute('aria-label') || '').toLowerCase().trim();
                    var btnTxt = (btn.innerText || '').toLowerCase().trim();
                    if (btnAria === 'ok' || btnTxt === 'ok' 
                        || btnAria === 'lưu mật khẩu' || btnTxt === 'lưu mật khẩu'
                        || btnAria === 'not now' || btnTxt === 'not now'
                        || btnAria === 'lúc khác' || btnTxt === 'lúc khác'
                        || btnAria === 'để sau' || btnTxt === 'để sau') {
                        btn.click();
                        handled.push('dismissed_remember_password');
                        break;
                    }
                }
            }
        }
        for (var m = 0; m < dialogs.length; m++) {
            var dlg = dialogs[m];
            var closeBtn = dlg.querySelector('[aria-label=""Close""], [aria-label=""Đóng""], [aria-label=""Not Now""], [aria-label=""Not now""], [aria-label=""Lúc khác""]');
            if (closeBtn) {
                closeBtn.click();
                handled.push('closed_dialog');
            }
        }
        var cookieBtn = document.querySelector('[data-cookiebanner=""accept_button""], [data-testid=""cookie-policy-manage-dialog""] [aria-label]:not([aria-disabled=""true""])');
        if (cookieBtn) {
            cookieBtn.click();
            handled.push('accepted_cookies');
        }
    } catch (e) {
        return 'error: ' + e.message;
    }
    return handled.join(';') || '';
})();";
            object res = browser.ExecuteScript(script);
            if (res != null)
            {
                string action = res.ToString();
                if (action.Contains("confirmed_this_was_me")) return "Đã tự động xác nhận cảnh báo đăng nhập (Đúng là tôi).";
                if (action.Contains("dismissed_remember_password")) return "Đã tự động xử lý popup Lưu mật khẩu Facebook.";
                if (action.Contains("closed_dialog")) return "Đã tự động đóng thông báo Facebook.";
            }
        }
        catch { }
        return "";
    }

    internal static bool IsFacebookUrl(string address)
    {
        Uri uri;
        return Uri.TryCreate(address, UriKind.Absolute, out uri) && uri.Scheme == "https"
            && (uri.Host.Equals("facebook.com", StringComparison.OrdinalIgnoreCase)
                || uri.Host.EndsWith(".facebook.com", StringComparison.OrdinalIgnoreCase));
    }

    public string TryLogin(Chrome browser, string account, string password)
    {
        if (Attempted) return "Đã gửi đăng nhập một lần; đang chờ Facebook. Nếu báo sai thông tin, hãy kiểm tra dữ liệu tài khoản.";
        if (!isTrusted(browser.GetURL())) return "Chờ trang đăng nhập Facebook.";
        if (string.IsNullOrWhiteSpace(account) || string.IsNullOrEmpty(password))
            return "Thiếu UID/email hoặc mật khẩu trong dòng tài khoản. Bổ sung dữ liệu rồi chạy lại.";

        bool hasEmail = browser.D7A424AE("input[name='email'],input[name='login'],input[autocomplete='username'],input[type='email'],#m_login_email");
        bool hasPass = browser.D7A424AE("input[name='pass'],input[type='password'],#m_login_password");
        if (!hasEmail || !hasPass) return "Đang chờ ô tài khoản và mật khẩu Facebook...";

        bool hasSubmit = browser.D7A424AE("button[name='login'],button[type='submit'],input[type='submit'],[role='button'][aria-label='Log in'],[role='button'][aria-label='Đăng nhập']");
        if (!hasSubmit) return "Chưa tìm thấy nút đăng nhập; bạn có thể bấm trực tiếp trên Facebook.";

        Attempted = true;
        try
        {
            if (!isTrusted(browser.GetURL())) return "Trang đã chuyển hướng; không điền thông tin đăng nhập.";
            browser.method_24("input[name='email'],input[name='login'],input[autocomplete='username'],input[type='email'],#m_login_email", account.Trim());
            browser.method_24("input[name='pass'],input[type='password'],#m_login_password", password);
            if (!isTrusted(browser.GetURL())) return "Trang đã chuyển hướng; không gửi đăng nhập.";
            browser.method_18("button[name='login'],button[type='submit'],input[type='submit'],[role='button'][aria-label='Log in'],[role='button'][aria-label='Đăng nhập']");
            return "Đã điền tài khoản/mật khẩu và bấm đăng nhập. Đang chờ Facebook...";
        }
        catch
        {
            return "Không hoàn tất thao tác đăng nhập. Kiểm tra cửa sổ Facebook hoặc đóng và mở lại profile để thử lại.";
        }
    }

    public string TryFill2FA(Chrome browser, string twoFaSecret)
    {
        if (string.IsNullOrWhiteSpace(twoFaSecret))
        {
            return "Facebook yêu cầu xác thực 2FA nhưng tài khoản chưa có khóa 2FA (cFa2). Vui lòng nhập mã trên trình duyệt.";
        }

        if (!isTrusted(browser.GetURL()))
        {
            return "Chờ trang xác thực Facebook.";
        }

        try
        {
            string continueSelector = "button[id='checkpointSubmitButton'],#checkpointSubmitButton button,button[name='submit[Continue]'],button[name='submit[This was me]'],[role='button'][aria-label='Tiếp tục'],[role='button'][aria-label='Continue'],[role='button'][aria-label='Đây là tôi']";
            string otpSelector = "input[name='approvals_code'],input[id='approvals_code'],input[autocomplete='one-time-code'],input[inputmode='numeric'],input[name='code'],input[placeholder*='code'],input[placeholder*='mã'],input[aria-label*='code'],input[aria-label*='mã']";

            if (browser.D7A424AE(otpSelector))
            {
                if ((DateTime.Now - lastOtpTime).TotalSeconds < 12 && !string.IsNullOrEmpty(lastFilledOtp))
                {
                    return $"Đã gửi mã 2FA ({lastFilledOtp}); đang chờ Facebook xử lý...";
                }

                string otp = Commom.smethod_62(twoFaSecret.Trim().Replace(" ", ""));
                if (string.IsNullOrEmpty(otp))
                {
                    return "Không thể tạo mã OTP từ khóa 2FA. Kiểm tra lại chuỗi bí mật 2FA của tài khoản.";
                }

                browser.method_24(otpSelector, otp);
                lastFilledOtp = otp;
                lastOtpTime = DateTime.Now;
                TwoFaAttempted = true;

                string submitSelector = "button[id='checkpointSubmitButton'],#checkpointSubmitButton button,button[name='submit[Continue]'],button[type='submit'],input[type='submit'],[role='button'][aria-label='Tiếp tục'],[role='button'][aria-label='Continue'],[role='button'][aria-label='Submit'],[role='button'][aria-label='Xác nhận']";
                if (browser.D7A424AE(submitSelector))
                {
                    browser.method_18(submitSelector);
                    return $"Đã tự động lấy mã 2FA ({otp}) và bấm xác nhận. Đang chờ Facebook...";
                }
                else
                {
                    browser.method_14($"var el = document.querySelector(\"{otpSelector}\"); if (el) el.dispatchEvent(new KeyboardEvent('keydown', {{ key: 'Enter', keyCode: 13, bubbles: true }}));");
                    return $"Đã tự động lấy mã 2FA ({otp}) và gửi phím Enter. Đang chờ Facebook...";
                }
            }
            else if (browser.D7A424AE(continueSelector))
            {
                browser.method_18(continueSelector);
                return "Đã tự động bấm Tiếp tục trên màn hình xác thực Facebook.";
            }

            return "Facebook yêu cầu xác thực 2FA. Đang tìm ô nhập mã OTP...";
        }
        catch
        {
            return "Đang chờ hoàn tất xác thực 2FA trên trình duyệt...";
        }
    }
}
