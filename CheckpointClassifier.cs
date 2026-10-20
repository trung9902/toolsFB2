using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

/// <summary>
/// Các phân loại trạng thái Checkpoint của Facebook.
/// </summary>
public enum CheckpointType
{
    /// <summary>Không phát hiện checkpoint (trang bình thường, đã đăng nhập hoặc trang trống).</summary>
    None,

    /// <summary>Checkpoint 282: Xác minh hình ảnh / Video khuôn mặt / Giấy tờ tùy thân (/checkpoint/1501092823525282).</summary>
    Checkpoint282_PhotoVerify,

    /// <summary>Checkpoint 956: Khóa tài khoản / Khóa két sắt bắt đầu (/checkpoint/828281030927956).</summary>
    Checkpoint956_Lockout,

    /// <summary>Yêu cầu nhập lại mật khẩu hiện tại (re-enter your password / nhập lại mật khẩu).</summary>
    PasswordRequired,

    /// <summary>Yêu cầu nhập mã OTP gửi về Email liên kết (Email OTP).</summary>
    EmailOTP,

    /// <summary>Yêu cầu nhập mã OTP gửi về số điện thoại qua tin nhắn SMS (SMS OTP).</summary>
    SmsOTP,

    /// <summary>Xác thực 2 yếu tố 2FA (Two-Factor Authentication / input approvals_code).</summary>
    TwoFactorAuth,

    /// <summary>Xác thực bên thứ ba Google OAuth (auth_platform/login_with_third_party).</summary>
    GoogleOAuth,

    /// <summary>Tài khoản bị đình chỉ 180 ngày (/accounts/suspended / We suspended your account).</summary>
    AccountSuspended,

    /// <summary>Tài khoản bị vô hiệu hóa hoàn toàn (/checkpoint/disabled / Your account has been disabled).</summary>
    AccountDisabled,

    /// <summary>Checkpoint chưa xác định hoặc dạng bảo mật mới khác.</summary>
    Unknown
}

/// <summary>
/// Module tự động phân loại và xử lý các loại Checkpoint Facebook.
/// </summary>
public static class CheckpointClassifier
{
    /// <summary>
    /// Event thông báo tiến trình xử lý cho giao diện người dùng hoặc logger.
    /// </summary>
    public static event Action<string> OnStatusUpdate;

    #region 1. Classification Engine

