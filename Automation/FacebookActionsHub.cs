using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

public static class FacebookActionsHub
{
    private static readonly object _clipboardLock = new object();
    private static readonly Random _rand = new Random();

    /// <summary>
    /// Static entry point for all native Selenium Facebook actions.
    /// Handles reaction, comment, share, follow, page like, messaging, and post deletion.
    /// Never throws an unhandled exception.
    /// </summary>
    public static string Execute(Chrome chrome, string actionName, string paramJson)
    {
        if (chrome == null || chrome.ChromeDriver_0 == null)
        {
            return ResultJson(false, "Chrome instance or ChromeDriver is not initialized.");
        }

        try
        {
            seenAccount = chrome.B4208531 ?? "";
            JObject param = new JObject();
            if (!string.IsNullOrWhiteSpace(paramJson))
            {
                try
                {
                    var token = JToken.Parse(paramJson);
                    if (token is JArray arr)
                    {
                        foreach (var item in arr)
                        {
                            string name = item["name"]?.ToString() ?? "";
                            string val = item["value"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(name))
                            {
                                param[name] = val;
                            }
                        }
                    }
                    else if (token is JObject obj)
                    {
                        param = obj;
                    }
                }
                catch
                {
                    // paramJson may be plain text or non-object; continue with empty object
                }
            }

            string act = (actionName ?? "").Trim().ToLowerInvariant();
            switch (act)
            {
                // Reaction actions
                case "reactionwww":
                case "reaction":
                    return ReactionWWW(chrome, param);
                case "reactionmfb":
                    return ReactionMfb(chrome, param);
                case "reactionmbasic":
                    return ReactionMbasic(chrome, param);

                // Comment actions
                case "commentwww":
                case "comment":
                    return CommentWWW(chrome, param);
                case "commentmfb":
                    return CommentMfb(chrome, param);
                case "commentmbasic":
                    return CommentMbasic(chrome, param);

                // Share actions
                case "sharewallwww":
                case "sharewall":
                case "share":
                    return ShareWallWWW(chrome, param);
                case "sharewallmfb":
                    return ShareWallMfb(chrome, param);
                case "sharewallmbasic":
                    return ShareWallMbasic(chrome, param);
                case "sharemesswww":
                case "sharemess":
                    return ShareMessWWW(chrome, param);

                // Profile / Page actions
                case "followwww":
                case "follow":
                    return FollowWWW(chrome, param);
                case "likepagewww":
                case "likepage":
                    return LikePageWWW(chrome, param);

                // Direct message UID
                case "nhantinuidwww":
                case "nhantinuid":
                case "nhantin":
                    return NhanTinUidWWW(chrome, param);

                // Post deletion
                case "deletepost":
                case "deletepostwww":
                    return DeletePost(chrome, param);

                case "savelogininfo":
                    return SaveLoginInfoWWW(chrome);

                // Comment like
                case "likecomment":
                case "likecommentwww":
                    return LikeCommentWWW(chrome, param);

                // Known names that are called by the UI but have no implementation yet
                case "activepageprofile":
                case "addframeavatarwww":
                case "cancreatesubprofile":
                case "getngaytaowww":
                case "getpageprofile2":
                case "linkinstagram":
                case "unlinkinstagram":
                case "privateinfo":
                case "publicpost":
                case "removeadminpagepro5":
                case "shareadminpagepro5":
                case "sharemessmbasic":
                case "sharemessmfb":
                case "screenshottobase64":
                case "xoathietbitincay":
                case "removephone":
                case "addemail":
                case "addemail2":
                case "upcovermbasic":
                    Commom.Log("Action not implemented: " + actionName);
                    return "";

                default:
                    if (act.StartsWith("crawlpost") || act.StartsWith("gettoken"))
                    {
                        Commom.Log("Action not implemented: " + actionName);
                        return "";
                    }
                    return ResultJson(false, "Unknown action name: " + act);
            }
        }
        catch (Exception ex)
        {
            return ResultJson(false, "Exception in FacebookActionsHub.Execute: " + ex.Message);
        }
    }

    #region Reaction Actions

