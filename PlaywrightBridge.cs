using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

public class PlaywrightBridge : IDisposable
{
    private IPlaywright _playwright;
    public string LastError { get; set; } = "";
    private IBrowserContext _context;
    private IPage _page;
    private IFrame _activeFrame;

    public bool IsClosed { get; private set; } = true;
    public int PagesCount => _context?.Pages.Count ?? 0;
    public IPage CurrentPage => _page;
    public IBrowserContext CurrentContext => _context;

    public static T RunSync<T>(Func<Task<T>> func)
    {
        return Task.Run(func).GetAwaiter().GetResult();
    }

    public static void RunSync(Func<Task> func)
    {
        Task.Run(func).GetAwaiter().GetResult();
    }

    public bool Launch(string profilePath, int width = 400, int height = 600, int x = 0, int y = 0,
                        bool headless = false, bool disableImages = false, string userAgent = "",
                        string proxy = "", string binaryLocation = "", double scale = 1.0, bool incognito = false,
                        int windowWidth = 0, int windowHeight = 0, int windowX = 0, int windowY = 0)
    {
        if (windowWidth > 0) width = windowWidth;
        if (windowHeight > 0) height = windowHeight;
        if (windowX > 0) x = windowX;
        if (windowY > 0) y = windowY;

        return RunSync(async () =>
        {
            try
            {
                _playwright = await Playwright.CreateAsync();

                var args = new List<string>
                {
                    "--disable-blink-features=AutomationControlled",
                    "--no-first-run",
                    "--no-default-browser-check",
                    "--mute-audio",
                    $"--window-size={width},{height}",
                    $"--window-position={x},{y}"
                };

                if (scale != 1.0 && scale > 0)
                {
                    args.Add($"--force-device-scale-factor={scale}");
                }

                var options = new BrowserTypeLaunchPersistentContextOptions
                {
                    Headless = headless,
                    Args = args,
                    ViewportSize = ViewportSize.NoViewport
                };

                if (!string.IsNullOrEmpty(binaryLocation) && File.Exists(binaryLocation))
                {
                    options.ExecutablePath = binaryLocation;
                }
                else
                {
                    options.Channel = "chrome";
                }

                if (!string.IsNullOrEmpty(userAgent))
                {
                    options.UserAgent = userAgent;
                }

                if (!string.IsNullOrEmpty(proxy))
                {
                    string cleanProxy = proxy.Trim();
                    string[] parts = cleanProxy.Split(':');
                    if (parts.Length == 2)
                    {
                        options.Proxy = new Proxy { Server = "http://" + cleanProxy };
                    }
                    else if (parts.Length == 4)
                    {
                        options.Proxy = new Proxy
                        {
                            Server = "http://" + parts[0] + ":" + parts[1],
                            Username = parts[2],
                            Password = parts[3]
                        };
                    }
                }

                if (!string.IsNullOrEmpty(profilePath))
                {
                    if (!Directory.Exists(profilePath))
                    {
                        Directory.CreateDirectory(profilePath);
                    }
                    _context = await _playwright.Chromium.LaunchPersistentContextAsync(profilePath, options);
                }
                else
                {
                    string tempDir = Path.Combine(Path.GetTempPath(), "pw_temp_profile_" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(tempDir);
                    _context = await _playwright.Chromium.LaunchPersistentContextAsync(tempDir, options);
                }

                _page = _context.Pages.Count > 0 ? _context.Pages[0] : await _context.NewPageAsync();
                _activeFrame = null;

                // Anti-detection Stealth Scripts
                await _context.AddInitScriptAsync(@"
                    try {
                        Object.defineProperty(navigator, 'webdriver', { get: () => undefined });
                        window.chrome = {
                            runtime: {},
                            app: {},
                            csi: function() {},
                            loadTimes: function() {}
                        };
                        const originalQuery = window.navigator.permissions.query;
                        window.navigator.permissions.query = (parameters) => (
                            parameters.name === 'notifications' ?
                                Promise.resolve({ state: Notification.permission }) :
                                originalQuery(parameters)
                        );
                    } catch(e) {}
                ");

                // Route filtering: Disabling heavy images to save massive RAM & bandwidth
                if (disableImages)
                {
                    await _context.RouteAsync("**/*.{png,jpg,jpeg,webp,gif,svg,ico}", route => route.AbortAsync());
                }

                // Auto accept dialogs / alerts
                _page.Dialog += async (_, dialog) =>
                {
                    try { await dialog.AcceptAsync(); } catch { }
                };

                // Track new tabs/pages
                _context.Page += (_, newPage) =>
                {
                    newPage.Dialog += async (_, dialog) =>
                    {
                        try { await dialog.AcceptAsync(); } catch { }
                    };
                };

                IsClosed = false;
                return true;
            }
            catch (Exception ex)
            {
                Commom.smethod_49("Playwright Launch failed: " + ex.Message);
                IsClosed = true;
                return false;
            }
        });
    }

    public void Goto(string url)
    {
        if (IsClosed || _page == null) return;
        RunSync(async () =>
        {
            try
            {
                await _page.GotoAsync(url, new PageGotoOptions
                {
                    Timeout = 60000,
                    WaitUntil = WaitUntilState.Commit
                });
            }
            catch { }
        });
    }

    public void Reload()
    {
        if (IsClosed || _page == null) return;
        RunSync(async () =>
        {
            try { await _page.ReloadAsync(new PageReloadOptions { Timeout = 30000 }); } catch { }
        });
    }

    public int GoBack()
    {
        if (IsClosed || _page == null) return -2;
        return RunSync(async () =>
        {
            try
            {
                await _page.GoBackAsync(new PageGoBackOptions { Timeout = 30000 });
                return 1;
            }
            catch { return 0; }
        });
    }

    public int Refresh()
    {
        if (IsClosed || _page == null) return -2;
        return RunSync(async () =>
        {
            try
            {
                await _page.ReloadAsync(new PageReloadOptions { Timeout = 30000 });
                return 1;
            }
            catch { return 0; }
        });
    }

    public string GetUrl()
    {
        return _page?.Url ?? "";
    }

    public string GetTitle()
    {
        if (IsClosed || _page == null) return "";
        return RunSync(async () =>
        {
            try { return await _page.TitleAsync(); } catch { return ""; }
        });
    }

    public string GetPageSource()
    {
        if (IsClosed || _page == null) return "";
        return RunSync(async () =>
        {
            try { return await _page.ContentAsync(); } catch { return ""; }
        });
    }

    public object Evaluate(string script, object arg = null)
    {
        if (IsClosed || _page == null || string.IsNullOrWhiteSpace(script)) return null;
        return RunSync(async () =>
        {
            try
            {
                string cleanScript = script.Trim();
                string executableScript;

                if (cleanScript.StartsWith("function") || (cleanScript.StartsWith("(") && cleanScript.EndsWith(")")))
                {
                    executableScript = cleanScript;
                }
                else
                {
                    executableScript = "() => { " + cleanScript + " }";
                }

                if (_activeFrame != null)
                {
                    return await _activeFrame.EvaluateAsync<object>(executableScript, arg);
                }
                return await _page.EvaluateAsync<object>(executableScript, arg);
            }
            catch (Exception ex)
            {
                // Fallback direct eval
                try
                {
                    if (_activeFrame != null) return await _activeFrame.EvaluateAsync<object>(script, arg);
                    return await _page.EvaluateAsync<object>(script, arg);
                }
                catch { return null; }
            }
        });
    }

    public bool Click(string selector, int timeoutMs = 6000)
    {
        if (IsClosed || _page == null) return false;
        return RunSync(async () =>
        {
            try
            {
                string targetSelector = selector;
                if (targetSelector.StartsWith("//") || targetSelector.StartsWith("("))
                {
                    targetSelector = "xpath=" + targetSelector;
                }
                await _page.ClickAsync(targetSelector, new PageClickOptions { Timeout = timeoutMs });
                return true;
            }
            catch
            {
                // Fallback to JS Click
                try
                {
                    var res = await _page.EvaluateAsync<bool>(@"
                        (sel) => {
                            var el = (sel.startsWith('xpath=') || sel.startsWith('//'))
                                ? document.evaluate(sel.replace('xpath=', ''), document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue
                                : document.querySelector(sel);
                            if (el) {
                                el.scrollIntoView({ behavior: 'auto', block: 'center' });
                                el.click();
                                return true;
                            }
                            return false;
                        }
                    ", selector);
                    return res;
                }
                catch { return false; }
            }
        });
    }

    public bool Fill(string selector, string text, int timeoutMs = 6000)
    {
        if (IsClosed || _page == null) return false;
        return RunSync(async () =>
        {
            try
            {
                string targetSelector = selector;
                if (targetSelector.StartsWith("//") || targetSelector.StartsWith("("))
                {
                    targetSelector = "xpath=" + targetSelector;
                }
                await _page.FillAsync(targetSelector, text, new PageFillOptions { Timeout = timeoutMs });
                return true;
            }
            catch
            {
                // Fallback to JS dispatch
                try
                {
                    await _page.EvaluateAsync(@"
                        ([sel, val]) => {
                            var el = (sel.startsWith('xpath=') || sel.startsWith('//'))
                                ? document.evaluate(sel.replace('xpath=', ''), document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue
                                : document.querySelector(sel);
                            if (el) {
                                el.focus();
                                el.value = val;
                                el.dispatchEvent(new Event('input', { bubbles: true }));
                                el.dispatchEvent(new Event('change', { bubbles: true }));
                            }
                        }
                    ", new object[] { selector, text });
                    return true;
                }
                catch { return false; }
            }
        });
    }

    public bool SetInputFiles(string selector, IEnumerable<string> filePaths)
    {
        if (IsClosed || _page == null) return false;
        return RunSync(async () =>
        {
            try
            {
                var files = filePaths.Where(File.Exists).ToArray();
                if (files.Length == 0) return false;

                string targetSelector = selector;
                if (targetSelector.StartsWith("//") || targetSelector.StartsWith("("))
                {
                    targetSelector = "xpath=" + targetSelector;
                }
                await _page.SetInputFilesAsync(targetSelector, files);
                return true;
            }
            catch (Exception ex)
            {
                Commom.smethod_49("Playwright SetInputFiles error: " + ex.Message);
                return false;
            }
        });
    }

    public string GetCookiesString(string domainKeyword = "facebook")
    {
        if (IsClosed || _context == null) return "";
        return RunSync(async () =>
        {
            try
            {
                var cookies = await _context.CookiesAsync();
                var filtered = cookies.Where(c => c.Domain.IndexOf(domainKeyword, StringComparison.OrdinalIgnoreCase) >= 0);
                return string.Join(";", filtered.Select(c => $"{c.Name}={c.Value}")) + ";";
            }
            catch { return ""; }
        });
    }

    public string GetCookie(string name)
    {
        if (IsClosed || _context == null) return null;
        return RunSync(async () =>
        {
            try
            {
                var cookies = await _context.CookiesAsync();
                var c = cookies.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                return c?.Value;
            }
            catch { return null; }
        });
    }

    public void AddCookie(string name, string value, string domain = ".facebook.com", string path = "/")
    {
        if (IsClosed || _context == null) return;
        RunSync(async () =>
        {
            try
            {
                await _context.AddCookiesAsync(new[]
                {
                    new Microsoft.Playwright.Cookie
                    {
                        Name = name,
                        Value = value,
                        Domain = domain,
                        Path = path,
                        Expires = DateTimeOffset.Now.AddDays(30).ToUnixTimeSeconds()
                    }
                });
            }
            catch { }
        });
    }

    public void AddCookies(string cookieString, string domain = ".facebook.com")
    {
        if (string.IsNullOrWhiteSpace(cookieString) || IsClosed || _context == null) return;
        var parts = cookieString.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        var list = new List<Microsoft.Playwright.Cookie>();
        foreach (var p in parts)
        {
            var idx = p.IndexOf('=');
            if (idx > 0)
            {
                string k = p.Substring(0, idx).Trim();
                string v = p.Substring(idx + 1).Trim();
                if (!string.IsNullOrEmpty(k))
                {
                    list.Add(new Microsoft.Playwright.Cookie
                    {
                        Name = k,
                        Value = v,
                        Domain = domain,
                        Path = "/",
                        Expires = DateTimeOffset.Now.AddDays(30).ToUnixTimeSeconds()
                    });
                }
            }
        }
        if (list.Count > 0)
        {
            RunSync(async () =>
            {
                try { await _context.AddCookiesAsync(list); } catch { }
            });
        }
    }

    public void ClearCookies()
    {
        if (IsClosed || _context == null) return;
        RunSync(async () =>
        {
            try { await _context.ClearCookiesAsync(); } catch { }
        });
    }

    public void SwitchToFrame(int frameIndex)
    {
        if (IsClosed || _page == null) return;
        var frames = _page.Frames;
        if (frameIndex >= 0 && frameIndex < frames.Count)
        {
            _activeFrame = frames[frameIndex];
        }
    }

    public void SwitchToMainFrame()
    {
        _activeFrame = null;
    }

    public void CloseCurrentTab()
    {
        if (IsClosed || _context == null) return;
        RunSync(async () =>
        {
            try
            {
                if (_context.Pages.Count > 1)
                {
                    var lastPage = _context.Pages.Last();
                    await lastPage.CloseAsync();
                    _page = _context.Pages.First();
                }
            }
            catch { }
        });
    }

    public void SwitchToFirstTab()
    {
        if (IsClosed || _context == null) return;
        if (_context.Pages.Count > 0)
        {
            _page = _context.Pages.First();
            RunSync(async () => { try { await _page.BringToFrontAsync(); } catch { } });
        }
    }

    public void SwitchToLastTab()
    {
        if (IsClosed || _context == null) return;
        if (_context.Pages.Count > 0)
        {
            _page = _context.Pages.Last();
            RunSync(async () => { try { await _page.BringToFrontAsync(); } catch { } });
        }
    }

    public void Screenshot(string filePath)
    {
        if (IsClosed || _page == null) return;
        RunSync(async () =>
        {
            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                await _page.ScreenshotAsync(new PageScreenshotOptions { Path = filePath });
            }
            catch { }
        });
    }

    public void DeleteCookie(string name)
    {
        if (IsClosed || _context == null) return;
        RunSync(async () =>
        {
            try
            {
                var cookies = (await _context.CookiesAsync()).Where(c => !c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
                await _context.ClearCookiesAsync();
                if (cookies.Count > 0)
                {
                    var pwCookies = cookies.Select(c => new Cookie
                    {
                        Name = c.Name,
                        Value = c.Value,
                        Domain = c.Domain,
                        Path = c.Path,
                        Expires = c.Expires,
                        HttpOnly = c.HttpOnly,
                        Secure = c.Secure,
                        SameSite = c.SameSite
                    }).ToList();
                    await _context.AddCookiesAsync(pwCookies);
                }
            }
            catch { }
        });
    }

    public static string ToDomExpr(string selector)
    {
        if (string.IsNullOrEmpty(selector)) return "null";
        if (selector.StartsWith("//") || selector.StartsWith("("))
        {
            string escapedXpath = selector.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
            return $"(document.evaluate(\"{escapedXpath}\", document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue)";
        }

        string[] array = selector.Split('|');
        string parentSel = array[0].Trim().Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
        int parentIdx = 0;
        string childSel = "";
        int childIdx = 0;

        if (array.Length >= 2)
        {
            int.TryParse(array[1].Trim(), out parentIdx);
        }
        if (array.Length >= 3)
        {
            childSel = array[2].Trim().Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
        }
        if (array.Length >= 4)
        {
            int.TryParse(array[3].Trim(), out childIdx);
        }

        if (string.IsNullOrEmpty(childSel))
        {
            if (array.Length == 1)
            {
                return $"(document.querySelector(\"{parentSel}\"))";
            }
            return $"(document.querySelectorAll(\"{parentSel}\")[{parentIdx}])";
        }
        else
        {
            return $"(document.querySelectorAll(\"{parentSel}\")[{parentIdx}] ? document.querySelectorAll(\"{parentSel}\")[{parentIdx}].querySelectorAll(\"{childSel}\")[{childIdx}] : null)";
        }
    }

    public void AcceptAlert()
    {
        // In Playwright, dialogs are auto-accepted via event handler registered at launch.
    }


    public string GetHtml() => GetPageSource();

    public int ClickSelector(string selector, double timeoutSeconds = 0)
    {
        int ms = timeoutSeconds > 0 ? (int)(timeoutSeconds * 1000) : 6000;
        return Click(selector, ms) ? 1 : 0;
    }

    public bool CheckElementExists(string selector, double timeoutSeconds = 0)
    {
        if (IsClosed || _page == null) return false;
        return RunSync(async () =>
        {
            try
            {
                int timeoutMs = timeoutSeconds > 0 ? (int)(timeoutSeconds * 1000) : 3000;
                string targetSelector = selector;
                if (targetSelector.StartsWith("//") || targetSelector.StartsWith("("))
                {
                    targetSelector = "xpath=" + targetSelector;
                }
                await _page.WaitForSelectorAsync(targetSelector, new PageWaitForSelectorOptions { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
                return true;
            }
            catch
            {
                try
                {
                    var res = await _page.EvaluateAsync<bool>(@"
                        (sel) => {
                            var el = (sel.startsWith('xpath=') || sel.startsWith('//'))
                                ? document.evaluate(sel.replace('xpath=', ''), document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue
                                : document.querySelector(sel);
                            return el !== null;
                        }
                    ", selector);
                    return res;
                }
                catch { return false; }
            }
        });
    }

    public string GetCookies(string domain = "") => GetCookiesString(domain);

    public void NewPage(string url = "")
    {
        if (IsClosed || _context == null) return;
        RunSync(async () =>
        {
            try
            {
                var page = await _context.NewPageAsync();
                _page = page;
                if (!string.IsNullOrEmpty(url))
                {
                    await _page.GotoAsync(url, new PageGotoOptions { Timeout = 30000 });
                }
            }
            catch { }
        });
    }

    public void Dispose()
    {
        if (IsClosed) return;
        IsClosed = true;
        RunSync(async () =>
        {
            try
            {
                if (_context != null)
                {
                    await _context.CloseAsync();
                    _context = null;
                }
                if (_playwright != null)
                {
                    _playwright.Dispose();
                    _playwright = null;
                }
            }
            catch { }
        });
    }
}