    /// <summary>
    /// Phân tích URL và nội dung trang (pageSource) để xác định chính xác loại Checkpoint Facebook.
    /// </summary>
    /// <param name="currentUrl">URL hiện tại của trình duyệt.</param>
    /// <param name="pageSource">Mã nguồn HTML hoặc text hiển thị của trang.</param>
    /// <returns>Giá trị CheckpointType tương ứng.</returns>
    public static CheckpointType Classify(string currentUrl, string pageSource)
    {
        string url = currentUrl ?? string.Empty;
        string src = pageSource ?? string.Empty;

        // Nếu cả URL và pageSource đều rỗng -> Không có checkpoint
        if (string.IsNullOrWhiteSpace(url) && string.IsNullOrWhiteSpace(src))
        {
            return CheckpointType.None;
        }

        // =========================================================================
        // 1. AccountSuspended: Đình chỉ tài khoản 180 ngày
        // URL: /accounts/suspended
        // Keywords: 'We suspended your account', 'Chúng tôi đã đình chỉ tài khoản', '180 days', '180 ngày'
        // =========================================================================
        if (ContainsIgnoreCase(url, "/accounts/suspended") ||
            ContainsIgnoreCase(url, "/account/suspended") ||
            ContainsIgnoreCase(src, "We suspended your account") ||
            ContainsIgnoreCase(src, "Chúng tôi đã đình chỉ tài khoản") ||
            ContainsIgnoreCase(src, "đình chỉ tài khoản của bạn") ||
            ((ContainsIgnoreCase(src, "180 days") || ContainsIgnoreCase(src, "180 ngày")) &&
             (ContainsIgnoreCase(src, "suspended") || ContainsIgnoreCase(src, "đình chỉ") || ContainsIgnoreCase(src, "disagree") || ContainsIgnoreCase(src, "phản đối"))))
        {
            return CheckpointType.AccountSuspended;
        }

        // =========================================================================
        // 2. AccountDisabled: Vô hiệu hóa tài khoản vĩnh viễn
        // URL: /checkpoint/disabled, /checkpoint/block
        // Keywords: 'Your account has been disabled', 'Tài khoản của bạn đã bị vô hiệu hóa', 'Account Disabled'
        // =========================================================================
        if (ContainsIgnoreCase(url, "/checkpoint/disabled") ||
            ContainsIgnoreCase(url, "/checkpoint/block") ||
            ContainsIgnoreCase(src, "Your account has been disabled") ||
            ContainsIgnoreCase(src, "Tài khoản của bạn đã bị vô hiệu hóa") ||
            ContainsIgnoreCase(src, "Tài khoản đã bị vô hiệu hóa") ||
            ContainsIgnoreCase(src, "Tài khoản bị vô hiệu hóa") ||
            ContainsIgnoreCase(src, "Account Disabled") ||
            ContainsIgnoreCase(src, "You can't use Facebook because your account") ||
            ContainsIgnoreCase(src, "Bạn không thể sử dụng Facebook vì tài khoản của bạn"))
        {
            return CheckpointType.AccountDisabled;
        }

        // =========================================================================
        // 3. GoogleOAuth: Luồng đăng nhập trung gian Google OAuth
        // URL: auth_platform/login_with_third_party
        // Keywords: 'login_with_third_party', 'Sign in with Google', 'Đăng nhập bằng Google'
        // =========================================================================
        if (ContainsIgnoreCase(url, "auth_platform/login_with_third_party") ||
            ContainsIgnoreCase(url, "login_with_third_party") ||
            ContainsIgnoreCase(url, "accounts.google.com") ||
            ContainsIgnoreCase(src, "auth_platform/login_with_third_party") ||
            ContainsIgnoreCase(src, "login_with_third_party"))
        {
            return CheckpointType.GoogleOAuth;
        }

        // =========================================================================
        // 4. Checkpoint282_PhotoVerify: Checkpoint 282 xác minh ảnh / video selfie
        // URL: /checkpoint/1501092823525282
        // Keywords: '1501092823525282', 'Tải lên ảnh của chính bạn', 'Take a video of your face', 'video selfie', 'Upload your ID'
        // =========================================================================
        if (ContainsIgnoreCase(url, "1501092823525282") ||
            ContainsIgnoreCase(src, "1501092823525282") ||
            ContainsIgnoreCase(src, "Tải lên ảnh của chính bạn") ||
            ContainsIgnoreCase(src, "Tải ảnh của bạn lên") ||
            ContainsIgnoreCase(src, "Upload a photo of yourself") ||
            ContainsIgnoreCase(src, "Take a video of your face") ||
            ContainsIgnoreCase(src, "Quay video khuôn mặt") ||
            ContainsIgnoreCase(src, "video selfie") ||
            ContainsIgnoreCase(src, "Tải lên giấy tờ tùy thân") ||
            ContainsIgnoreCase(src, "Upload your ID") ||
            ContainsIgnoreCase(src, "chụp ảnh khuôn mặt"))
        {
            return CheckpointType.Checkpoint282_PhotoVerify;
        }

        // =========================================================================
        // 5. Checkpoint956_Lockout: Checkpoint 956 khóa két sắt bắt đầu
        // URL: /checkpoint/828281030927956
        // Keywords: '828281030927956', 'Your account has been locked', 'Tài khoản của bạn đã bị khóa'
        // =========================================================================
        if (ContainsIgnoreCase(url, "828281030927956") ||
            ContainsIgnoreCase(src, "828281030927956") ||
            ContainsIgnoreCase(src, "Your account has been locked") ||
            ContainsIgnoreCase(src, "Tài khoản của bạn đã bị khóa") ||
            ContainsIgnoreCase(src, "Chúng tôi đã khóa tài khoản của bạn") ||
            ContainsIgnoreCase(src, "We locked your account"))
        {
            return CheckpointType.Checkpoint956_Lockout;
        }

        // =========================================================================
        // 6. TwoFactorAuth: Xác thực 2 yếu tố (2FA)
        // Keywords: 'approvals_code' (OTP input name), 'Two-factor authentication', 'Xác thực 2 yếu tố'
        // =========================================================================
        if (ContainsIgnoreCase(src, "approvals_code") ||
            ContainsIgnoreCase(url, "two_step_verification") ||
            ContainsIgnoreCase(url, "two_factor") ||
            ContainsIgnoreCase(url, "checkpoint/login_approvals") ||
            ContainsIgnoreCase(src, "Two-factor authentication") ||
            ContainsIgnoreCase(src, "Xác thực 2 yếu tố") ||
            ContainsIgnoreCase(src, "Xác thực hai yếu tố") ||
            ContainsIgnoreCase(src, "mã từ ứng dụng xác thực") ||
            ContainsIgnoreCase(src, "authenticator app") ||
            ContainsIgnoreCase(src, "code generator") ||
            ContainsIgnoreCase(src, "Trình tạo mã"))
        {
            return CheckpointType.TwoFactorAuth;
        }

        // =========================================================================
        // 7. EmailOTP: Yêu cầu nhập mã OTP gửi về Email
        // URL: recover_method=send_email
        // Keywords: 'we sent a code to your email', 'chúng tôi đã gửi mã đến email', 'recovery_code', 'gửi mã qua email'
        // =========================================================================
        if (ContainsIgnoreCase(url, "recover_method=send_email") ||
            ContainsIgnoreCase(src, "recover_method=send_email") ||
            ContainsIgnoreCase(src, "name=\"recovery_code\"") ||
            ContainsIgnoreCase(src, "id=\"recovery_code_entry\"") ||
            ContainsIgnoreCase(src, "name=\"email_code\"") ||
            ContainsIgnoreCase(src, "gửi mã qua email") ||
            ContainsIgnoreCase(src, "gửi mã đến email") ||
            ContainsIgnoreCase(src, "send code to your email") ||
            ContainsIgnoreCase(src, "send code via email") ||
            ContainsIgnoreCase(src, "chúng tôi đã gửi mã đến email") ||
            ContainsIgnoreCase(src, "we sent a code to your email") ||
            (ContainsIgnoreCase(src, "check your email") && (ContainsIgnoreCase(src, "code") || ContainsIgnoreCase(src, "security"))) ||
            (ContainsIgnoreCase(src, "kiểm tra email") && (ContainsIgnoreCase(src, "mã") || ContainsIgnoreCase(src, "bảo mật"))))
        {
            return CheckpointType.EmailOTP;
        }

        // =========================================================================
        // 8. SmsOTP: Yêu cầu nhập mã OTP gửi về SMS
        // URL: recover_method=send_sms
        // Keywords: 'send code via SMS', 'gửi mã qua SMS', 'tin nhắn văn bản', 'send a text message'
        // =========================================================================
        if (ContainsIgnoreCase(url, "recover_method=send_sms") ||
            ContainsIgnoreCase(src, "recover_method=send_sms") ||
            ContainsIgnoreCase(src, "gửi mã qua SMS") ||
            ContainsIgnoreCase(src, "gửi mã qua tin nhắn SMS") ||
            ContainsIgnoreCase(src, "send code via SMS") ||
            ContainsIgnoreCase(src, "send code to your phone") ||
            ContainsIgnoreCase(src, "gửi mã đến số điện thoại") ||
            ContainsIgnoreCase(src, "tin nhắn văn bản") ||
            ContainsIgnoreCase(src, "send a text message") ||
            ContainsIgnoreCase(src, "mã xác nhận đã gửi đến số điện thoại"))
        {
            return CheckpointType.SmsOTP;
        }

        // =========================================================================
        // 9. PasswordRequired: Yêu cầu nhập lại mật khẩu
        // Keywords: 're-enter your password', 'nhập lại mật khẩu'
        // =========================================================================
        if (ContainsIgnoreCase(src, "re-enter your password") ||
            ContainsIgnoreCase(src, "nhập lại mật khẩu") ||
            ContainsIgnoreCase(src, "xác nhận lại mật khẩu") ||
            ContainsIgnoreCase(src, "vui lòng nhập lại mật khẩu") ||
            ContainsIgnoreCase(src, "please re-enter your password") ||
            ContainsIgnoreCase(src, "nhập mật khẩu để tiếp tục") ||
            ContainsIgnoreCase(src, "enter your password to continue"))
        {
            return CheckpointType.PasswordRequired;
        }

        // =========================================================================
        // 10. Checkpoint Chưa xác định (Unknown): Các checkpoint khác
        // URL chứa /checkpoint/, /login/checkpoint, /challenge/ hoặc các dấu hiệu bảo mật
        // =========================================================================
        if (ContainsIgnoreCase(url, "/checkpoint/") ||
            ContainsIgnoreCase(url, "/login/checkpoint") ||
            ContainsIgnoreCase(url, "/challenge/") ||
            ContainsIgnoreCase(url, "facebook.com/nt/screen/?params=") ||
            ContainsIgnoreCase(src, "id=\"checkpointSubmitButton\"") ||
            ContainsIgnoreCase(src, "id=\"checkpointBottomBar\"") ||
            ContainsIgnoreCase(src, "name=\"verification_method\"") ||
            ContainsIgnoreCase(src, "help us confirm that you own this account") ||
            ContainsIgnoreCase(src, "hãy giúp chúng tôi xác nhận") ||
            ContainsIgnoreCase(src, "bảo vệ tài khoản của bạn") ||
            ContainsIgnoreCase(src, "protect your account"))
        {
            return CheckpointType.Unknown;
        }

        // 11. Trang bình thường, không có checkpoint
        return CheckpointType.None;
    }