    /// <summary>
    /// Handles Reactions on Facebook Desktop WWW.
    /// If reaction is Like, clicks directly or via Actions.
    /// If other reaction, hovers 1-1.5s on Like button, waits for dock, and clicks target reaction.
    /// </summary>
    private static string ReactionWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string rawType = GetString(param, "reactionType", GetString(param, "type", GetString(param, "reaction", "Like")));
            string reaction = NormalizeReaction(rawType);
            int indexPost = GetInt(param, "indexPost", 0);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));
            bool allowAdsR = GetString(param, "postAds", "").Equals("true", StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            IWebElement post = null;
            for (int pick = 0; pick < 4 && post == null; pick++)
            {
                post = GetPostElementWWW(driver, indexPost, "data-lush-reacted", null, allowAdsR, !reaction.Equals("Like", StringComparison.OrdinalIgnoreCase));
                if (post == null)
                {
                    Commom.Log("ReactionWWW: no unprocessed post visible, scrolling to load more (" + (pick + 1) + "/4)");
                    ScrollDown(driver, 900);
                    Sleep(2.0);
                }
            }
            if (post == null) return ResultJson(false, "No unprocessed post found");
            IWebElement likeBtn = FindLikeButtonInPost(driver, post);
            for (int skipN = 0; skipN < 8 && likeBtn == null && PostAlreadyReacted(driver, post); skipN++)
            {
                MarkPost(driver, post, "data-lush-reacted");
                Commom.Log("ReactionWWW: post already has a reaction -> trying the next post (" + (skipN + 1) + "/8)");
                post = GetPostElementWWW(driver, indexPost, "data-lush-reacted", null, allowAdsR, !reaction.Equals("Like", StringComparison.OrdinalIgnoreCase));
                if (post == null)
                {
                    ScrollDown(driver, 900);
                    Sleep(2.0);
                    post = GetPostElementWWW(driver, indexPost, "data-lush-reacted", null, allowAdsR, !reaction.Equals("Like", StringComparison.OrdinalIgnoreCase));
                }
                if (post == null) return ResultJson(false, "already_reacted");
                likeBtn = FindLikeButtonInPost(driver, post);
            }

            if (likeBtn == null)
            {
                // Fallback: try scrolling down slightly to lazy-load feed and search again
                ScrollDown(driver, 500);
                Sleep(1.2);
                post = GetPostElementWWW(driver, indexPost, "data-lush-reacted", null, allowAdsR, !reaction.Equals("Like", StringComparison.OrdinalIgnoreCase));
                likeBtn = FindLikeButtonInPost(driver, post);
            }

            if (likeBtn == null)
            {
                Commom.Log("ReactionWWW: Like button not found");
                return ResultJson(false, "Could not find Like/Reaction button in post index " + indexPost);
            }

            string stateBefore = ReactionState(driver, post);
            bool reactedBefore = PostAlreadyReacted(driver, post);
            if (PerformReaction(driver, likeBtn, reaction))
            {
                Sleep(0.8);
                string stateAfter = ReactionState(driver, post);
                bool applied = stateAfter != stateBefore || (!reactedBefore && PostAlreadyReacted(driver, post));
                if (!applied)
                {
                    Sleep(1.5);
                    stateAfter = ReactionState(driver, post);
                    applied = stateAfter != stateBefore || (!reactedBefore && PostAlreadyReacted(driver, post));
                }
                Commom.Log("ReactionWWW: buttons before=[" + stateBefore + "] after=[" + stateAfter + "] applied=" + applied);
                try { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'start'});", post); Sleep(0.4); } catch { }
                SaveCommentScreenshot(driver, "reaction_" + reaction);
                MarkPost(driver, post, "data-lush-reacted");
                if (!applied)
                {
                    Commom.Log("ReactionWWW: click went through but the reaction did not show on the post -> fail");
                    return ResultJson(false, "reaction not applied");
                }
                // Facebook can silently roll back an optimistic like: look again after a few seconds
                Sleep(3.5);
                bool stillThere = PostAlreadyReacted(driver, post);
                string stateLater = ReactionState(driver, post);
                Commom.Log("ReactionWWW: recheck after 3.5s stillReacted=" + stillThere + " state=[" + stateLater + "]");
                if (!stillThere)
                {
                    Commom.Log("ReactionWWW: reaction was rolled back by Facebook -> fail");
                    return ResultJson(false, "reaction rolled back");
                }
                Commom.Log("ReactionWWW: reacted '" + reaction + "' on a post, url=" + SafeUrl(driver));
                return ResultJson(true);
            }
            Commom.Log("ReactionWWW: click failed (reaction dock never appeared for '" + reaction + "') -> skipping this post");
            MarkPost(driver, post, "data-lush-reacted");
            return ResultJson(false, "Failed to click Like/Reaction button");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ReactionWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Performs Like or hover-to-select reaction (Love, Care, Haha, Wow, Sad, Angry) on a Like button.
    /// </summary>
    public static bool ReactToElement(IWebDriver driver, IWebElement likeBtn, string rawReaction)
    {
        if (driver == null || likeBtn == null) return false;
        return PerformReaction(driver, likeBtn, NormalizeReaction(rawReaction));
    }

    private static bool PerformReaction(IWebDriver driver, IWebElement likeBtn, string reaction)
    {
        if (reaction.Equals("Like", StringComparison.OrdinalIgnoreCase))
        {
            bool clicked = SafeClick(driver, likeBtn);
            Sleep(1.0);
            return clicked;
        }

        // Emotion other than Like: hover for 1.2 - 1.5s to display reaction dock
        SafeHover(driver, likeBtn, 1.3, reaction);

        IWebElement reactionEl = hoverDockEl;
        for (int retry = 0; retry < 5 && reactionEl == null; retry++)
        {
            reactionEl = FindReactionElementInDock(driver, reaction);
            if (reactionEl != null) break;
            Sleep(0.3);
        }

        // Fallback JS hover and search if dock did not appear
        if (reactionEl == null)
        {
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    var b = arguments[0];
                    if (b) {
                        var rect = b.getBoundingClientRect();
                        var cx = rect.left + rect.width / 2;
                        var cy = rect.top + rect.height / 2;
                        var opts = { bubbles: true, cancelable: true, view: window, clientX: cx, clientY: cy };
                        b.dispatchEvent(new MouseEvent('mouseenter', opts));
                        b.dispatchEvent(new MouseEvent('mouseover', opts));
                        b.dispatchEvent(new PointerEvent('pointerover', opts));
                    }
                ", likeBtn);
                Sleep(0.8);
                reactionEl = FindReactionElementInDock(driver, reaction);
            }
            catch { }
        }

        // Live DOM probe showed: clicking the small 'Bày tỏ cảm xúc về bài viết' button just toggles Like, and a hover
        // never opens a dock in this layout. Strategy: Like first, then use the 'Thay đổi cảm xúc Thích' button
        // that appears after the Like to open the picker.
        if (reactionEl == null)
        {
            try
            {
                bool liked = SafeClick(driver, likeBtn);
                Sleep(1.2);
                Commom.Log("PerformReaction: liked first (" + liked + "), now looking for 'Thay đổi cảm xúc' button");
                IWebElement changeBtn = null;
                for (int w = 0; w < 6 && changeBtn == null; w++)
                {
                    changeBtn = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                        var b = arguments[0]; var node = b;
                        for (var up = 0; up < 7 && node; up++) {
                            var cands = node.querySelectorAll('[role=""button""][aria-label]');
                            for (var i = 0; i < cands.length; i++) {
                                var a = (cands[i].getAttribute('aria-label') || '').normalize('NFC').toLowerCase();
                                if (/^thay đổi cảm xúc/.test(a) || /^change .*reaction/.test(a)) {
                                    var r = cands[i].getBoundingClientRect(); if (r.width > 0 && r.height > 0) return cands[i];
                                }
                            }
                            node = node.parentElement;
                        }
                        return null;", likeBtn) as IWebElement;
                    if (changeBtn == null) Sleep(0.5);
                }
                if (changeBtn != null)
                {
                    Commom.Log("PerformReaction: change-reaction button '" + changeBtn.GetAttribute("aria-label") + "' found");
                    SafeHover(driver, changeBtn, 1.2, reaction);
                    reactionEl = hoverDockEl ?? FindReactionElementInDock(driver, reaction);
                    if (reactionEl == null)
                    {
                        SafeClick(driver, changeBtn);
                        Sleep(1.2);
                        reactionEl = FindReactionElementInDock(driver, reaction);
                    }
                }
                else Commom.Log("PerformReaction: no 'Thay đổi cảm xúc' button after Like");
            }
            catch (Exception ex) { Commom.Log("PerformReaction change-reaction error: " + ex.Message); }
        }

        if (reactionEl != null)
        {
            bool ok = SafeClick(driver, reactionEl);
            Sleep(1.0);
            return ok;
        }

        // Do not silently fallback to Like when a non-Like reaction was requested
        return false;
    }

    /// <summary>
    /// Handles Reactions on Facebook Mobile Web (m.facebook.com).
    /// </summary>
    private static string ReactionMfb(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string rawType = GetString(param, "reactionType", GetString(param, "type", GetString(param, "reaction", "Like")));
            string reaction = NormalizeReaction(rawType);
            string reactionCode = GetReactionCode(reaction);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://m.facebook.com/" + postId);

            if (reaction.Equals("Like", StringComparison.OrdinalIgnoreCase))
            {
                var likeBtn = FindElementByMultipleSelectors(driver,
                    "a[data-uri*='like.php']",
                    "a[href*='/like.php']",
                    "[role='button'][aria-label*='Like']",
                    "[role='button'][aria-label*='Thích']");
                if (likeBtn == null)
                {
                    likeBtn = FindElementByText(driver, null, new[] { "Thích", "Like" }, "a");
                }
                if (likeBtn != null)
                {
                    SafeClick(driver, likeBtn);
                    Sleep(1.5);
                    return ResultJson(true);
                }
            }

            // Open reaction picker
            var pickerLink = FindElementByMultipleSelectors(driver,
                "a[href*='/reactions/picker/']",
                "a[data-uri*='/reactions/picker/']");
            if (pickerLink != null)
            {
                SafeClick(driver, pickerLink);
                Sleep(1.5);

                var targetReaction = FindElementByMultipleSelectors(driver,
                    $"a[href*='reaction_type={reactionCode}']",
                    $"a[data-uri*='reaction_type={reactionCode}']");
                if (targetReaction == null)
                {
                    targetReaction = FindElementByText(driver, null, new[] { reaction }, "a");
                }
                if (targetReaction != null)
                {
                    SafeClick(driver, targetReaction);
                    Sleep(1.5);
                    return ResultJson(true);
                }
            }

            return ResultJson(false, "Could not trigger Reaction on m.facebook.com");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ReactionMfb error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Reactions on Facebook Mbasic (mbasic.facebook.com).
    /// </summary>
    private static string ReactionMbasic(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string rawType = GetString(param, "reactionType", GetString(param, "type", GetString(param, "reaction", "Like")));
            string reaction = NormalizeReaction(rawType);
            string reactionCode = GetReactionCode(reaction);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://mbasic.facebook.com/" + postId);

            if (reaction.Equals("Like", StringComparison.OrdinalIgnoreCase))
            {
                var likeLink = FindElementByMultipleSelectors(driver,
                    "a[href*='/a/like.php']",
                    "a[href*='/like.php']");
                if (likeLink == null)
                {
                    likeLink = FindElementByText(driver, null, new[] { "Thích", "Like" }, "a");
                }
                if (likeLink != null)
                {
                    SafeClick(driver, likeLink);
                    Sleep(1.5);
                    return ResultJson(true);
                }
            }

            // Other reaction: click "Bày tỏ cảm xúc" / "Reactions" link
            var pickerLink = FindElementByMultipleSelectors(driver,
                "a[href*='/reactions/picker/']");
            if (pickerLink == null)
            {
                pickerLink = FindElementByText(driver, null, new[] { "Bày tỏ cảm xúc", "Reactions" }, "a");
            }

            if (pickerLink != null)
            {
                SafeClick(driver, pickerLink);
                Sleep(1.5);

                var targetReaction = FindElementByMultipleSelectors(driver,
                    $"a[href*='reaction_type={reactionCode}']");
                if (targetReaction == null)
                {
                    targetReaction = FindElementByText(driver, null, new[] { reaction }, "a");
                }
                if (targetReaction != null)
                {
                    SafeClick(driver, targetReaction);
                    Sleep(1.5);
                    return ResultJson(true);
                }
            }

            return ResultJson(false, "Could not trigger Reaction on mbasic.facebook.com");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ReactionMbasic error: " + ex.Message);
        }
    }

    #endregion

    #region Comment Actions

    /// <summary>
    /// Handles Comment on Facebook Desktop WWW.
    /// Finds comment box, writes text using clipboard paste, attaches image if specified, and presses Enter.
    /// </summary>
    private static string CommentWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string image = GetString(param, "image", GetString(param, "imagePath", GetString(param, "filePath", "")));
            int indexPost = GetInt(param, "indexPost", 0);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            if (string.IsNullOrEmpty(content) && (string.IsNullOrWhiteSpace(image) || !File.Exists(image)))
            {
                Commom.Log("CommentWWW: empty content and no image");
                return ResultJson(false, "empty content");
            }

            bool noPostScope = GetString(param, "noPostScope", "").Equals("true", StringComparison.OrdinalIgnoreCase);
            bool allowAdsC = GetString(param, "postAds", "").Equals("true", StringComparison.OrdinalIgnoreCase);
            IWebElement post = noPostScope ? null : GetPostElementWWW(driver, indexPost, "data-lush-commented", "data-lush-reacted", allowAdsC);
            if (!noPostScope && post == null)
            {
                Commom.Log("CommentWWW: no unprocessed post found -> not commenting (avoids duplicate comments)");
                return ResultJson(false, "No unprocessed post found");
            }
            IWebElement box;

            if (noPostScope)
            {
                // Page already focused on a single post (Watch/permalink): poll for the comment box, never toggle the panel
                box = PollCommentBoxGlobal(driver, 4.0);
                if (box == null)
                {
                    ScrollDown(driver, 300);
                    Sleep(0.8);
                    box = PollCommentBoxGlobal(driver, 2.0);
                }
            }
            else
            {
                box = FastCommentBox(driver, post);

                if (box == null)
                {
                    // Comment box not open: click the post's own "Comment on ...'s post" button (JS, no implicit-wait delays)
                    string clicked = ClickPostCommentButton(driver, post);
                    Commom.Log("CommentWWW: opened comment area via button '" + clicked + "'");
                    if (string.IsNullOrEmpty(clicked)) DumpPostButtons(driver, post, "comment");
                    for (int w = 0; w < 12 && box == null; w++)
                    {
                        Sleep(0.4);
                        box = FastCommentBox(driver, post);
                    }
                }

                if (box == null)
                {
                    ScrollDown(driver, 300);
                    Sleep(1.0);
                    box = FastCommentBox(driver, post);
                }
            }

            if (box == null)
            {
                string err = noPostScope
                    ? "Could not find comment box on page (noPostScope)"
                    : "Could not find comment box in post index " + indexPost;
                Commom.Log("CommentWWW: " + err);
                return ResultJson(false, err);
            }

            // Input text via STA Clipboard paste
            string snippet = "";
            int occurrencesBefore = 0;
            HashSet<string> idsBefore = new HashSet<string>();
            if (!string.IsNullOrEmpty(content))
            {
                string firstLine = content.Replace("\r", "").Trim().Split('\n')[0].Trim();
                snippet = firstLine.Length > 20 ? firstLine.Substring(0, 20) : firstLine;
                occurrencesBefore = CountTextOnPage(driver, snippet);
                idsBefore = ListCommentIds(driver);
                bool pasted = PasteViaClipboard(driver, box, content);
                Commom.Log("CommentWWW: paste result=" + pasted);
                Sleep(0.5);
                if (!pasted)
                {
                    return ResultJson(false, "Failed to enter comment text into comment box");
                }
            }

            // Attach image if specified
            if (post != null && !string.IsNullOrWhiteSpace(image) && File.Exists(image))
            {
                bool attached = AttachImageToComment(driver, post, image);
                Commom.Log("CommentWWW: attach image result=" + attached);
            }

            // Submit comment via Enter key
            bool enterSent = false;
            try
            {
                box.SendKeys(OpenQA.Selenium.Keys.Enter);
                enterSent = true;
            }
            catch (Exception ex)
            {
                Commom.Log("CommentWWW: Enter failed: " + ex.Message);
            }
            // Wait up to ~4s for the box to clear after Enter; only then treat it as not submitted (avoids double-posting)
            bool stillHasText = false;
            if (enterSent && snippet.Length > 0)
            {
                for (int waitTry = 0; waitTry < 4; waitTry++)
                {
                    Sleep(1.0);
                    stillHasText = ElementContainsText(driver, box, snippet);
                    if (!stillHasText) break;
                }
            }
            else
            {
                Sleep(1.0);
            }

            // Only fall back to a Send button if Enter failed or the text is still sitting in the box
            if (!enterSent || stillHasText)
            {
                Commom.Log("CommentWWW: Enter sent=" + enterSent + ", text still in box=" + stillHasText + " -> trying send button");
                var sendBtn = FindCommentSendButton(driver, box);
                if (sendBtn == null)
                {
                    Commom.Log("CommentWWW: send button not found");
                    return ResultJson(false, "Failed to submit comment: " + (enterSent ? "text still in box and Send button not found" : "Enter failed and Send button not found"));
                }
                bool clicked = SafeClick(driver, sendBtn);
                Commom.Log("CommentWWW: send button click result=" + clicked);
                Sleep(1.0);
                if (!clicked && !enterSent)
                {
                    return ResultJson(false, "Failed to submit comment via Enter or Send button");
                }
                if (snippet.Length > 0 && ElementContainsText(driver, box, snippet))
                {
                    Commom.Log("CommentWWW: text still in box after send button click");
                    return ResultJson(false, "Comment text still in box after submit");
                }
            }

            Sleep(1.5);

            // Verify the comment really appeared on the page (text count grew) and keep a screenshot as evidence
            bool verified = true;
            if (snippet.Length > 0)
            {
                verified = false;
                int occurrencesAfter = 0;
                for (int v = 0; v < 6 && !verified; v++)
                {
                    occurrencesAfter = CountTextOnPage(driver, snippet);
                    verified = occurrencesAfter > occurrencesBefore;
                    if (!verified) Sleep(1.0);
                }
                Commom.Log("CommentWWW: verify occurrences before=" + occurrencesBefore + " after=" + occurrencesAfter + " verified=" + verified + " url=" + SafeUrl(driver));
            }
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(@"var w=document.createTreeWalker(document.body,NodeFilter.SHOW_TEXT,null),n,last=null;while((n=w.nextNode())){if(n.nodeValue.indexOf(arguments[0])!==-1&&n.parentElement&&!n.parentElement.closest('[contenteditable=""true""],[role=""textbox""],textarea'))last=n.parentElement;}if(last)last.scrollIntoView({block:'center'});", snippet);
                Sleep(0.6);
            }
            catch { }
            SaveCommentScreenshot(driver, verified ? "ok" : "unverified");
            if (!verified)
            {
                try { MarkPost(driver, post, "data-lush-commented"); } catch { }
                return ResultJson(false, "Comment was submitted but could not be found on the page (not posted?)");
            }

            try
            {
                if (post != null)
                {
                    bool inDialog = (bool)(((IJavaScriptExecutor)driver).ExecuteScript("var d = arguments[0].closest('[role=\"dialog\"]'); return !!d;", box) ?? false);
                    if (inDialog)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("document.activeElement && document.activeElement.blur(); var c = document.querySelector('[role=\"dialog\"] [aria-label=\"Close\"], [role=\"dialog\"] [aria-label=\"Đóng\"]'); if (c) c.click();");
                        Sleep(0.8);
                    }
                }
            }
            catch { }

            // Extract newly posted comment ID if present
            string commentId = ListCommentIds(driver).FirstOrDefault(id => !idsBefore.Contains(id)) ?? "";
            if (commentId == "") commentId = ExtractCommentId(driver);
            MarkPost(driver, post, "data-lush-commented");
            Commom.Log("CommentWWW: success, commentId=" + commentId);
            return ResultJson(true, commentId: commentId);
        }
        catch (Exception ex)
        {
            Commom.Log("CommentWWW error: " + ex.Message);
            return ResultJson(false, "CommentWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Polls the whole page for a real comment textbox (not search, not chat dock).
    /// </summary>
    private static IWebElement PollCommentBoxGlobal(IWebDriver driver, double seconds)
    {
        int steps = Math.Max(1, (int)(seconds * 1000 / 250));
        for (int i = 0; i < steps; i++)
        {
            var box = FindCommentBoxGlobal(driver);
            if (box != null) return box;
            Thread.Sleep(250);
        }
        return null;
    }

    /// <summary>
    /// Finds a visible comment textbox on the page, preferring aria-labels that mention comment,
    /// excluding search fields and the Messenger/chat dock.
    /// </summary>
    private static IWebElement FindCommentBoxGlobal(IWebDriver driver)
    {
        try
        {
            string js = @"
                var cands = Array.from(document.querySelectorAll('div[role=""textbox""][contenteditable=""true""], div[contenteditable=""true""][data-lexical-editor=""true""]'));
                var good = [];
                for (var i = 0; i < cands.length; i++) {
                    var el = cands[i];
                    var aria = (el.getAttribute('aria-label') || '').toLowerCase();
                    if (el.closest('[role=""search""]')) continue;
                    if (aria.indexOf('search') !== -1 || aria.indexOf('tìm kiếm') !== -1) continue;
                    if (el.closest('[aria-label*=""Messenger"" i], [aria-label*=""Đoạn chat""], [aria-label*=""chat"" i], [data-pagelet*=""ChatTab""], [data-pagelet*=""Chat""]')) continue;
                    if (aria === 'aa' || aria.indexOf('message') !== -1 || aria.indexOf('tin nhắn') !== -1) continue;
                    var r = el.getBoundingClientRect();
                    if (r.width < 20 || r.height < 5) continue;
                    var st = window.getComputedStyle(el);
                    if (st.visibility === 'hidden' || st.display === 'none') continue;
                    good.push(el);
                }
                var pref = ['comment', 'bình luận', 'viết bình luận', 'write a comment'];
                for (var i = 0; i < good.length; i++) {
                    var a = (good[i].getAttribute('aria-label') || '').toLowerCase();
                    for (var j = 0; j < pref.length; j++) if (a.indexOf(pref[j]) !== -1) return good[i];
                }
                return null;
            ";
            return ((IJavaScriptExecutor)driver).ExecuteScript(js) as IWebElement;
        }
        catch (Exception ex)
        {
            Commom.Log("FindCommentBoxGlobal error: " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Finds a submit button scoped to the comment box's own form/container.
    /// Never returns the post action-bar Comment button (which lives outside the form).
    /// </summary>
    private static IWebElement FindCommentSendButton(IWebDriver driver, IWebElement box)
    {
        try
        {
            string js = @"
                var box = arguments[0];
                var container = box.closest('form');
                var strict = !container;
                if (!container) {
                    container = box;
                    for (var k = 0; k < 4 && container.parentElement; k++) container = container.parentElement;
                }
                var labels = strict ? ['send', 'gửi', 'post', 'đăng'] : ['comment', 'bình luận', 'send', 'gửi', 'post', 'đăng'];
                var btns = container.querySelectorAll('[role=""button""][aria-label], [aria-label][tabindex]');
                for (var i = 0; i < btns.length; i++) {
                    var b = btns[i];
                    if (b === box || b.contains(box) || box.contains(b)) continue;
                    if (b.closest('[role=""toolbar""]')) continue;
                    var a = (b.getAttribute('aria-label') || '').toLowerCase();
                    var r = b.getBoundingClientRect();
                    if (r.width < 2 || r.height < 2) continue;
                    for (var j = 0; j < labels.length; j++) {
                        if (a === labels[j] || a.indexOf(labels[j]) === 0) return b;
                    }
                }
                return null;
            ";
            return ((IJavaScriptExecutor)driver).ExecuteScript(js, box) as IWebElement;
        }
        catch (Exception ex)
        {
            Commom.Log("FindCommentSendButton error: " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Likes a comment under a post on Facebook Desktop WWW.
    /// Optional param "content" filters the comment by text; otherwise the first comment is used.
    /// </summary>
    private static string LikeCommentWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            int indexPost = GetInt(param, "indexPost", GetInt(param, "index", 0));
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));
            bool noPostScope = GetString(param, "noPostScope", "").Equals("true", StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            IWebElement post = noPostScope ? null : GetPostElementWWW(driver, indexPost);

            string js = @"
                var root = arguments[0] || document;
                var filter = (arguments[1] || '').toLowerCase().trim();
                var comments = root.querySelectorAll('div[role=""article""] div[role=""article""], div[role=""article""][aria-label^=""Comment by""], div[role=""article""][aria-label^=""Bình luận""]');
                if (!comments.length && root === document) comments = document.querySelectorAll('div[role=""article""][aria-label]');
                var names = ['thích', 'like'];
                for (var i = 0; i < comments.length; i++) {
                    var c = comments[i];
                    if (filter && (c.innerText || '').toLowerCase().indexOf(filter) === -1) continue;
                    var btns = c.querySelectorAll('[role=""button""], span[tabindex], div[tabindex]');
                    for (var j = 0; j < btns.length; j++) {
                        var b = btns[j];
                        var t = (b.innerText || b.textContent || '').trim().toLowerCase();
                        var a = (b.getAttribute('aria-label') || '').trim().toLowerCase();
                        if (names.indexOf(t) === -1 && names.indexOf(a) === -1) continue;
                        if (b.getAttribute('aria-pressed') === 'true') return 'already';
                        var r = b.getBoundingClientRect();
                        if (r.width < 2 || r.height < 2) continue;
                        return b;
                    }
                }
                return null;
            ";

            object res = ((IJavaScriptExecutor)driver).ExecuteScript(js, post, content);
            if (res is string s && s == "already")
            {
                return ResultJson(true, "comment already liked");
            }
            var btn = res as IWebElement;
            if (btn == null)
            {
                Commom.Log("LikeCommentWWW: like button under comments not found");
                return ResultJson(false, "Could not find comment Like button");
            }
            bool clicked = SafeClick(driver, btn);
            Sleep(1.0);
            Commom.Log("LikeCommentWWW: click result=" + clicked);
            return clicked ? ResultJson(true) : ResultJson(false, "Failed to click comment Like button");
        }
        catch (Exception ex)
        {
            Commom.Log("LikeCommentWWW error: " + ex.Message);
            return ResultJson(false, "LikeCommentWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Comment on Facebook Mobile Web (m.facebook.com).
    /// </summary>
    private static string CommentMfb(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string image = GetString(param, "image", GetString(param, "imagePath", ""));
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://m.facebook.com/" + postId);

            var commentInput = FindElementByMultipleSelectors(driver,
                "textarea[name='comment_text']",
                "input[name='comment_text']",
                "div[role='textbox'][contenteditable='true']");

            if (commentInput == null)
            {
                return ResultJson(false, "Could not find comment input on m.facebook.com");
            }

            if (!string.IsNullOrEmpty(content))
            {
                PasteViaClipboard(driver, commentInput, content);
                Sleep(0.5);
            }

            if (!string.IsNullOrWhiteSpace(image) && File.Exists(image))
            {
                var fileInput = FindElementByMultipleSelectors(driver, "input[type='file']");
                if (fileInput != null)
                {
                    fileInput.SendKeys(Path.GetFullPath(image));
                    Sleep(2.5);
                }
            }

            var submitBtn = FindElementByMultipleSelectors(driver,
                "button[type='submit']",
                "input[type='submit']",
                "form[action*='comment'] button");

            if (submitBtn != null)
            {
                SafeClick(driver, submitBtn);
            }
            else
            {
                commentInput.SendKeys(OpenQA.Selenium.Keys.Enter);
            }

            Sleep(2.5);
            string commentId = ExtractCommentId(driver);
            return ResultJson(true, commentId: commentId);
        }
        catch (Exception ex)
        {
            return ResultJson(false, "CommentMfb error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Comment on Facebook Mbasic (mbasic.facebook.com).
    /// </summary>
    private static string CommentMbasic(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string image = GetString(param, "image", GetString(param, "imagePath", ""));
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://mbasic.facebook.com/" + postId);

            var commentArea = FindElementByMultipleSelectors(driver,
                "textarea[name='comment_text']",
                "input[name='comment_text']");

            if (commentArea == null)
            {
                var commentLink = FindElementByMultipleSelectors(driver, "a[href*='comment']");
                if (commentLink != null)
                {
                    SafeClick(driver, commentLink);
                    Sleep(1.5);
                    commentArea = FindElementByMultipleSelectors(driver, "textarea[name='comment_text']", "input[name='comment_text']");
                }
            }

            if (commentArea == null)
            {
                return ResultJson(false, "Could not find comment textarea on mbasic.facebook.com");
            }

            if (!string.IsNullOrEmpty(content))
            {
                commentArea.SendKeys(content);
                Sleep(0.5);
            }

            if (!string.IsNullOrWhiteSpace(image) && File.Exists(image))
            {
                var fileInput = FindElementByMultipleSelectors(driver, "input[type='file']");
                if (fileInput != null)
                {
                    fileInput.SendKeys(Path.GetFullPath(image));
                    Sleep(2.5);
                }
            }

            var submitBtn = FindElementByMultipleSelectors(driver,
                "input[type='submit'][value*='Bình luận']",
                "input[type='submit'][value*='Comment']",
                "input[type='submit'][name='post']",
                "input[type='submit']");

            if (submitBtn != null)
            {
                SafeClick(driver, submitBtn);
                Sleep(2.5);
            }

            string commentId = ExtractCommentId(driver);
            return ResultJson(true, commentId: commentId);
        }
        catch (Exception ex)
        {
            return ResultJson(false, "CommentMbasic error: " + ex.Message);
        }
    }

    #endregion

    #region Share Actions

    /// <summary>
    /// Handles Post Sharing on Facebook Desktop WWW.
    /// Clicks Share button, selects "Chia sẻ ngay" (Share now) or "Chia sẻ lên Bảng feed" (Share to Feed) with optional caption.
    /// </summary>
    private static string ShareWallWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            int indexPost = GetInt(param, "indexPost", 0);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            IWebElement post = GetPostElementWWW(driver, indexPost);
            ISearchContext searchContext = post ?? (ISearchContext)driver;

            var shareBtn = FindElementByMultipleSelectors(searchContext,
                "div[aria-label*='Chia sẻ'][role='button']",
                "div[aria-label*='Share'][role='button']",
                "div[aria-label*='Chia sẻ']",
                "div[aria-label*='Share']");

            if (shareBtn == null)
            {
                shareBtn = FindElementByText(driver, null, new[] { "Chia sẻ", "Share" }, "div");
            }

            if (shareBtn == null)
            {
                return ResultJson(false, "Could not find Share button in post index " + indexPost);
            }

            SafeClick(driver, shareBtn);
            Sleep(1.5);

            // If custom content is provided, prefer "Chia sẻ lên Bảng feed" / "Share to Feed" to open editor dialog
            if (!string.IsNullOrWhiteSpace(content))
            {
                var feedOption = FindElementByText(driver, "div[role='menu'], div[data-pagelet*='Share']",
                    new[] { "Chia sẻ lên Bảng feed", "Chia sẻ lên bảng tin", "Share to Feed", "Share to News Feed" }, "div");

                if (feedOption != null)
                {
                    SafeClick(driver, feedOption);
                    Sleep(1.5);

                    var dialogBox = FindElementByMultipleSelectors(driver,
                        "div[role='dialog'] div[role='textbox'][contenteditable='true']",
                        "div[role='dialog'] [role='textbox']");

                    if (dialogBox != null)
                    {
                        PasteViaClipboard(driver, dialogBox, content);
                        Sleep(0.5);
                    }

                    var postBtn = FindElementByMultipleSelectors(driver,
                        "div[role='dialog'] div[aria-label='Đăng'][role='button']",
                        "div[role='dialog'] div[aria-label='Post'][role='button']",
                        "div[role='dialog'] [aria-label='Đăng']",
                        "div[role='dialog'] [aria-label='Post']");

                    if (postBtn == null)
                    {
                        postBtn = FindElementByText(driver, "div[role='dialog']", new[] { "Đăng", "Post" }, "div");
                    }

                    if (postBtn != null)
                    {
                        SafeClick(driver, postBtn);
                        Sleep(2.5);
                        return ResultJson(true);
                    }
                }
            }

            // Default: try "Chia sẻ ngay" (Share now)
            var shareNowOption = FindElementByText(driver, "div[role='menu'], div[data-pagelet*='Share']",
                new[] { "Chia sẻ ngay", "Share now", "Chia sẻ ngay (Công khai)", "Share now (Public)", "Chia sẻ ngay (Bạn bè)", "Share now (Friends)" }, "div");

            if (shareNowOption != null)
            {
                SafeClick(driver, shareNowOption);
                Sleep(2.5);
                return ResultJson(true);
            }

            // Fallback: try "Chia sẻ lên Bảng feed" and confirm
            var fallbackFeed = FindElementByText(driver, "div[role='menu'], div[data-pagelet*='Share']",
                new[] { "Chia sẻ lên Bảng feed", "Chia sẻ lên bảng tin", "Share to Feed", "Bảng feed" }, "div");

            if (fallbackFeed != null)
            {
                SafeClick(driver, fallbackFeed);
                Sleep(1.5);

                var postBtn = FindElementByMultipleSelectors(driver,
                    "div[role='dialog'] div[aria-label='Đăng'][role='button']",
                    "div[role='dialog'] div[aria-label='Post'][role='button']",
                    "div[role='dialog'] [aria-label='Đăng']",
                    "div[role='dialog'] [aria-label='Post']");

                if (postBtn == null)
                {
                    postBtn = FindElementByText(driver, "div[role='dialog']", new[] { "Đăng", "Post" }, "div");
                }

                if (postBtn != null)
                {
                    SafeClick(driver, postBtn);
                    Sleep(2.5);
                    return ResultJson(true);
                }
            }

            return ResultJson(false, "Could not find valid share option in menu");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ShareWallWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Post Sharing on Facebook Mobile Web (m.facebook.com).
    /// </summary>
    private static string ShareWallMfb(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://m.facebook.com/" + postId);

            var shareLink = FindElementByMultipleSelectors(driver,
                "a[href*='/sharer.php']",
                "a[href*='share.php']",
                "a[data-uri*='share']");

            if (shareLink == null)
            {
                shareLink = FindElementByText(driver, null, new[] { "Chia sẻ", "Share" }, "a");
            }

            if (shareLink == null)
            {
                return ResultJson(false, "Could not find Share link on m.facebook.com");
            }

            SafeClick(driver, shareLink);
            Sleep(1.5);

            if (!string.IsNullOrWhiteSpace(content))
            {
                var msgBox = FindElementByMultipleSelectors(driver, "textarea[name='message']", "textarea[name='comment_text']");
                if (msgBox != null)
                {
                    PasteViaClipboard(driver, msgBox, content);
                    Sleep(0.5);
                }
            }

            var submitBtn = FindElementByMultipleSelectors(driver, "button[type='submit']", "input[type='submit']");
            if (submitBtn != null)
            {
                SafeClick(driver, submitBtn);
                Sleep(2.0);
            }

            return ResultJson(true);
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ShareWallMfb error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Post Sharing on Facebook Mbasic (mbasic.facebook.com).
    /// </summary>
    private static string ShareWallMbasic(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://mbasic.facebook.com/" + postId);

            var shareLink = FindElementByMultipleSelectors(driver,
                "a[href*='/sharer.php']",
                "a[href*='share.php']",
                "a[href*='/mbasic/share']");

            if (shareLink == null)
            {
                shareLink = FindElementByText(driver, null, new[] { "Chia sẻ", "Share" }, "a");
            }

            if (shareLink == null)
            {
                return ResultJson(false, "Could not find Share link on mbasic.facebook.com");
            }

            SafeClick(driver, shareLink);
            Sleep(1.5);

            if (!string.IsNullOrWhiteSpace(content))
            {
                var msgBox = FindElementByMultipleSelectors(driver, "textarea[name='message']", "textarea[name='comment_text']");
                if (msgBox != null)
                {
                    msgBox.SendKeys(content);
                    Sleep(0.5);
                }
            }

            var submitBtn = FindElementByMultipleSelectors(driver, "input[type='submit']");
            if (submitBtn != null)
            {
                SafeClick(driver, submitBtn);
                Sleep(2.0);
            }

            return ResultJson(true);
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ShareWallMbasic error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Post Sharing via Messenger on Facebook Desktop WWW.
    /// </summary>
    private static string ShareMessWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string content = GetString(param, "content", "");
            string receiver = GetString(param, "receiver", GetString(param, "uid", GetString(param, "target", "")));
            int indexPost = GetInt(param, "indexPost", 0);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            IWebElement post = GetPostElementWWW(driver, indexPost);
            ISearchContext searchContext = post ?? (ISearchContext)driver;

            var shareBtn = FindElementByMultipleSelectors(searchContext,
                "div[aria-label*='Chia sẻ'][role='button']",
                "div[aria-label*='Share'][role='button']",
                "div[aria-label*='Chia sẻ']",
                "div[aria-label*='Share']");

            if (shareBtn == null)
            {
                shareBtn = FindElementByText(driver, null, new[] { "Chia sẻ", "Share" }, "div");
            }

            if (shareBtn == null)
            {
                return ResultJson(false, "Could not find Share button in post");
            }

            SafeClick(driver, shareBtn);
            Sleep(1.5);

            var messOption = FindElementByText(driver, "div[role='menu'], div[data-pagelet*='Share']",
                new[] { "Gửi bằng Messenger", "Send in Messenger", "Chia sẻ qua Messenger", "Gửi trong tin nhắn", "Messenger" }, "div");

            if (messOption == null)
            {
                return ResultJson(false, "Could not find Messenger share option in menu");
            }

            SafeClick(driver, messOption);
            Sleep(1.5);

            if (!string.IsNullOrWhiteSpace(receiver))
            {
                var inputReceiver = FindElementByMultipleSelectors(driver,
                    "div[role='dialog'] input[type='text']",
                    "div[role='dialog'] input[placeholder*='Search']",
                    "div[role='dialog'] input[placeholder*='Tìm kiếm']");

                if (inputReceiver != null)
                {
                    inputReceiver.SendKeys(receiver);
                    Sleep(1.5);

                    var firstItem = FindElementByMultipleSelectors(driver,
                        "div[role='dialog'] [role='listbox'] [role='option']",
                        "div[role='dialog'] [role='checkbox']");

                    if (firstItem != null)
                    {
                        SafeClick(driver, firstItem);
                        Sleep(0.5);
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(content))
            {
                var msgBox = FindElementByMultipleSelectors(driver,
                    "div[role='dialog'] [role='textbox'][contenteditable='true']",
                    "div[role='dialog'] [role='textbox']");
                if (msgBox != null)
                {
                    PasteViaClipboard(driver, msgBox, content);
                    Sleep(0.5);
                }
            }

            var sendBtn = FindElementByMultipleSelectors(driver,
                "div[role='dialog'] div[aria-label='Gửi'][role='button']",
                "div[role='dialog'] div[aria-label='Send'][role='button']",
                "div[role='dialog'] [aria-label='Gửi']",
                "div[role='dialog'] [aria-label='Send']");

            if (sendBtn == null)
            {
                sendBtn = FindElementByText(driver, "div[role='dialog']", new[] { "Gửi", "Send" }, "div");
            }

            if (sendBtn != null)
            {
                SafeClick(driver, sendBtn);
                Sleep(2.0);
                return ResultJson(true);
            }

            return ResultJson(false, "Could not find Send button in Messenger share dialog");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "ShareMessWWW error: " + ex.Message);
        }
    }

    #endregion

    #region Profile / Page Actions

    /// <summary>
    /// Handles Following a profile on Facebook Desktop WWW.
    /// Supports English and Vietnamese, handles already-following checks and 3-dots overflow menu.
    /// </summary>
    private static string FollowWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string target = GetString(param, "uid", GetString(param, "url", GetString(param, "target", "")));

            if (!string.IsNullOrEmpty(target))
            {
                if (target.StartsWith("http://") || target.StartsWith("https://"))
                    NavigateIfNeeded(driver, target);
                else
                    NavigateIfNeeded(driver, "https://www.facebook.com/" + target);
                Sleep(2.5);
            }

            string[] followLabels = new[] { "Theo dõi", "Follow" };
            string[] followingLabels = new[] { "Đang theo dõi", "Following" };

            // Already following? exact aria-label on role=button (not inside posts)
            if (FindExactLabelButton(driver, followingLabels) != null)
            {
                Commom.Log("FollowWWW: da theo doi tu truoc, khong tinh la tuong tac moi");
                return ResultJson(false, "already_following");
            }

            // Follow button: exact 'Theo dõi' / 'Follow' on role=button only
            var followBtn = FindExactLabelButton(driver, followLabels);
            if (followBtn != null)
            {
                SafeClick(driver, followBtn);
                if (WaitExactLabelButton(driver, followingLabels, 5.0) != null)
                    return ResultJson(true);
                Commom.Log("FollowWWW: da click Theo doi nhung sau 5s khong thay nut 'Dang theo doi'/'Following'");
                return ResultJson(false, "follow_not_verified");
            }

            // 3 dots menu on profile header: only an EXACT 'Theo dõi'/'Follow' menu item (never 'Bỏ theo dõi'/'Unfollow')
            var moreBtn = FindElementByMultipleSelectors(driver,
                "div[role='main'] div[aria-label*='Xem thêm'][role='button']",
                "div[role='main'] div[aria-label*='More'][role='button']",
                "div[role='main'] div[aria-label*='Hành động khác'][role='button']");

            if (moreBtn != null)
            {
                SafeClick(driver, moreBtn);
                Sleep(1.2);

                var menuFollow = FindExactMenuItem(driver, followLabels);
                if (menuFollow != null)
                {
                    SafeClick(driver, menuFollow);
                    if (WaitExactLabelButton(driver, followingLabels, 5.0) != null)
                        return ResultJson(true);
                    Commom.Log("FollowWWW: da click menu Theo doi nhung khong xac minh duoc 'Dang theo doi'/'Following'");
                    return ResultJson(false, "follow_not_verified");
                }
                try { new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(OpenQA.Selenium.Keys.Escape).Perform(); } catch { }
            }

            Commom.Log("FollowWWW: khong tim thay nut 'Theo doi'/'Follow' (exact aria-label, role=button)");
            return ResultJson(false, "Could not find Follow / Theo dõi button");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "FollowWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Handles Liking a Fanpage on Facebook Desktop WWW.
    /// Supports English and Vietnamese, handles already-liked checks and 3-dots overflow menu.
    /// </summary>
    private static string LikePageWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string target = GetString(param, "pageId", GetString(param, "uid", GetString(param, "url", "")));

            if (!string.IsNullOrEmpty(target))
            {
                if (target.StartsWith("http://") || target.StartsWith("https://"))
                    NavigateIfNeeded(driver, target);
                else
                    NavigateIfNeeded(driver, "https://www.facebook.com/" + target);
                Sleep(2.5);
            }

            string[] likeLabels = new[] { "Thích", "Like" };
            string[] likedLabels = new[] { "Đã thích", "Liked" };

            // Already liked? exact aria-label on role=button (not inside posts)
            if (FindExactLabelButton(driver, likedLabels) != null)
            {
                Commom.Log("LikePageWWW: trang da duoc thich tu truoc, khong tinh la tuong tac moi");
                return ResultJson(false, "already_liked");
            }

            // Like button on Page header: exact 'Thích' / 'Like' on role=button, excluding posts/comments
            var likeBtn = FindExactLabelButton(driver, likeLabels);
            if (likeBtn != null)
            {
                SafeClick(driver, likeBtn);
                if (WaitExactLabelButton(driver, likedLabels, 5.0) != null)
                    return ResultJson(true);
                Commom.Log("LikePageWWW: da click Thich nhung sau 5s khong thay nut 'Da thich'/'Liked'");
                return ResultJson(false, "like_not_verified");
            }

            // 3 dots menu: only an EXACT menu item
            var moreBtn = FindElementByMultipleSelectors(driver,
                "div[role='main'] div[aria-label*='Xem thêm'][role='button']",
                "div[role='main'] div[aria-label*='More'][role='button']");

            if (moreBtn != null)
            {
                SafeClick(driver, moreBtn);
                Sleep(1.2);

                var menuLike = FindExactMenuItem(driver, new[] { "Thích", "Like", "Thích trang", "Like Page" });
                if (menuLike != null)
                {
                    SafeClick(driver, menuLike);
                    if (WaitExactLabelButton(driver, likedLabels, 5.0) != null)
                        return ResultJson(true);
                    Commom.Log("LikePageWWW: da click menu Thich nhung khong xac minh duoc 'Da thich'/'Liked'");
                    return ResultJson(false, "like_not_verified");
                }
                try { new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(OpenQA.Selenium.Keys.Escape).Perform(); } catch { }
            }

            Commom.Log("LikePageWWW: khong tim thay nut 'Thich'/'Like' cua trang (exact aria-label, role=button)");
            return ResultJson(false, "Could not find Like / Thích button on page");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "LikePageWWW error: " + ex.Message);
        }
    }

    /// <summary>
    /// Finds a visible role=button whose aria-label (or innerText when no aria-label) EXACTLY equals one of labels
    /// (case-insensitive). Skips buttons inside posts/comments/dialogs so a post 'Like' is never picked.
    /// </summary>
    private static IWebElement FindExactLabelButton(IWebDriver driver, string[] labels)
    {
        try
        {
            string js = @"
                var root = document.querySelector('div[role=""main""]') || document;
                var labels = String(arguments[0] || '').split('|').map(function(x) { return String(x).trim().toLowerCase(); });
                var els = root.querySelectorAll('[role=""button""]');
                for (var i = 0; i < els.length; i++) {
                    var el = els[i];
                    if (el.closest('[role=""article""], [aria-posinset], [role=""dialog""], [role=""menu""], form')) continue;
                    var aria = (el.getAttribute('aria-label') || '').trim().toLowerCase();
                    var key = aria || (el.innerText || '').trim().toLowerCase();
                    if (labels.indexOf(key) === -1) continue;
                    var r = el.getBoundingClientRect();
                    if (r.width > 0 && r.height > 0) return el;
                }
                return null;
            ";
            return ((IJavaScriptExecutor)driver).ExecuteScript(js, string.Join("|", labels)) as IWebElement;
        }
        catch
        {
            return null;
        }
    }

    private static IWebElement WaitExactLabelButton(IWebDriver driver, string[] labels, double timeoutSec)
    {
        DateTime end = DateTime.Now.AddSeconds(timeoutSec);
        while (DateTime.Now < end)
        {
            var el = FindExactLabelButton(driver, labels);
            if (el != null) return el;
            Sleep(0.5);
        }
        return null;
    }

    /// <summary>
    /// Finds a visible menu item in an open [role=menu] whose first text line or aria-label EXACTLY equals one of labels.
    /// </summary>
    private static IWebElement FindExactMenuItem(IWebDriver driver, string[] labels)
    {
        try
        {
            string js = @"
                var labels = String(arguments[0] || '').split('|').map(function(x) { return String(x).trim().toLowerCase(); });
                var els = document.querySelectorAll('[role=""menu""] [role=""menuitem""], [role=""menu""] [role=""menuitemradio""]');
                for (var i = 0; i < els.length; i++) {
                    var el = els[i];
                    var aria = (el.getAttribute('aria-label') || '').trim().toLowerCase();
                    var t = ((el.innerText || '').split('\n')[0] || '').trim().toLowerCase();
                    if (labels.indexOf(aria) === -1 && labels.indexOf(t) === -1) continue;
                    var r = el.getBoundingClientRect();
                    if (r.width > 0 && r.height > 0) return el;
                }
                return null;
            ";
            return ((IJavaScriptExecutor)driver).ExecuteScript(js, string.Join("|", labels)) as IWebElement;
        }
        catch
        {
            return null;
        }
    }

    #endregion

    #region Direct Message UID Actions

    /// <summary>
    /// Handles sending direct messages to UID or conversation on Facebook Desktop WWW.
    /// Navigates to messenger/conversation, writes text via clipboard, uploads image if provided, and sends.
    /// </summary>
    private static string NhanTinUidWWW(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            string uid = GetString(param, "uid", GetString(param, "target", ""));
            string content = GetString(param, "content", "");
            string image = GetString(param, "image", GetString(param, "imagePath", ""));

            if (!string.IsNullOrEmpty(uid))
            {
                string targetUrl = uid.StartsWith("http") ? uid : ("https://www.facebook.com/messages/t/" + uid);
                if (!driver.Url.Contains("/messages/t/" + uid))
                {
                    driver.Navigate().GoToUrl(targetUrl);
                    Sleep(3.5);
                }
            }

            // Find chat message textbox
            IWebElement box = null;
            for (int retry = 0; retry < 5; retry++)
            {
                box = FindElementByMultipleSelectors(driver,
                    "div[role='textbox'][contenteditable='true']",
                    "div[role='textbox'][aria-label*='Tin nhắn']",
                    "div[role='textbox'][aria-label*='Message']",
                    "div[aria-label*='Nhập tin nhắn']",
                    "div[data-lexical-editor='true']",
                    "div[role='main'] div[role='textbox']");

                if (box != null) break;
                Sleep(1.0);
            }

            if (box == null)
            {
                // Try finding "Nhắn tin" / "Message" button on profile
                var msgBtn = FindElementByMultipleSelectors(driver,
                    "div[aria-label='Nhắn tin'][role='button']",
                    "div[aria-label='Message'][role='button']",
                    "div[aria-label='Nhắn tin']",
                    "div[aria-label='Message']");

                if (msgBtn != null)
                {
                    SafeClick(driver, msgBtn);
                    Sleep(2.0);
                    box = FindElementByMultipleSelectors(driver,
                        "div[role='textbox'][contenteditable='true']",
                        "div[role='textbox'][aria-label*='Tin nhắn']",
                        "div[role='textbox'][aria-label*='Message']");
                }
            }

            if (box == null)
            {
                return ResultJson(false, "Could not find chat message textbox");
            }

            // Input text
            if (!string.IsNullOrWhiteSpace(content))
            {
                PasteViaClipboard(driver, box, content);
                Sleep(0.5);
            }

            // Attach image if specified
            if (!string.IsNullOrWhiteSpace(image) && File.Exists(image))
            {
                try
                {
                    var fileInput = FindElementByMultipleSelectors(driver,
                        "input[type='file'][accept*='image']",
                        "input[type='file']");
                    if (fileInput != null)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript(
                            "arguments[0].style.display = 'block'; arguments[0].style.visibility = 'visible';",
                            fileInput);
                        fileInput.SendKeys(Path.GetFullPath(image));
                        Sleep(2.5);
                    }
                }
                catch { }
            }

            // Send message
            try
            {
                box.SendKeys(OpenQA.Selenium.Keys.Enter);
            }
            catch { }

            var sendBtn = FindElementByMultipleSelectors(driver,
                "div[aria-label*='Gửi'][role='button']",
                "div[aria-label*='Send'][role='button']",
                "div[aria-label*='Press Enter to send']");

            if (sendBtn != null)
            {
                SafeClick(driver, sendBtn);
            }

            Sleep(1.5);
            return ResultJson(true);
        }
        catch (Exception ex)
        {
            return ResultJson(false, "NhanTinUidWWW error: " + ex.Message);
        }
    }

    #endregion

    #region Post Deletion Actions

    /// <summary>
    /// Handles Post Deletion on Facebook Desktop WWW.
    /// Finds 3 dots menu of post, clicks "Chuyển vào thùng rác" / "Xóa bài viết", and confirms.
    /// </summary>
    private static string DeletePost(Chrome chrome, JObject param)
    {
        try
        {
            IWebDriver driver = chrome.ChromeDriver_0;
            int indexPost = GetInt(param, "indexPost", 0);
            string url = GetString(param, "url", "");
            string postId = GetString(param, "postId", GetString(param, "idPost", ""));

            if (!string.IsNullOrEmpty(url)) NavigateIfNeeded(driver, url);
            else if (!string.IsNullOrEmpty(postId)) NavigateIfNeeded(driver, "https://www.facebook.com/" + postId);

            IWebElement post = GetPostElementWWW(driver, indexPost);
            ISearchContext searchContext = post ?? (ISearchContext)driver;

            var menuBtn = FindElementByMultipleSelectors(searchContext,
                "div[aria-label*='Hành động đối với bài viết'][role='button']",
                "div[aria-label*='Actions for this post'][role='button']",
                "div[aria-label*='Hành động'][role='button']",
                "div[aria-label*='Actions'][role='button']",
                "div[aria-label*='Xem thêm'][role='button']",
                "div[aria-label*='More'][role='button']",
                "div[aria-label*='Hành động đối với bài viết']",
                "div[aria-label*='Actions for this post']");

            if (menuBtn == null)
            {
                return ResultJson(false, "Could not find 3-dots post action menu button");
            }

            SafeClick(driver, menuBtn);
            Sleep(1.5);

            // Find Delete / Trash option in popup menu
            var deleteItem = FindElementByText(driver, "div[role='menu']",
                new[] { "Chuyển vào thùng rác", "Move to trash", "Xóa bài viết", "Delete post", "Chuyển vào kho lưu trữ", "Move to archive", "Xóa", "Delete" }, "span");

            if (deleteItem == null)
            {
                deleteItem = FindElementByText(driver, "div[role='menu']",
                    new[] { "thùng rác", "trash", "xóa bài viết", "delete post" }, "div");
            }

            if (deleteItem == null)
            {
                return ResultJson(false, "Could not find Move to trash / Delete post item in menu");
            }

            SafeClick(driver, deleteItem);
            Sleep(1.5);

            // Confirm deletion in dialog
            var confirmBtn = FindElementByMultipleSelectors(driver,
                "div[role='dialog'] div[aria-label='Chuyển'][role='button']",
                "div[role='dialog'] div[aria-label='Move'][role='button']",
                "div[role='dialog'] div[aria-label='Xóa'][role='button']",
                "div[role='dialog'] div[aria-label='Delete'][role='button']",
                "div[role='dialog'] [aria-label='Chuyển']",
                "div[role='dialog'] [aria-label='Move']",
                "div[role='dialog'] [aria-label='Xóa']",
                "div[role='dialog'] [aria-label='Delete']");

            if (confirmBtn == null)
            {
                confirmBtn = FindElementByText(driver, "div[role='dialog']",
                    new[] { "Chuyển", "Move", "Xóa", "Delete", "Xác nhận", "Confirm" }, "div");
            }

            if (confirmBtn != null)
            {
                SafeClick(driver, confirmBtn);
                Sleep(2.0);
                return ResultJson(true);
            }

            return ResultJson(false, "Could not find confirmation button in delete dialog");
        }
        catch (Exception ex)
        {
            return ResultJson(false, "DeletePost error: " + ex.Message);
        }
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Constructs uniform JSON string result matching project conventions.
    /// </summary>
    private static string ResultJson(bool success, string error = "", string commentId = null, JObject extra = null)
    {
        var obj = new JObject
        {
            ["success"] = success,
            ["error"] = error ?? ""
        };
        if (commentId != null)
        {
            obj["commentId"] = commentId;
        }
        if (extra != null)
        {
            foreach (var prop in extra.Properties())
            {
                obj[prop.Name] = prop.Value;
            }
        }
        return obj.ToString(Newtonsoft.Json.Formatting.None);
    }

    /// <summary>
    /// Safe sleep delegating to Commom.smethod_52 or Thread.Sleep.
    /// </summary>
    private static void Sleep(double seconds)
    {
        try
        {
            Commom.smethod_52(seconds);
        }
        catch
        {
            Thread.Sleep((int)(seconds * 1000));
        }
    }

    /// <summary>
    /// Smoothly navigates to target URL if not already there.
    /// </summary>
    private static void NavigateIfNeeded(IWebDriver driver, string url)
    {
        if (driver == null || string.IsNullOrWhiteSpace(url)) return;
        try
        {
            string current = driver.Url ?? "";
            if (!current.Equals(url, StringComparison.OrdinalIgnoreCase) &&
                !current.TrimEnd('/').Equals(url.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
            {
                driver.Navigate().GoToUrl(url);
                Sleep(2.5);
            }
        }
        catch { }
    }

    /// <summary>
    /// Scrolls page down by specified pixel amount.
    /// </summary>
    private static void ScrollDown(IWebDriver driver, int pixels)
    {
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript($"window.scrollBy({{top: {pixels}, behavior: 'smooth'}});");
        }
        catch { }
    }

    /// <summary>
    /// Retrieves post container element on Facebook Desktop WWW.
    /// </summary>
    private const string PickPostJs = @"
        var skipKey = arguments[0], preferKey = arguments[1], allowAds = !!arguments[2], noReel = !!arguments[3];
        function isPostAnchor(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l) || /^(react with|b\u00e0y t\u1ecf c\u1ea3m x\u00fac).+(post|b\u00e0i vi\u1ebft)/i.test(l) || /^actions for this post/i.test(l); }
        function isNested(el, root) { var a = el.closest('div[role=""article""]'); if (!a || a === root || !root.contains(a)) return false; var bs = a.querySelectorAll('[role=""button""][aria-label]'); for (var i = 0; i < bs.length; i++) { if (isPostAnchor(bs[i])) return false; } return true; }
        function sig(el) {
            var href = '';
            var links = el.querySelectorAll('a[href*=""pfbid""], a[href*=""/posts/""], a[href*=""story_fbid""], a[href*=""/reel/""], a[href*=""/videos/""], a[href*=""/photo""], a[href*=""/permalink""]');
            for (var i = 0; i < links.length; i++) {
                var h = links[i].getAttribute('href') || '';
                if (h.indexOf('comment_id') !== -1) continue;
                var qq = h.split('?'); var keepQ = []; if (qq[1]) { qq[1].split('&').forEach(function(pp) { var kk = pp.split('=')[0]; if (kk === 'fbid' || kk === 'story_fbid' || kk === 'id' || kk === 'v' || kk === 'multi_permalinks') keepQ.push(pp); }); } href = qq[0] + (keepQ.length ? '?' + keepQ.join('&') : ''); break;
            }
            var txt = '';
            var tbs = el.querySelectorAll('div[dir=""auto""]');
            for (var j = 0; j < tbs.length; j++) {
                if (isNested(tbs[j], el) || tbs[j].closest('[role=""textbox""]')) continue;
                txt = (tbs[j].textContent || '').replace(/\s+/g, ' ').trim().substring(0, 100);
                if (txt.length > 5) break;
            }
            return href + '|' + txt;
        }
        function isCommentAnchor(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l); }
        function anchorsIn(node, fn) { var out = []; var bs = node.querySelectorAll('[role=""button""][aria-label]'); for (var i = 0; i < bs.length; i++) { if (fn(bs[i])) out.push(bs[i]); } return out; }
        var fn = isCommentAnchor;
        var anchors = anchorsIn(document, fn);
        if (!anchors.length) { fn = function(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^actions for this post/i.test(l) || /^react with .+post/i.test(l); }; anchors = anchorsIn(document, fn); }
        if (!anchors.length) {
            // Narrow window / other language: labels may be plain Like/Comment (or Vietnamese) without the on-X-post suffix
            fn = function(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim(); var t = ((b.innerText || '') + '').normalize('NFC').toLowerCase().trim(); return l === 'comment' || l === 'b\u00ecnh lu\u1eadn' || l === 'leave a comment' || l === 'write a comment' || t === 'comment' || t === 'b\u00ecnh lu\u1eadn' || /^(b\u00ecnh lu\u1eadn|comment) (v\u1ec1|on) /.test(l); };
            anchors = anchorsIn(document, fn);
            if (!anchors.length) { fn = function(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim(); var t = ((b.innerText || '') + '').normalize('NFC').toLowerCase().trim(); return l === 'like' || l === 'th\u00edch' || t === 'like' || t === 'th\u00edch'; }; anchors = anchorsIn(document, fn); }
        }
        var posts = [];
        for (var q = 0; q < anchors.length; q++) {
            var node = anchors[q];
            while (node.parentElement && node.parentElement !== document.body) {
                var up = node.parentElement;
                var role = up.getAttribute('role');
                if (role === 'main' || role === 'feed' || role === 'banner' || role === 'navigation') break;
                if (anchorsIn(up, fn).length > 1) break;
                var nh = node.getBoundingClientRect().height, uh = up.getBoundingClientRect().height;
                if (nh >= 300 && uh > nh + 400) break;
                node = up;
            }
            if (posts.indexOf(node) === -1 && node.getBoundingClientRect().height > 80) posts.push(node);
        }
        if (noReel) { var nr = posts.filter(function(p){ return !p.querySelector('a[href*=""/reel/""],a[href*=""/reels/""],a[href*=""/watch/""]'); }); if (nr.length) posts = nr; }
        if (!allowAds) posts = posts.filter(function(p) {
            if (p.querySelector('a[href*=""/ads/about""],[aria-label=""Được tài trợ""],[aria-label=""Sponsored""]')) return false;
            var tx = ((p.innerText || '') + '').slice(0, 400).normalize('NFC');
            return !/Được tài trợ|Sponsored/.test(tx);
        });
        var marks = window.__lushMarks || {};
        var skip = marks[skipKey] || [], pref = preferKey ? (marks[preferKey] || []) : [];
        var fresh = [];
        for (var u = 0; u < posts.length; u++) { if (skip.indexOf(sig(posts[u])) === -1) fresh.push(posts[u]); }
        if (preferKey) {
            var pf = fresh.filter(function(x){ return pref.indexOf(sig(x)) !== -1; });
            if (pf.length) fresh = pf;
        }
        window.__lushDbg = posts.length + '/' + fresh.length;
        if (!posts.length) {
            var lab = {}; var all = document.querySelectorAll('[role=""button""][aria-label]');
            for (var z = 0; z < all.length && Object.keys(lab).length < 25; z++) lab[all[z].getAttribute('aria-label')] = 1;
            window.__lushDbg += ' w=' + window.innerWidth + ' url=' + location.pathname + ' articles=' + document.querySelectorAll('[role=""article""]').length + ' labels=[' + Object.keys(lab).join(' | ') + '] body=' + (document.body.innerText || '').replace(/\s+/g, ' ').slice(0, 120);
        }
        if (!fresh.length) return null;
        fresh[0].scrollIntoView({ behavior: 'instant', block: 'start' });
        return fresh[0];";

    // ---- Persistent "already handled" posts per account (survives page reloads and app restarts) ----
    [ThreadStatic] private static string seenAccount;
    private static readonly object seenLock = new object();
    private static Dictionary<string, List<string>> seenStore;
    private const int SeenMaxPerKey = 1500;

    private static string SeenPath
    {
        get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "seenPosts.json"); }
    }

    private static void SeenLoad()
    {
        if (seenStore != null) return;
        seenStore = new Dictionary<string, List<string>>();
        try
        {
            if (File.Exists(SeenPath))
            {
                var o = JObject.Parse(File.ReadAllText(SeenPath));
                foreach (var kv in o)
                {
                    var l = new List<string>();
                    foreach (var s in (JArray)kv.Value) l.Add((string)s);
                    seenStore[kv.Key] = l;
                }
            }
        }
        catch (Exception ex) { Commom.Log("SeenPosts load error: " + ex.Message); }
    }

    private static string SeenKey(string attr)
    {
        return (string.IsNullOrEmpty(seenAccount) ? "_" : seenAccount) + "|" + attr;
    }

    private static string SeenGet(string attr)
    {
        lock (seenLock)
        {
            SeenLoad();
            List<string> l;
            return seenStore.TryGetValue(SeenKey(attr), out l) ? string.Join("\u0001", l) : "";
        }
    }

    private static void SeenAdd(string attr, string sig)
    {
        if (string.IsNullOrEmpty(sig) || sig == "|") return;
        lock (seenLock)
        {
            SeenLoad();
            List<string> l;
            string k = SeenKey(attr);
            if (!seenStore.TryGetValue(k, out l)) { l = new List<string>(); seenStore[k] = l; }
            if (l.Contains(sig)) return;
            l.Add(sig);
            if (l.Count > SeenMaxPerKey) l.RemoveRange(0, l.Count - SeenMaxPerKey);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SeenPath));
                var o = new JObject();
                foreach (var kv in seenStore) o[kv.Key] = new JArray(kv.Value);
                File.WriteAllText(SeenPath, o.ToString(Newtonsoft.Json.Formatting.None));
            }
            catch (Exception ex) { Commom.Log("SeenPosts save error: " + ex.Message); }
        }
    }

    /// <summary>Pushes the persisted signatures into window.__lushMarks so the page picker skips posts handled in earlier runs.</summary>
    private static void SeenSeed(IWebDriver driver, params string[] attrs)
    {
        try
        {
            int total = 0;
            foreach (string a in attrs)
            {
                if (string.IsNullOrEmpty(a)) continue;
                string data = SeenGet(a);
                if (data == "") continue;
                ((IJavaScriptExecutor)driver).ExecuteScript(@"
                    window.__lushMarks = window.__lushMarks || {};
                    var l = (window.__lushMarks[arguments[0]] = window.__lushMarks[arguments[0]] || []);
                    var parts = String(arguments[1]).split('\u0001');
                    for (var i = 0; i < parts.length; i++) { if (parts[i] && l.indexOf(parts[i]) === -1) l.push(parts[i]); }", a, data);
                total += data.Split('\u0001').Length;
            }
            if (total > 0) Commom.Log("SeenPosts: seeded " + total + " previously handled post(s) for account " + (seenAccount ?? ""));
        }
        catch (Exception ex) { Commom.Log("SeenPosts seed error: " + ex.Message); }
    }

    private static IWebElement GetPostElementWWW(IWebDriver driver, int indexPost, string skipAttr = null, string preferAttr = null, bool allowAds = false, bool noReel = false)
    {
        if (driver == null) return null;
        if (skipAttr != null) SeenSeed(driver, skipAttr, preferAttr);
        if (skipAttr != null)
        {
            try
            {
                var js = (IJavaScriptExecutor)driver;
                var picked = js.ExecuteScript(PickPostJs, skipAttr, preferAttr, allowAds, noReel) as IWebElement;
                Commom.Log("GetPostElementWWW(" + skipAttr + "): posts/unprocessed=" + js.ExecuteScript("return window.__lushDbg || ''") + " picked=" + (picked != null));
                if (picked != null) Sleep(0.6);
                return picked;
            }
            catch (Exception ex)
            {
                Commom.Log("GetPostElementWWW picker error: " + ex.Message);
                return null;
            }
        }
        try
        {
            var articles = driver.FindElements(By.CssSelector("div[role='article']"));
            if (articles != null && articles.Count > 0)
            {
                var valid = articles.Where(e => {
                    try { return e.Displayed && e.Size.Height > 100 && e.FindElements(By.XPath("ancestor::div[@role='article']")).Count == 0; } catch { return false; }
                }).ToList();
                if (skipAttr != null)
                {
                    // Ignore skeleton/unloaded posts (grey placeholders): they have almost no text and no buttons
                    var loaded = valid.Where(e => {
                        try
                        {
                            object ok = ((IJavaScriptExecutor)driver).ExecuteScript(
                                "var t=(arguments[0].innerText||'').trim(); if (t.length<=25) return false; var bs=arguments[0].querySelectorAll('[role=\"button\"][aria-label]'); for (var k=0;k<bs.length;k++){var a=(bs[k].getAttribute('aria-label')||'').normalize('NFC').toLowerCase().trim(); if (a==='like'||a==='thích'||a.indexOf('remove ')===0||a.indexOf('bỏ ')===0||a.indexOf('gỡ ')===0) return true;} return false;", e);
                            return ok is bool b && b;
                        }
                        catch { return false; }
                    }).ToList();
                    if (loaded.Count < valid.Count) Commom.Log("GetPostElementWWW: ignoring " + (valid.Count - loaded.Count) + " unloaded (skeleton) post(s)");
                    if (loaded.Count > 0) valid = loaded;
                    else
                    {
                        try { ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0, -Math.max(600, window.innerHeight));"); } catch { }
                        Sleep(1.5);
                    }
                    var fresh = valid.Where(e => !IsPostMarked(driver, e, skipAttr)).ToList();
                    if (preferAttr != null)
                    {
                        var preferred = fresh.Where(e => IsPostMarked(driver, e, preferAttr)).ToList();
                        if (preferred.Count > 0) fresh = preferred;
                    }
                    if (fresh.Count > 0)
                    {
                        Commom.Log("GetPostElementWWW: skipping " + (valid.Count - fresh.Count) + " already-commented post(s)");
                        valid = fresh;
                        indexPost = 1;
                    }
                }
                if (valid.Count > 0)
                {
                    int target = (indexPost > 0) ? (indexPost - 1) : 0;
                    if (target >= valid.Count) target = valid.Count - 1;
                    var chosen = valid[target];
                    try
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({ behavior: 'instant', block: 'center' });", chosen);
                        Sleep(0.6);
                    }
                    catch { }
                    return chosen;
                }
            }

            var feedUnits = driver.FindElements(By.CssSelector("div[role='feed'] > div, div[data-pagelet*='FeedUnit']"));
            if (feedUnits != null && feedUnits.Count > 0)
            {
                var valid = feedUnits.Where(e => {
                    try { return e.Displayed && e.Size.Height > 100; } catch { return false; }
                }).ToList();
                if (valid.Count > 0)
                {
                    int target = (indexPost > 0) ? (indexPost - 1) : 0;
                    if (target >= valid.Count) target = valid.Count - 1;
                    var chosen = valid[target];
                    try
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({ behavior: 'instant', block: 'center' });", chosen);
                        Sleep(0.6);
                    }
                    catch { }
                    return chosen;
                }
            }
        }
        catch { }
        return null;
    }

    private static void DumpPostButtons(IWebDriver driver, IWebElement post, string tag)
    {
        try
        {
            object r = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var root = arguments[0]; if (!root) return 'no post';
                var out = [];
                var bs = root.querySelectorAll('[role=""button""], [aria-label], [tabindex]');
                for (var i = 0; i < bs.length && out.length < 40; i++) {
                    var b = bs[i]; var rc = b.getBoundingClientRect();
                    var a = (b.getAttribute('aria-label') || ''); var t = ((b.innerText || '') + '').replace(/\\s+/g, ' ').trim().slice(0, 30);
                    if (!a && !t) continue;
                    out.push((b.getAttribute('role') || b.tagName) + '|' + a.slice(0, 50) + '|' + t + '|' + Math.round(rc.width) + 'x' + Math.round(rc.height));
                }
                var rc2 = root.getBoundingClientRect();
                return 'postRect=' + Math.round(rc2.width) + 'x' + Math.round(rc2.height) + ' top=' + Math.round(rc2.top) + ' items=' + out.length + ' :: ' + out.join(' ;; ');", post);
            Commom.Log("DumpPostButtons(" + tag + "): " + (r?.ToString() ?? ""));
        }
        catch (Exception ex) { Commom.Log("DumpPostButtons error: " + ex.Message); }
    }

    /// <summary>
    /// Finds the Like button within a post container.
    /// </summary>
    private static IWebElement FindLikeButtonInPost(IWebDriver driver, IWebElement post)
    {
        // Strict JS lookup: only a real post "Like"/"Thích" button. Never "Like Page", "Follow", or an already-pressed / Remove-Like button.
        try
        {
            string js = @"
                function isPostAnchor(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l) || /^(react with|b\u00e0y t\u1ecf c\u1ea3m x\u00fac).+(post|b\u00e0i vi\u1ebft)/i.test(l) || /^actions for this post/i.test(l); }
        function isNested(el, root) { var a = el.closest('div[role=""article""]'); if (!a || a === root || !root.contains(a)) return false; var bs = a.querySelectorAll('[role=""button""][aria-label]'); for (var i = 0; i < bs.length; i++) { if (isPostAnchor(bs[i])) return false; } return true; }
                var root = arguments[0] || document;
                var btns = root.querySelectorAll('[role=""button""][aria-label]');
                var cands = [];
                for (var i = 0; i < btns.length; i++) {
                    var b = btns[i];
                    var aria = (b.getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim();
                    var r = b.getBoundingClientRect();
                    if (r.width <= 0 || r.height <= 0) continue;
                    if (isNested(b, root)) continue;
                    if ((b.getAttribute('aria-pressed') || '').toLowerCase() === 'true') continue;
if (/^react with like to .+post/i.test(aria) || /^th\u00edch b\u00e0i vi\u1ebft/i.test(aria) || /^b\u00e0y t\u1ecf c\u1ea3m x\u00fac th\u00edch v\u1ec1 b\u00e0i vi\u1ebft/i.test(aria)) { return b; }
                    if (aria === 'like' || aria === 'th\u00edch' || aria === 'react' || aria === 'b\u00e0y t\u1ecf c\u1ea3m x\u00fac') cands.push(b);
                }
                return cands.length ? cands[0] : null;";
            var el = ((IJavaScriptExecutor)driver).ExecuteScript(js, post) as IWebElement;
            if (el == null) { Commom.Log("FindLikeButtonInPost: no plain Like button in post (already reacted or not a normal post)"); DumpPostButtons(driver, post, "like"); }
            return el;
        }
        catch (Exception ex)
        {
            Commom.Log("FindLikeButtonInPost error: " + ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Finds target reaction element inside reaction dock toolbar.
    /// </summary>
    private static IWebElement FindReactionElementInDock(IWebDriver driver, string reaction)
    {
        string[] enViLabels;
        switch (reaction)
        {
            case "Love":
                enViLabels = new[] { "Love", "Yêu thích" };
                break;
            case "Care":
                enViLabels = new[] { "Care", "Thương thương" };
                break;
            case "Haha":
                enViLabels = new[] { "Haha" };
                break;
            case "Wow":
                enViLabels = new[] { "Wow" };
                break;
            case "Sad":
                enViLabels = new[] { "Sad", "Buồn" };
                break;
            case "Angry":
                enViLabels = new[] { "Angry", "Phẫn nộ" };
                break;
            default:
                enViLabels = new[] { "Like", "Thích" };
                break;
        }

        string jsDock = @"
            var labels = String(arguments[0] || '').split('|').map(function(x){ return String(x).normalize('NFC').toLowerCase(); });
            var docks = document.querySelectorAll('[role=""toolbar""],[role=""dialog""],[role=""menu""],div[aria-label]');
            var seen = [];
            for (var d = 0; d < docks.length; d++) {
                var dk = docks[d];
                var da = (dk.getAttribute('aria-label') || '').normalize('NFC').toLowerCase();
                if (!(da === 'reactions' || da === 'cảm xúc' || da === 'reaction' || da === 'bày tỏ cảm xúc')) continue;
                var r0 = dk.getBoundingClientRect(); if (r0.width <= 0 || r0.height <= 0) { seen.push('dock0size:' + da); continue; }
                seen.push('dock:' + da + ' ' + Math.round(r0.width) + 'x' + Math.round(r0.height) + ' kids=' + dk.querySelectorAll('[aria-label],[role=""button""]').length);
                var items = dk.querySelectorAll('[aria-label],[role=""button""],[role=""menuitem""]');
                for (var k = 0; k < items.length; k++) {
                    var it = items[k];
                    var a = (it.getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim();
                    var rr = it.getBoundingClientRect(); if (rr.width <= 0 || rr.height <= 0) { seen.push('0size:' + a); continue; }
                    seen.push(a);
                    for (var q = 0; q < labels.length; q++) { if (a === labels[q] || a.indexOf(labels[q] + ' ') === 0) return it; }
                }
            }
            // dock may carry no recognizable label: accept an exact-labelled reaction control anywhere visible
            var all = document.querySelectorAll('[aria-label]');
            for (var z = 0; z < all.length; z++) {
                var e2 = all[z];
                var a2 = (e2.getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim();
                var r2 = e2.getBoundingClientRect(); if (r2.width <= 0 || r2.height <= 0) continue;
                for (var q2 = 0; q2 < labels.length; q2++) { if (a2 === labels[q2]) return e2; }
                if (/^(like|love|care|haha|wow|sad|angry|thích|yêu thích|thương thương|buồn|phẫn nộ)$/.test(a2) || e2.getAttribute('role') === 'toolbar') seen.push((e2.getAttribute('role') || e2.tagName) + ':' + a2);
            }
            window.__lushDockSeen = seen.join(' | ');
            return null;";
        IWebElement found = null;
        try { found = ((IJavaScriptExecutor)driver).ExecuteScript(jsDock, string.Join("|", enViLabels)) as IWebElement; } catch (Exception exDock) { Commom.Log("FindReactionElementInDock JS error: " + exDock.Message); }
        if (found == null)
        {
            string seenLbl = "";
            try { seenLbl = ((IJavaScriptExecutor)driver).ExecuteScript("return window.__lushDockSeen || ''") as string; } catch { }
            Commom.Log("FindReactionElementInDock: dock/label '" + reaction + "' not found; dock items=[" + seenLbl + "]");
        }
        return found;
    }

    /// <summary>
    /// Finds comment input textbox inside post.
    /// </summary>
    private static IWebElement FindCommentBoxInPost(IWebDriver driver, IWebElement post)
    {
        ISearchContext searchContext = post ?? (ISearchContext)driver;

        var box = FindElementByMultipleSelectors(searchContext,
            "div[role='textbox'][contenteditable='true']",
            "div[aria-label*='Bình luận'][contenteditable='true']",
            "div[aria-label*='Write a comment'][contenteditable='true']",
            "div[aria-label*='Viết bình luận'][contenteditable='true']",
            "div[data-lexical-editor='true']",
            "form [role='textbox']");

        if (box != null) return box;

        return FindElementByMultipleSelectors(driver,
            "div[role='textbox'][contenteditable='true']",
            "div[aria-label*='Bình luận'][contenteditable='true']",
            "div[aria-label*='Write a comment'][contenteditable='true']");
    }

    /// <summary>
    /// Toggles comment input open by clicking Comment button on post if not already open.
    /// </summary>
    private static bool OpenCommentBoxIfClosed(IWebDriver driver, IWebElement post)
    {
        ISearchContext searchContext = post ?? (ISearchContext)driver;
        var btn = FindElementByMultipleSelectors(searchContext,
            "div[aria-label*='Bình luận'][role='button']",
            "div[aria-label*='Comment'][role='button']",
            "div[aria-label*='Viết bình luận']",
            "div[aria-label*='Write a comment']");

        if (btn == null)
        {
            btn = FindElementByText(driver, null, new[] { "Bình luận", "Comment" }, "div");
        }

        if (btn != null)
        {
            SafeClick(driver, btn);
            Sleep(1.0);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Attaches an image file to a comment form.
    /// </summary>
    private static bool AttachImageToComment(IWebDriver driver, IWebElement post, string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath)) return false;

        try
        {
            string fullPath = Path.GetFullPath(imagePath);
            ISearchContext searchContext = post ?? (ISearchContext)driver;

            var fileInput = FindElementByMultipleSelectors(searchContext,
                "input[type='file'][accept*='image']",
                "input[type='file']");

            if (fileInput == null)
            {
                fileInput = FindElementByMultipleSelectors(driver,
                    "input[type='file'][accept*='image']",
                    "input[type='file']");
            }

            if (fileInput != null)
            {
                try
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript(
                        "arguments[0].style.display = 'block'; arguments[0].style.visibility = 'visible'; arguments[0].style.opacity = '1';",
                        fileInput);
                }
                catch { }

                fileInput.SendKeys(fullPath);
                Sleep(2.5);
                return true;
            }
        }
        catch (Exception ex)
        {
            Commom.Log("AttachImageToComment error: " + ex.Message);
        }
        return false;
    }

    /// <summary>
    /// Extracts recently submitted comment ID from DOM.
    /// </summary>
    /// <summary>
    /// Clicks "Save" / "Lưu" on Facebook's "Save your login info?" prompt if it is showing. Always succeeds (no prompt = nothing to do).
    /// </summary>
    private static string SaveLoginInfoWWW(Chrome chrome)
    {
        try
        {
            object res = ((IJavaScriptExecutor)chrome.ChromeDriver_0).ExecuteScript(@"
                var dialogs = document.querySelectorAll('[role=""dialog""], [role=""alertdialog""]');
                var labels = ['save', 'lưu', 'save browser', 'lưu trình duyệt', 'save info', 'lưu thông tin'];
                for (var i = 0; i < dialogs.length; i++) {
                    var d = dialogs[i];
                    var t = (d.innerText || '').toLowerCase();
                    if (t.indexOf('login info') === -1 && t.indexOf('thông tin đăng nhập') === -1 && t.indexOf('save browser') === -1 && t.indexOf('lưu trình duyệt') === -1) continue;
                    var btns = d.querySelectorAll('[role=""button""], button');
                    for (var j = 0; j < btns.length; j++) {
                        var b = btns[j];
                        var bt = ((b.innerText || b.getAttribute('aria-label') || '') + '').toLowerCase().trim();
                        if (labels.indexOf(bt) !== -1) { b.click(); return 'clicked'; }
                    }
                }
                return 'none';");
            Commom.Log("SaveLoginInfo: " + res);
        }
        catch (Exception ex)
        {
            Commom.Log("SaveLoginInfo error: " + ex.Message);
        }
        return ResultJson(true);
    }

    private const string PostSigJs = @"
        function isPostAnchor(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l) || /^(react with|b\u00e0y t\u1ecf c\u1ea3m x\u00fac).+(post|b\u00e0i vi\u1ebft)/i.test(l) || /^actions for this post/i.test(l); }
        function isNested(el, root) { var a = el.closest('div[role=""article""]'); if (!a || a === root || !root.contains(a)) return false; var bs = a.querySelectorAll('[role=""button""][aria-label]'); for (var i = 0; i < bs.length; i++) { if (isPostAnchor(bs[i])) return false; } return true; }
        function lushSig(el) {
            var href = '';
            var links = el.querySelectorAll('a[href*=""pfbid""], a[href*=""/posts/""], a[href*=""story_fbid""], a[href*=""/reel/""], a[href*=""/videos/""], a[href*=""/photo""], a[href*=""/permalink""]');
            for (var i = 0; i < links.length; i++) {
                var h = links[i].getAttribute('href') || '';
                if (h.indexOf('comment_id') !== -1) continue;
                var qq = h.split('?'); var keepQ = []; if (qq[1]) { qq[1].split('&').forEach(function(pp) { var kk = pp.split('=')[0]; if (kk === 'fbid' || kk === 'story_fbid' || kk === 'id' || kk === 'v' || kk === 'multi_permalinks') keepQ.push(pp); }); } href = qq[0] + (keepQ.length ? '?' + keepQ.join('&') : ''); break;
            }
            var txt = '';
            var tbs = el.querySelectorAll('div[dir=""auto""]');
            for (var j = 0; j < tbs.length; j++) {
                if (isNested(tbs[j], el) || tbs[j].closest('[role=""textbox""]')) continue;
                txt = (tbs[j].textContent || '').replace(/\s+/g, ' ').trim().substring(0, 100);
                if (txt.length > 5) break;
            }
            return href + '|' + txt;
        }";

    private static bool IsPostMarked(IWebDriver driver, IWebElement post, string key)
    {
        try
        {
            object r = ((IJavaScriptExecutor)driver).ExecuteScript(PostSigJs + @"
                var m = window.__lushMarks || {}; var list = m[arguments[1]] || [];
                return list.indexOf(lushSig(arguments[0])) !== -1;", post, key);
            return r is bool b && b;
        }
        catch { return false; }
    }

    private static void MarkPost(IWebDriver driver, IWebElement post, string key)
    {
        if (post == null) return;
        try
        {
            object sigObj = ((IJavaScriptExecutor)driver).ExecuteScript(PostSigJs + @"
                window.__lushMarks = window.__lushMarks || {}; var l = (window.__lushMarks[arguments[1]] = window.__lushMarks[arguments[1]] || []);
                var sg = lushSig(arguments[0]); if (l.indexOf(sg) === -1) l.push(sg);
                arguments[0].setAttribute(arguments[1], '1');
                return sg;", post, key);
            SeenAdd(key, sigObj as string);
        }
        catch (Exception ex) { Commom.Log("MarkPost error: " + ex.Message); }
    }

    private static bool PostAlreadyReacted(IWebDriver driver, IWebElement post)
    {
        try
        {
            object r = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                function isPostAnchor(b) { var l = (b.getAttribute('aria-label') || '').normalize('NFC'); return /^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l) || /^(react with|b\u00e0y t\u1ecf c\u1ea3m x\u00fac).+(post|b\u00e0i vi\u1ebft)/i.test(l) || /^actions for this post/i.test(l); }
        function isNested(el, root) { var a = el.closest('div[role=""article""]'); if (!a || a === root || !root.contains(a)) return false; var bs = a.querySelectorAll('[role=""button""][aria-label]'); for (var i = 0; i < bs.length; i++) { if (isPostAnchor(bs[i])) return false; } return true; }
                var root = arguments[0]; var bs = root.querySelectorAll('[role=""button""][aria-label]');
                for (var i = 0; i < bs.length; i++) {
                    if (isNested(bs[i], root)) continue;
                    var a = (bs[i].getAttribute('aria-label') || '').normalize('NFC').toLowerCase().trim();
                    if (a.indexOf('remove ') === 0 || a.indexOf('bỏ ') === 0 || a.indexOf('gỡ ') === 0 || a.indexOf('change ') === 0 || a.indexOf('thay đổi') === 0) return true;
                }
                return false;", post);
            return r is bool b && b;
        }
        catch { return false; }
    }

    private static string ReactionState(IWebDriver driver, IWebElement post)
    {
        try
        {
            object r = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var root = arguments[0] || document; var out = [];
                root.querySelectorAll('[role=""button""][aria-label]').forEach(function(b){
                    var a = (b.getAttribute('aria-label')||'').normalize('NFC').toLowerCase().trim();
                    var rc = b.getBoundingClientRect(); if (rc.width<=0||rc.height<=0) return;
                    if (a==='like'||a==='thích'||a.indexOf('remove')===0||a.indexOf('bỏ ')===0||a.indexOf('gỡ')===0||a==='love'||a==='yêu thích'||a==='care'||a==='haha'||a==='wow'||a==='sad'||a==='angry'||(b.getAttribute('aria-pressed')==='true'))
                        out.push(a + (b.getAttribute('aria-pressed')==='true' ? '[pressed]' : ''));
                });
                return out.slice(0,6).join(' ; ');", post);
            return r?.ToString() ?? "";
        }
        catch { return ""; }
    }

    /// <summary>
    /// Fast JS lookup of the post's comment textbox: first inside the post, then in a visible dialog (some layouts open the post in a popup).
    /// </summary>
    private static IWebElement FastCommentBox(IWebDriver driver, IWebElement post)
    {
        try
        {
            return FastCommentBoxCore(driver, post);
        }
        catch (StaleElementReferenceException)
        {
            // Facebook re-rendered the post (e.g. the Comment click opened a popup): the old element handle is dead,
            // so search the open dialogs / viewport instead of the stale post.
            try { return FastCommentBoxCore(driver, null); }
            catch (Exception ex2) { Commom.Log("FastCommentBox(retry without post) error: " + ex2.Message); return null; }
        }
        catch (Exception ex)
        {
            Commom.Log("FastCommentBox error: " + ex.Message);
            return null;
        }
    }

    private static IWebElement FastCommentBoxCore(IWebDriver driver, IWebElement post)
    {
        {
            return ((IJavaScriptExecutor)driver).ExecuteScript(@"
                function ok(t) {
                    var a = (t.getAttribute('aria-label') || '').toLowerCase();
                    if (t.closest('[role=""search""]')) return false;
                    if (a.indexOf('search') !== -1 || a.indexOf('tìm kiếm') !== -1) return false;
                    if (t.closest('[data-pagelet*=""ChatTab""], [aria-label*=""Messenger""]')) return false;
                    var r = t.getBoundingClientRect(); if (r.width < 20 || r.height < 5) return false;
                    var st = getComputedStyle(t); if (st.visibility === 'hidden' || st.display === 'none') return false;
                    return true;
                }
                function pick(root) {
                    var tbs = root.querySelectorAll('[role=""textbox""][contenteditable=""true""]');
                    var good = []; for (var i = 0; i < tbs.length; i++) if (ok(tbs[i])) good.push(tbs[i]);
                    for (var j = 0; j < good.length; j++) { var l = (good[j].getAttribute('aria-label') || '').toLowerCase(); if (l.indexOf('comment') !== -1 || l.indexOf('bình luận') !== -1) return good[j]; }
                    return good.length ? good[0] : null;
                }
                var post = arguments[0];
                var r = post ? pick(post) : null;
                if (r) return r;
                var dialogs = document.querySelectorAll('[role=""dialog""]');
                for (var d = dialogs.length - 1; d >= 0; d--) { var x = pick(dialogs[d]); if (x) return x; }
                if (!post) {
                    var all = document.querySelectorAll('[role=""textbox""][contenteditable=""true""]');
                    var best = null, bestD = 1e9, mid = window.innerHeight / 2;
                    for (var k = 0; k < all.length; k++) {
                        var t = all[k]; if (!ok(t)) continue;
                        var l2 = (t.getAttribute('aria-label') || '').toLowerCase();
                        if (l2.indexOf('comment') === -1 && l2.indexOf('bình luận') === -1) continue;
                        var rr = t.getBoundingClientRect(); var dist = Math.abs((rr.top + rr.bottom) / 2 - mid);
                        if (dist < bestD) { bestD = dist; best = t; }
                    }
                    if (best) return best;
                }
                return null;", post) as IWebElement;
        }
    }

    private static string ClickPostCommentButton(IWebDriver driver, IWebElement post)
    {
        try
        {
            object r = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var root = arguments[0] || document;
                var bs = root.querySelectorAll('[role=""button""][aria-label], [role=""button""]');
                var pri = null, alt = null;
                for (var i = 0; i < bs.length; i++) {
                    var b = bs[i]; var rc = b.getBoundingClientRect(); if (rc.width <= 0 || rc.height <= 0) continue;
                    var l = (b.getAttribute('aria-label') || '').normalize('NFC');
                    var t = ((b.innerText || '') + '').trim().toLowerCase();
                    if (/^comment on .+post/i.test(l) || /^b\u00ecnh lu\u1eadn v\u1ec1 b\u00e0i vi\u1ebft/i.test(l) || /^leave a comment/i.test(l) || /^write a comment/i.test(l) || /^vi\u1ebft b\u00ecnh lu\u1eadn/i.test(l)) { pri = pri || b; }
                    else if (t === 'comment' || t === 'b\u00ecnh lu\u1eadn') { alt = alt || b; }
                }
                var target = pri || alt; if (!target) return '';
                target.scrollIntoView({ block: 'center' }); target.click();
                return target.getAttribute('aria-label') || (target.innerText || '').trim();", post);
            return r?.ToString() ?? "";
        }
        catch (Exception ex)
        {
            Commom.Log("ClickPostCommentButton error: " + ex.Message);
            return "";
        }
    }

    private static HashSet<string> ListCommentIds(IWebDriver driver)
    {
        var set = new HashSet<string>();
        try
        {
            object res = ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var out = [];
                document.querySelectorAll('a[href*=""comment_id=""], a[href*=""reply_comment_id=""]').forEach(function(a){
                    var m = a.href.match(/(?:comment_id|reply_comment_id)=(\d+)/); if (m) out.push(m[1]);
                });
                document.querySelectorAll('[data-commentid]').forEach(function(e){ var v = e.getAttribute('data-commentid'); if (v) out.push(v); });
                return out.join(',');");
            foreach (var id in (res?.ToString() ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) set.Add(id);
        }
        catch { }
        return set;
    }

    private static string ExtractCommentId(IWebDriver driver)
    {
        try
        {
            string js = @"
                var links = Array.from(document.querySelectorAll('a[href*=""comment_id=""], a[href*=""reply_comment_id=""]'));
                for (var i = links.length - 1; i >= 0; i--) {
                    var m = links[i].href.match(/(?:comment_id|reply_comment_id)=(\d+)/);
                    if (m && m[1]) return m[1];
                }
                var articles = document.querySelectorAll('[data-commentid]');
                if (articles.length > 0) {
                    return articles[articles.length - 1].getAttribute('data-commentid') || '';
                }
                return '';
            ";
            object res = ((IJavaScriptExecutor)driver).ExecuteScript(js);
            return res?.ToString() ?? "";
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// Pastes text into input using STA Clipboard paste + Ctrl+V with JS input dispatch fallback.
    /// Matches the battle-tested mechanism in EnterPostContentWWW.
    /// </summary>
    private static bool PasteViaClipboard(IWebDriver driver, IWebElement element, string text)
    {
        if (driver == null || element == null) return false;
        if (string.IsNullOrEmpty(text)) return true;

        string normalized = text.Replace("\r", "").Trim();
        if (normalized.Length == 0) return true;

        // Snippet used to verify that the paste really landed in the box
        string snippet = normalized.Split('\n')[0].Trim();
        if (snippet.Length > 20) snippet = snippet.Substring(0, 20);

        try
        {
            try { element.Click(); } catch { }
            try { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", element); } catch { }
            Sleep(0.2);

            // Lock held until the paste has been verified so another worker cannot overwrite the clipboard meanwhile
            lock (_clipboardLock)
            {
                bool[] setClipOk = new bool[1];
                for (int r = 0; r < 5 && !setClipOk[0]; r++)
                {
                    try
                    {
                        if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
                        {
                            try { Clipboard.Clear(); } catch { }
                            Clipboard.SetDataObject(normalized, true, 5, 100);
                            setClipOk[0] = true;
                        }
                        else
                        {
                            Thread staThread = new Thread(() =>
                            {
                                try
                                {
                                    try { Clipboard.Clear(); } catch { }
                                    Clipboard.SetDataObject(normalized, true, 5, 100);
                                    Volatile.Write(ref setClipOk[0], true);
                                }
                                catch { }
                            });
                            staThread.SetApartmentState(ApartmentState.STA);
                            staThread.IsBackground = true;
                            staThread.Start();
                            staThread.Join(1500);
                        }
                    }
                    catch
                    {
                        Thread.Sleep(100);
                    }
                }

                if (Volatile.Read(ref setClipOk[0]))
                {
                    try
                    {
                        element.SendKeys(OpenQA.Selenium.Keys.Control + "v");
                    }
                    catch (Exception ex)
                    {
                        Commom.Log("PasteViaClipboard Ctrl+V error: " + ex.Message);
                    }
                    Sleep(0.5);
                    if (ElementContainsText(driver, element, snippet)) return true;
                    Commom.Log("PasteViaClipboard: Ctrl+V did not land, falling back to JS insertText");
                }
                else
                {
                    Commom.Log("PasteViaClipboard: could not set clipboard, falling back to JS insertText");
                }
            }
        }
        catch (Exception ex)
        {
            Commom.Log("PasteViaClipboard error: " + ex.Message);
        }

        // Fallback: JS execCommand insertText, then direct innerText assignment with input events
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0];
                var val = arguments[1];
                el.focus();
                try { document.execCommand('selectAll', false, null); document.execCommand('delete', false, null); } catch (e) {}
                var ok = false;
                try { ok = document.execCommand('insertText', false, val); } catch (e) { ok = false; }
                if (!ok) {
                    el.innerText = val;
                    el.dispatchEvent(new InputEvent('input', { bubbles: true, inputType: 'insertText', data: val }));
                    el.dispatchEvent(new Event('change', { bubbles: true }));
                }
            ", element, normalized);
            Sleep(0.4);
            if (ElementContainsText(driver, element, snippet)) return true;

            // Last resort: force the text in and fire events
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0];
                var val = arguments[1];
                el.focus();
                el.textContent = val;
                el.dispatchEvent(new InputEvent('input', { bubbles: true, inputType: 'insertText', data: val }));
                el.dispatchEvent(new Event('change', { bubbles: true }));
            ", element, normalized);
            Sleep(0.4);
            if (ElementContainsText(driver, element, snippet)) return true;
            Commom.Log("PasteViaClipboard: text still not present after all fallbacks");
        }
        catch (Exception ex)
        {
            Commom.Log("PasteViaClipboard JS fallback error: " + ex.Message);
        }

        return false;
    }

    /// <summary>
    /// Returns true if the element's text/value contains the snippet (or snippet is empty).
    /// </summary>
    private static int CountTextOnPage(IWebDriver driver, string snippet)
    {
        try
        {
            object res = ((IJavaScriptExecutor)driver).ExecuteScript(
                "var s = arguments[0]; var n = 0; var w = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT, null); var node; while ((node = w.nextNode())) { if (node.nodeValue.indexOf(s) === -1) continue; var p = node.parentElement; if (p && p.closest('[contenteditable=\"true\"], [role=\"textbox\"], textarea')) continue; n++; } return n;", snippet);
            return Convert.ToInt32(res ?? 0);
        }
        catch
        {
            return 0;
        }
    }

    private static string SafeUrl(IWebDriver driver)
    {
        try { return driver.Url; } catch { return ""; }
    }

    private static void SaveCommentScreenshot(IWebDriver driver, string tag)
    {
        try
        {
            string dir = Path.Combine(Commom.smethod_95(), "log", "comment");
            Directory.CreateDirectory(dir);
            Screenshot shot = ((ITakesScreenshot)driver).GetScreenshot();
            string file = Path.Combine(dir, DateTime.Now.ToString("HHmmss") + "_" + tag + ".png");
            shot.SaveAsFile(file);
            Commom.Log("CommentWWW: screenshot " + file);
        }
        catch (Exception ex)
        {
            Commom.Log("CommentWWW: screenshot failed: " + ex.Message);
        }
    }

    private static bool ElementContainsText(IWebDriver driver, IWebElement element, string snippet)
    {
        if (string.IsNullOrEmpty(snippet)) return true;
        try
        {
            object res = ((IJavaScriptExecutor)driver).ExecuteScript(
                "var e = arguments[0]; return (e.innerText || e.value || e.textContent || '');", element);
            string cur = res?.ToString() ?? "";
            return cur.IndexOf(snippet, StringComparison.Ordinal) >= 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Safely clicks an element with smooth scroll and fallback across native click, Actions, and JS click.
    /// </summary>
    private static bool SafeClick(IWebDriver driver, IWebElement element)
    {
        if (element == null) return false;
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", element);
            Sleep(0.3);
        }
        catch { }

        try
        {
            element.Click();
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
                try
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
                    return true;
                }
                catch { }
            }
        }
        return false;
    }

    /// <summary>
    /// Safely hovers over an element using Actions and dispatches JS mouseover/pointer events.
    /// </summary>
    private static IWebElement hoverDockEl;

    private static bool SafeHover(IWebDriver driver, IWebElement element, double hoverSeconds = 1.2, string wantReaction = null)
    {
        if (element == null) return false;
        hoverDockEl = null;
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({behavior: 'instant', block: 'center'});", element);
            Sleep(0.6);
        }
        catch { }

        try
        {
            var hv = new Actions(driver);
            hv.MoveToElement(element, 1, 1).Perform();
            Sleep(0.15);
            hv.MoveToElement(element, 3, 3).Perform();
            Sleep(0.15);
            hv.MoveToElement(element).Perform();
        }
        catch { }

        // Probe on the real page: trusted CDP mouse moves (from outside, then a small jiggle over the button) open the reaction dock
        // even in the narrow window; synthetic/Selenium hover did not.
        try
        {
            var cdpDriver = driver as OpenQA.Selenium.Chrome.ChromeDriver;
            if (cdpDriver != null)
            {
                var pos = ((IJavaScriptExecutor)driver).ExecuteScript("var r=arguments[0].getBoundingClientRect();return [r.left+r.width/2, r.top+r.height/2];", element) as System.Collections.Generic.IList<object>;
                if (pos != null && pos.Count == 2)
                {
                    double cx = Convert.ToDouble(pos[0]), cy = Convert.ToDouble(pos[1]);
                    Action<double, double> mv = (mx, my) => cdpDriver.ExecuteChromeCommand("Input.dispatchMouseEvent", new System.Collections.Generic.Dictionary<string, object> { { "type", "mouseMoved" }, { "x", mx }, { "y", my } });
                    mv(5, 5);
                    Sleep(0.3);
                    foreach (double d in new[] { -6.0, -3.0, 0.0, 2.0, 0.0 })
                    {
                        mv(cx + d, cy + d / 2);
                        Sleep(0.35);
                    }
                    Sleep(0.6);
                    object diag = ((IJavaScriptExecutor)driver).ExecuteScript("var o=[];document.querySelectorAll('[role=toolbar],[role=dialog]').forEach(function(d){var r=d.getBoundingClientRect();if(r.width>0&&r.height<120)o.push((d.getAttribute('aria-label')||'')+'@'+Math.round(r.x)+','+Math.round(r.y))});return 'vp='+innerWidth+'x'+innerHeight+' hasFocus='+document.hasFocus()+' vis='+document.visibilityState+' docks=['+o.join(';')+']';");
                    Commom.Log("SafeHover CDP: moved to " + Math.Round(cx) + "," + Math.Round(cy) + " -> " + diag);
                    if (wantReaction != null)
                    {
                        // the dock is only open while the mouse stays on the button: grab the wanted reaction right now
                        hoverDockEl = FindReactionElementInDock(driver, wantReaction);
                        if (hoverDockEl != null) return true;
                    }
                }
            }
        }
        catch (Exception ex) { Commom.Log("SafeHover CDP: " + ex.Message); }

        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                var el = arguments[0];
                var rect = el.getBoundingClientRect();
                var cx = rect.left + rect.width / 2;
                var cy = rect.top + rect.height / 2;
                var opts = { bubbles: true, cancelable: true, view: window, clientX: cx, clientY: cy };
                el.dispatchEvent(new MouseEvent('mouseenter', opts));
                el.dispatchEvent(new MouseEvent('mouseover', opts));
                el.dispatchEvent(new PointerEvent('pointerover', opts));
                el.dispatchEvent(new PointerEvent('pointerenter', opts));
            ", element);
        }
        catch { }

        Sleep(hoverSeconds);
        return true;
    }

    /// <summary>
    /// Queries element matching any of the specified CSS selectors.
    /// </summary>
    private static IWebElement FindElementByMultipleSelectors(ISearchContext context, params string[] cssSelectors)
    {
        if (context == null) return null;
        foreach (var selector in cssSelectors)
        {
            try
            {
                var elements = context.FindElements(By.CssSelector(selector));
                var visible = elements.FirstOrDefault(e => {
                    try { return e.Displayed && e.Enabled; } catch { return false; }
                });
                if (visible != null) return visible;
            }
            catch { }
        }
        return null;
    }

    /// <summary>
    /// Finds element containing specific inner text or aria-label within a container.
    /// </summary>
    private static IWebElement FindElementByText(IWebDriver driver, string containerSelector, string[] searchTexts, string tag = "*")
    {
        try
        {
            string js = @"
                var container = arguments[0] ? document.querySelector(arguments[0]) : document;
                if (!container) return null;
                var tag = arguments[1] || '*';
                var texts = arguments[2] || [];
                var elements = container.querySelectorAll(tag);
                for (var i = 0; i < elements.length; i++) {
                    var el = elements[i];
                    var t = (el.innerText || el.textContent || '').trim().toLowerCase();
                    var aria = (el.getAttribute('aria-label') || '').trim().toLowerCase();
                    for (var j = 0; j < texts.length; j++) {
                        var target = texts[j].toLowerCase();
                        if (t === target || aria === target || t.indexOf(target) !== -1 || aria.indexOf(target) !== -1) {
                            return el;
                        }
                    }
                }
                return null;
            ";
            var res = ((IJavaScriptExecutor)driver).ExecuteScript(js, containerSelector, tag, searchTexts);
            return res as IWebElement;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Normalizes reaction type string to standard capitalized name (Like, Love, Care, Haha, Wow, Sad, Angry).
    /// </summary>
    private static string NormalizeReaction(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "Like";
        if (input.Contains("|") || input.Contains(","))
        {
            var parts = input.Split(new[] { '|', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0)
            {
                input = parts[_rand.Next(0, parts.Length)].Trim();
            }
        }
        string s = input.Trim().ToLowerInvariant();
        if (s == "0" || s == "like" || s == "thích") return "Like";
        if (s == "1" || s == "love" || s == "yêu thích" || s == "tim") return "Love";
        if (s == "2" || s == "care" || s == "thương thương") return "Care";
        if (s == "3" || s == "haha" || s == "cười") return "Haha";
        if (s == "4" || s == "wow") return "Wow";
        if (s == "5" || s == "sad" || s == "buồn") return "Sad";
        if (s == "6" || s == "angry" || s == "phẫn nộ") return "Angry";

        if (s.Length > 0)
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        return "Like";
    }

    /// <summary>
    /// Maps reaction name to Facebook numeric reaction code for mfb and mbasic.
    /// </summary>
    private static string GetReactionCode(string reaction)
    {
        switch (reaction)
        {
            case "Love": return "2";
            case "Care": return "16";
            case "Haha": return "4";
            case "Wow": return "3";
            case "Sad": return "7";
            case "Angry": return "8";
            default: return "1"; // Like
        }
    }

    /// <summary>
    /// Case-insensitive property extraction from JObject.
    /// </summary>
    private static string GetString(JObject obj, string key, string defaultValue = "")
    {
        if (obj == null) return defaultValue;
        if (obj.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out JToken token))
        {
            return token?.ToString() ?? defaultValue;
        }
        return defaultValue;
    }

    /// <summary>
    /// Case-insensitive integer extraction from JObject.
    /// </summary>
    private static int GetInt(JObject obj, string key, int defaultValue = 0)
    {
        if (obj == null) return defaultValue;
        if (obj.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out JToken token))
        {
            if (int.TryParse(token?.ToString(), out int val))
                return val;
        }
        return defaultValue;
    }

    #endregion
}