    /// <summary>
    /// Overload phân loại Checkpoint trực tiếp từ đối tượng ChromeDriver đang chạy.
    /// </summary>
    /// <param name="driver">Đối tượng ChromeDriver hiện tại.</param>
    /// <returns>Loại Checkpoint xác định được.</returns>
    public static CheckpointType Classify(ChromeDriver driver)
    {
        if (driver == null)
        {
            return CheckpointType.None;
        }

        try
        {
            string url = driver.Url ?? string.Empty;
            string pageSource = driver.PageSource ?? string.Empty;
            return Classify(url, pageSource);
        }
        catch
        {
            return CheckpointType.Unknown;
        }
    }

    #endregion

    #region 2. Auto-Solve Email OTP Engine

    /// <summary>
    /// Tự động đọc mã xác thực OTP 6 số từ email Facebook qua giao thức IMAP (MailKit) và điền vào form trên trình duyệt.
    /// </summary>
    /// <param name="driver">Đối tượng ChromeDriver đang điều khiển phiên duyệt web.</param>
    /// <param name="imapHost">Địa chỉ IMAP server (VD: imap-mail.outlook.com đối với Hotmail/Outlook). Để trống sẽ tự nhận diện theo đuôi email.</param>
    /// <param name="imapPort">Cổng IMAP (mặc định 993 SSL).</param>
    /// <param name="email">Địa chỉ email nhận OTP.</param>
    /// <param name="emailPassword">Mật khẩu của email (hoặc App Password).</param>
    /// <returns>True nếu đọc mã và submit form thành công; False nếu thất bại hoặc timeout.</returns>
    public static bool TryAutoSolveEmailOTP(
        ChromeDriver driver,
        string imapHost,
        int imapPort,
        string email,
        string emailPassword)
    {
        return TryAutoSolveEmailOTP(driver, imapHost, imapPort, email, emailPassword, 60);
    }

    /// <summary>
    /// Tự động đọc mã xác thực OTP 6 số từ email Facebook qua giao thức IMAP (MailKit) và điền vào form với thời gian chờ tùy chỉnh.
    /// </summary>
    /// <param name="driver">Đối tượng ChromeDriver đang điều khiển phiên duyệt web.</param>
    /// <param name="imapHost">Địa chỉ IMAP server (VD: imap-mail.outlook.com). Để trống sẽ tự nhận diện theo đuôi email.</param>
    /// <param name="imapPort">Cổng IMAP (mặc định 993 SSL).</param>
    /// <param name="email">Địa chỉ email nhận OTP.</param>
    /// <param name="emailPassword">Mật khẩu email.</param>
    /// <param name="timeoutSeconds">Thời gian tối đa chờ email gửi về (giây, mặc định 60s).</param>
    /// <returns>True nếu thành công; False nếu thất bại.</returns>
    public static bool TryAutoSolveEmailOTP(
        ChromeDriver driver,
        string imapHost,
        int imapPort,
        string email,
        string emailPassword,
        int timeoutSeconds)
    {
        if (driver == null)
        {
            OnStatusUpdate?.Invoke("[AutoSolveEmailOTP] Lỗi: ChromeDriver không khả dụng (null).");
            return false;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(emailPassword))
        {
            OnStatusUpdate?.Invoke("[AutoSolveEmailOTP] Lỗi: Email hoặc mật khẩu email trống.");
            return false;
        }

        try
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

            // Bước 1: Xử lý màn hình tiền đề (nếu Facebook yêu cầu chọn phương thức nhận mã trước khi hiện ô input)
            HandlePreOtpSelectionScreen(driver, js);

            // Bước 2: Dùng MailKit IMAP đọc mã OTP 6 số từ hộp thư
            OnStatusUpdate?.Invoke($"[AutoSolveEmailOTP] Bắt đầu đọc mã OTP từ hòm thư {email}...");
            string otpCode = ExtractFacebookOtpFromImap(imapHost, imapPort, email, emailPassword, timeoutSeconds);

            if (string.IsNullOrWhiteSpace(otpCode))
            {
                OnStatusUpdate?.Invoke("[AutoSolveEmailOTP] Không lấy được mã OTP 6 chữ số từ Facebook trong thời gian quy định.");
                return false;
            }

            OnStatusUpdate?.Invoke($"[AutoSolveEmailOTP] Đã lấy thành công mã OTP: [{otpCode}]. Đang điền vào form...");

            // Bước 3: Tìm ô input và điền mã OTP vào form
            bool filled = FillOtpCodeIntoForm(driver, js, otpCode);
            if (!filled)
            {
                OnStatusUpdate?.Invoke("[AutoSolveEmailOTP] Không tìm thấy ô nhập mã OTP trên giao diện Facebook.");
                return false;
            }

            Thread.Sleep(1000);

            // Bước 4: Nhấn nút Submit / Tiếp tục / Xác nhận
            bool submitted = SubmitOtpForm(driver, js);
            if (!submitted)
            {
                OnStatusUpdate?.Invoke("[AutoSolveEmailOTP] Không tìm thấy hoặc không thể kích hoạt nút Tiếp tục/Xác nhận.");
                return false;
            }

            Thread.Sleep(2500);

            OnStatusUpdate?.Invoke($"[AutoSolveEmailOTP] Đã hoàn tất nhập và gửi mã OTP [{otpCode}] thành công!");
            return true;
        }
        catch (Exception ex)
        {
            OnStatusUpdate?.Invoke($"[AutoSolveEmailOTP] Lỗi ngoại lệ trong quá trình giải OTP: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sử dụng MailKit IMAP để kết nối hòm thư và trích xuất mã OTP 6 chữ số do Facebook gửi đến.
    /// Facebook gửi email có subject chứa 'FB-' hoặc 'Facebook' với mã 6 chữ số trong subject hoặc body.
    /// </summary>
    /// <param name="imapHost">Host IMAP (VD: imap-mail.outlook.com). Để trống tự động nhận diện.</param>
    /// <param name="imapPort">Port IMAP (mặc định 993).</param>
    /// <param name="email">Email tài khoản.</param>
    /// <param name="emailPassword">Mật khẩu email.</param>
    /// <param name="timeoutSeconds">Thời gian chờ tối đa (giây).</param>
    /// <returns>Mã OTP 6 số nếu tìm thấy; chuỗi rỗng nếu không tìm thấy.</returns>
    public static string ExtractFacebookOtpFromImap(
        string imapHost,
        int imapPort,
        string email,
        string emailPassword,
        int timeoutSeconds = 60)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(emailPassword))
        {
            return string.Empty;
        }

        string resolvedHost = imapHost;
        int resolvedPort = imapPort <= 0 ? 993 : imapPort;

        // Tự động suy luận IMAP server nếu người dùng không truyền vào
        if (string.IsNullOrWhiteSpace(resolvedHost))
        {
            string lower = email.ToLowerInvariant();
            if (lower.EndsWith("@hotmail.com") || lower.EndsWith("@outlook.com") ||
                lower.EndsWith("@live.com") || lower.EndsWith("@msn.com") || lower.EndsWith("@windowslive.com"))
            {
                // IMAP Hotmail mặc định
                resolvedHost = "imap-mail.outlook.com";
            }
            else if (lower.EndsWith("@gmail.com"))
            {
                resolvedHost = "imap.gmail.com";
            }
            else if (lower.EndsWith("@yahoo.com"))
            {
                resolvedHost = "imap.mail.yahoo.com";
            }
            else
            {
                resolvedHost = "imap-mail.outlook.com";
            }
        }

        // Mốc thời gian tìm kiếm: chỉ chấp nhận thư đến trong vòng 10 phút gần nhất
        DateTime searchCutoff = DateTime.UtcNow.AddMinutes(-10);
        int startTick = Environment.TickCount;
        int maxWaitMs = Math.Max(10, timeoutSeconds) * 1000;

        OnStatusUpdate?.Invoke($"[IMAP] Đang kết nối tới máy chủ IMAP {resolvedHost}:{resolvedPort} ({email})...");

        while (Environment.TickCount - startTick < maxWaitMs)
        {
            try
            {
                using (var client = new ImapClient())
                {
                    // Cho phép bỏ qua chứng chỉ SSL nếu chạy qua mạng có proxy / firewall
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    client.Timeout = 12000;

                    SecureSocketOptions socketOptions = (resolvedPort == 993)
                        ? SecureSocketOptions.SslOnConnect
                        : SecureSocketOptions.Auto;

                    client.Connect(resolvedHost, resolvedPort, socketOptions);
                    client.Authenticate(email, emailPassword);

                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadOnly);

                    int count = inbox.Count;
                    if (count > 0)
                    {
                        // Quét tối đa 20 email mới nhất từ count - 1 lùi dần về trước
                        int fetchStart = Math.Max(0, count - 20);
                        var summaries = inbox.Fetch(fetchStart, count - 1,
                            MessageSummaryItems.Envelope | MessageSummaryItems.Flags | MessageSummaryItems.InternalDate);

                        for (int i = summaries.Count - 1; i >= 0; i--)
                        {
                            var summary = summaries[i];
                            DateTime msgTime = (summary.Envelope.Date ?? summary.InternalDate ?? DateTimeOffset.MinValue).UtcDateTime;

                            if (msgTime < searchCutoff && msgTime != DateTime.MinValue)
                            {
                                // Bỏ qua email gửi trước mốc thời gian bắt đầu phiên
                                continue;
                            }

                            string subject = summary.Envelope.Subject ?? string.Empty;
                            string from = summary.Envelope.From?.ToString() ?? string.Empty;

                            // Nhận diện email gửi từ Facebook: subject chứa 'FB-' hoặc 'Facebook', hoặc người gửi là facebookmail.com
                            bool isFacebook =
                                subject.IndexOf("FB-", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                subject.IndexOf("Facebook", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                from.IndexOf("facebookmail.com", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                from.IndexOf("account.meta.com", StringComparison.OrdinalIgnoreCase) >= 0;

                            if (!isFacebook)
                            {
                                continue;
                            }

                            // 1. Kiểm tra mã 6 chữ số trong Subject
                            // VD: "FB-123456 là mã xác nhận Facebook của bạn" hoặc "123456 là mã bảo mật Facebook của bạn"
                            Match mSub = Regex.Match(subject, @"FB-(\d{6})", RegexOptions.IgnoreCase);
                            if (mSub.Success)
                            {
                                string code = mSub.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }

                            mSub = Regex.Match(subject, @"\b(\d{6})\b");
                            if (mSub.Success)
                            {
                                string code = mSub.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }

                            // 2. Tải Body email để trích xuất mã 6 số trong nội dung
                            MimeMessage message = inbox.GetMessage(summary.Index);
                            string body = (message.TextBody ?? string.Empty) + " " + (message.HtmlBody ?? string.Empty);

                            // Mẫu 1: FB-123456
                            Match mBody = Regex.Match(body, @"FB-(\d{6})", RegexOptions.IgnoreCase);
                            if (mBody.Success)
                            {
                                string code = mBody.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }

                            // Mẫu 2: Tiền tố xác nhận + 6 chữ số
                            mBody = Regex.Match(body, @"(?:code|mã|mã xác nhận|security code|mã bảo mật|confirmation code|recovery code)[^\d]{1,30}(\d{6})\b", RegexOptions.IgnoreCase);
                            if (mBody.Success)
                            {
                                string code = mBody.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }

                            // Mẫu 3: Thẻ HTML số lớn (in đậm, font size to)
                            mBody = Regex.Match(body, @"(?:font-size[^>]*>|<strong>|<b>|\s)([0-9]{6})(?:<|\s)");
                            if (mBody.Success)
                            {
                                string code = mBody.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }

                            // Mẫu 4: Mã 6 chữ số độc lập
                            mBody = Regex.Match(body, @"(?<!\d)(\d{6})(?!\d)");
                            if (mBody.Success)
                            {
                                string code = mBody.Groups[1].Value;
                                client.Disconnect(true);
                                return code;
                            }
                        }
                    }

                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                OnStatusUpdate?.Invoke($"[IMAP] Cảnh báo kết nối: {ex.Message}");
            }

            int elapsed = (Environment.TickCount - startTick) / 1000;
            int remaining = timeoutSeconds - elapsed;
            if (remaining > 0)
            {
                OnStatusUpdate?.Invoke($"[IMAP] Đang đợi email mã từ Facebook ({remaining}s còn lại)...");
                Thread.Sleep(3000);
            }
            else
            {
                break;
            }
        }

        return string.Empty;
    }

    #endregion

    #region 3. DOM Automation Helpers

    /// <summary>
    /// Xử lý trường hợp Facebook hiển thị màn hình chọn phương thức nhận mã (ví dụ: chọn radio button Email).
    /// </summary>
    private static void HandlePreOtpSelectionScreen(ChromeDriver driver, IJavaScriptExecutor js)
    {
        try
        {
            string selectEmailScript = @"
                (function() {
                    try {
                        var radios = document.querySelectorAll('input[type=""radio""]');
                        for (var i = 0; i < radios.length; i++) {
                            var r = radios[i];
                            var val = (r.value || '').toLowerCase();
                            var parentText = (r.parentElement ? r.parentElement.innerText : '').toLowerCase();
                            if (val.indexOf('email') >= 0 || val.indexOf('send_email') >= 0 || parentText.indexOf('@') >= 0 || parentText.indexOf('email') >= 0) {
                                if (!r.checked) {
                                    r.click();
                                }
                                return 'selected_radio';
                            }
                        }

                        var labels = document.querySelectorAll('label, [role=""radio""]');
                        for (var j = 0; j < labels.length; j++) {
                            var lbl = labels[j];
                            var txt = (lbl.innerText || '').toLowerCase();
                            if (txt.indexOf('email') >= 0 || txt.indexOf('@') >= 0) {
                                lbl.click();
                                return 'clicked_label';
                            }
                        }
                    } catch(e) {}
                    return 'none';
                })()";

            object res = js.ExecuteScript(selectEmailScript);
            if (res != null && res.ToString() != "none")
            {
                Thread.Sleep(1000);
                SubmitOtpForm(driver, js);
                Thread.Sleep(2500);
            }
        }
        catch { }
    }

    /// <summary>
    /// Điền mã OTP 6 chữ số vào ô nhập trên form Facebook. Hỗ trợ cả single input và split digit inputs.
    /// </summary>
    private static bool FillOtpCodeIntoForm(ChromeDriver driver, IJavaScriptExecutor js, string otpCode)
    {
        try
        {
            // Cách 1: Tiêm JavaScript để cập nhật giá trị và kích hoạt đầy đủ input / change events cho React
            string fillJs = @"
                (function(code) {
                    try {
                        var selectors = [
                            'input[name=""recovery_code""]',
                            'input[id=""recovery_code_entry""]',
                            'input[name=""code""]',
                            'input[name=""email_code""]',
                            'input[name=""code_1""]',
                            'input[name=""approvals_code""]',
                            'input[autocomplete=""one-time-code""]',
                            'input[data-bloks-name=""bk.components.TextInput""]',
                            'input[type=""text""][maxlength=""6""]',
                            'input[type=""number""][maxlength=""6""]',
                            'input[maxlength=""6""]',
                            'input[placeholder*=""code"" i]',
                            'input[placeholder*=""mã"" i]'
                        ];

                        for (var i = 0; i < selectors.length; i++) {
                            var input = document.querySelector(selectors[i]);
                            if (input && input.offsetParent !== null) {
                                input.focus();
                                input.value = code;
                                input.dispatchEvent(new Event('input', { bubbles: true }));
                                input.dispatchEvent(new Event('change', { bubbles: true }));
                                return 'filled_single:' + selectors[i];
                            }
                        }

                        // Kiểm tra nếu là 6 ô nhập riêng biệt (mỗi ô 1 số)
                        var splitInputs = document.querySelectorAll('input[maxlength=""1""], input[data-index]');
                        if (splitInputs.length >= 6 && code.length === 6) {
                            for (var k = 0; k < 6; k++) {
                                splitInputs[k].focus();
                                splitInputs[k].value = code[k];
                                splitInputs[k].dispatchEvent(new Event('input', { bubbles: true }));
                                splitInputs[k].dispatchEvent(new Event('change', { bubbles: true }));
                            }
                            return 'filled_split';
                        }
                    } catch(e) {
                        return 'error:' + e.message;
                    }
                    return 'not_found';
                })(arguments[0]);";

            object res = js.ExecuteScript(fillJs, otpCode);
            if (res != null && (res.ToString().StartsWith("filled_single") || res.ToString() == "filled_split"))
            {
                return true;
            }

            // Cách 2: Fallback qua Selenium native WebDriver
            string[] selectors = new string[]
            {
                "input[name='recovery_code']",
                "input[id='recovery_code_entry']",
                "input[name='code']",
                "input[name='email_code']",
                "input[name='code_1']",
                "input[name='approvals_code']",
                "input[autocomplete='one-time-code']",
                "input[type='text'][maxlength='6']",
                "input[type='number'][maxlength='6']",
                "input[maxlength='6']"
            };

            foreach (var sel in selectors)
            {
                var elements = driver.FindElements(By.CssSelector(sel));
                foreach (var el in elements)
                {
                    if (el.Displayed && el.Enabled)
                    {
                        el.Clear();
                        el.SendKeys(otpCode);
                        return true;
                    }
                }
            }

            // Split inputs fallback bằng Selenium
            var splitList = driver.FindElements(By.CssSelector("input[maxlength='1']"));
            if (splitList.Count >= 6 && otpCode.Length == 6)
            {
                for (int i = 0; i < 6; i++)
                {
                    splitList[i].Clear();
                    splitList[i].SendKeys(otpCode[i].ToString());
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

    /// <summary>
    /// Kích hoạt nút xác nhận/gửi form OTP sau khi đã điền mã.
    /// </summary>
    private static bool SubmitOtpForm(ChromeDriver driver, IJavaScriptExecutor js)
    {
        try
        {
            // 1. Thử click qua JavaScript
            string submitJs = @"
                (function() {
                    try {
                        var btnSelectors = [
                            'button[type=""submit""]',
                            'button[name=""reset_action""]',
                            'button[id=""checkpointSubmitButton""]',
                            'button[name=""submit[Continue]""]',
                            'button[name=""submit[Get Started]""]',
                            'button[name=""submit[Confirm]""]',
                            'button[value=""Continue""]',
                            'button[value=""Tiếp tục""]',
                            'input[type=""submit""]'
                        ];

                        for (var i = 0; i < btnSelectors.length; i++) {
                            var btn = document.querySelector(btnSelectors[i]);
                            if (btn && btn.offsetParent !== null && !btn.disabled) {
                                btn.click();
                                return 'clicked_selector:' + btnSelectors[i];
                            }
                        }

                        var allButtons = document.querySelectorAll('button, div[role=""button""], a[role=""button""]');
                        var targetKeywords = ['tiếp tục', 'continue', 'xác nhận', 'confirm', 'gửi', 'submit', 'bắt đầu', 'get started'];
                        for (var j = 0; j < allButtons.length; j++) {
                            var b = allButtons[j];
                            if (b.offsetParent === null) continue;
                            var txt = (b.innerText || b.getAttribute('aria-label') || '').toLowerCase().trim();
                            for (var k = 0; k < targetKeywords.length; k++) {
                                if (txt === targetKeywords[k] || txt.indexOf(targetKeywords[k]) >= 0) {
                                    b.click();
                                    return 'clicked_text:' + txt;
                                }
                            }
                        }
                    } catch(e) {
                        return 'error:' + e.message;
                    }
                    return 'not_found';
                })()";

            object res = js.ExecuteScript(submitJs);
            if (res != null && res.ToString().StartsWith("clicked_"))
            {
                return true;
            }

            // 2. Fallback qua Selenium XPath
            string[] xpathButtons = new string[]
            {
                "//button[@type='submit']",
                "//button[@id='checkpointSubmitButton']",
                "//button[@name='reset_action']",
                "//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'tiếp tục')]",
                "//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'continue')]",
                "//button[contains(translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'xác nhận')]",
                "//div[@role='button'][contains(., 'Tiếp tục') or contains(., 'Continue') or contains(., 'Xác nhận')]"
            };

            foreach (var xpath in xpathButtons)
            {
                var btns = driver.FindElements(By.XPath(xpath));
                foreach (var b in btns)
                {
                    if (b.Displayed && b.Enabled)
                    {
                        b.Click();
                        return true;
                    }
                }
            }

            // 3. Fallback cuối: Gửi phím Enter vào ô input
            var activeInput = driver.FindElements(By.CssSelector("input[name='recovery_code'], input[id='recovery_code_entry'], input[name='code'], input[type='text'][maxlength='6']"));
            if (activeInput.Count > 0 && activeInput[0].Displayed)
            {
                activeInput[0].SendKeys(Keys.Enter);
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Kiểm tra chuỗi chứa chuỗi con không phân biệt hoa thường một cách tối ưu.
    /// </summary>
    private static bool ContainsIgnoreCase(string source, string value)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(value))
        {
            return false;
        }
        return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    #endregion

    #region 4. Utility & Helper Methods

    /// <summary>
    /// Lấy mô tả chi tiết bằng tiếng Việt của loại Checkpoint.
    /// </summary>
    public static string GetDescription(CheckpointType type)
    {
        switch (type)
        {
            case CheckpointType.None:
                return "Không có Checkpoint (Bình thường / Đã đăng nhập)";
            case CheckpointType.Checkpoint282_PhotoVerify:
                return "Checkpoint 282 (Xác minh ảnh / Video khuôn mặt / Giấy tờ)";
            case CheckpointType.Checkpoint956_Lockout:
                return "Checkpoint 956 (Khóa két sắt Bắt đầu)";
            case CheckpointType.PasswordRequired:
                return "Yêu cầu nhập lại mật khẩu";
            case CheckpointType.EmailOTP:
                return "Yêu cầu mã xác nhận Email (Email OTP)";
            case CheckpointType.SmsOTP:
                return "Yêu cầu mã xác nhận SMS (SMS OTP)";
            case CheckpointType.TwoFactorAuth:
                return "Xác thực 2 yếu tố (2FA / Approvals Code)";
            case CheckpointType.GoogleOAuth:
                return "Xác thực bên thứ ba (Google OAuth)";
            case CheckpointType.AccountSuspended:
                return "Tài khoản bị đình chỉ (180 ngày)";
            case CheckpointType.AccountDisabled:
                return "Tài khoản bị vô hiệu hóa";
            case CheckpointType.Unknown:
            default:
                return "Checkpoint chưa xác định";
        }
    }

    /// <summary>
    /// Kiểm tra xem loại checkpoint này có phải là lỗi chí mạng không thể giải tự động (tài khoản chết / bị vô hiệu hóa / bị đình chỉ).
    /// </summary>
    public static bool IsFatal(CheckpointType type)
    {
        return type == CheckpointType.AccountDisabled || type == CheckpointType.AccountSuspended;
    }

    /// <summary>
    /// Kiểm tra xem loại checkpoint này có yêu cầu nhập mã xác thực (OTP / 2FA) hay không.
    /// </summary>
    public static bool RequiresCode(CheckpointType type)
    {
        return type == CheckpointType.EmailOTP ||
               type == CheckpointType.SmsOTP ||
               type == CheckpointType.TwoFactorAuth;
    }

    #endregion
}
