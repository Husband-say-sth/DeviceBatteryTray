using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace PeripheralBattery
{
    internal static class NameResolver
    {
        public const int Version = 5;

        // 已核验的型号/系列品牌别名（联网核对过）；优先于在线搜索，保证常见外设立即显示品牌。
        private static readonly string[][] ModelBrandRules = new string[][]
        {
            new string[] { @"^WAVE\s*75\b", "PMO WAVE75" },
            new string[] { @"^AKC087\b", "黑爵 AKC087" },
            new string[] { @"^NUT108\b", "维咖 NUT108" },
            new string[] { @"^K98\b", "珂芝 K98" },
            new string[] { @"^VEGA108\b", "维咖 VEGA108" },
            new string[] { @"^OG104\b", "腹灵 OG104" },
            new string[] { @"^F99\b", "狼蛛 F99" },
            new string[] { @"^RECCAZR\b", "雷咖泽" },
            new string[] { @"^HXG\b", "黑峡谷" }
        };

        private static DateTime lastNetworkSearchUtc = DateTime.MinValue;

        // 常见品牌/系列的官方中文名；命中后直接使用，避免机器翻译把系列名翻错。
        private static readonly string[][] Phrases = new string[][]
        {
            new string[] { "Razer Viper V3 Pro", "雷蛇毒蝰 V3 专业版" },
            new string[] { "Razer Viper V3", "雷蛇毒蝰 V3" },
            new string[] { "Razer DeathAdder V3 Pro", "雷蛇炼狱蝰蛇 V3 专业版" },
            new string[] { "Razer DeathAdder", "雷蛇炼狱蝰蛇" },
            new string[] { "Razer Basilisk", "雷蛇巴塞利斯蛇" },
            new string[] { "Razer BlackWidow", "雷蛇黑寡妇" },
            new string[] { "Razer Huntsman", "雷蛇猎魂光蛛" },
            new string[] { "Razer Kraken", "雷蛇北海巨妖" },
            new string[] { "Razer Barracuda", "雷蛇梭鱼" },
            new string[] { "Razer Viper", "雷蛇毒蝰" },
            new string[] { "Razer", "雷蛇" },
            new string[] { "Flydigi Apex", "飞智八爪鱼" },
            new string[] { "Flydigi Vader", "飞智黑武士" },
            new string[] { "Flydigi Direwolf", "飞智狼蛛" },
            new string[] { "Flydigi", "飞智" },
            new string[] { "Vader", "飞智黑武士" },
            new string[] { "8BitDo Ultimate", "八位堂 Ultimate" },
            new string[] { "8BitDo Retro", "八位堂 Retro" },
            new string[] { "8BitDo", "八位堂" },
            new string[] { "GameSir", "盖世小鸡" },
            new string[] { "BEITONG", "北通" },
            new string[] { "Logitech", "罗技" },
            new string[] { "Logi", "罗技" },
            new string[] { "HUAWEI", "华为" },
            new string[] { "VEGA108", "维咖 VEGA108" },
            new string[] { "DualSense", "索尼 DualSense" },
            new string[] { "ZD Classic Legend Wireless Controller", "致动经典传奇" },
            new string[] { "Xbox 360 Wireless Controller (2.4G)", "致动经典传奇" },
            new string[] { "Xbox 360 Controller for Windows", "致动经典传奇" },
            new string[] { "Xbox 360 For Windows", "致动经典传奇" },
            new string[] { "PiXiu", "貔貅" },
            new string[] { "Wireless", "无线" },
            new string[] { "Keyboard", "键盘" },
            new string[] { "Mouse", "鼠标" },
            new string[] { "Gamepad", "手柄" },
            new string[] { "Controller", "手柄" },
            new string[] { "Headset", "耳机" },
            new string[] { "Headphones", "耳机" },
            new string[] { "Earbuds", "耳机" }
        };

        // 常见外设品牌中文名：搜索标题里命中品牌并和型号同时出现时，把品牌补到型号前面。
        private static readonly string[] ChineseBrands = new string[]
        {
            "黑爵", "维咖", "珂芝", "迈从", "狼蛛", "达尔优", "雷蛇", "罗技", "华为", "飞智", "北通", "盖世小鸡", "八位堂",
            "艾石头", "新盟", "狼派", "雷柏", "高斯", "腹灵", "首席玩家", "重力星球", "洛斐", "阿米洛", "杜伽", "御斧",
            "贱驴", "红龙", "赛睿", "海盗船", "华硕", "微星", "技嘉", "惠普", "戴尔", "联想", "机械师", "雷神",
            "漫步者", "声阔", "倍思", "绿联", "闪极", "牧马人", "前行者", "双飞燕", "多彩", "爱国者", "冰豹", "卓威",
            "黑峡谷", "雷咖泽", "腹灵"
        };

        private static readonly HashSet<string> NonBrandWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "the", "for", "and", "with", "rgb", "pro", "ultra", "plus", "max", "mini", "lite", "new", "hot", "best",
            "wireless", "mechanical", "keyboard", "keyboards", "mouse", "mice", "gaming", "game", "custom", "swappable",
            "bluetooth", "type", "usb", "win", "mac", "windows", "android", "ios", "pbt", "abs",
            "bt", "kb", "wave"
        };

        private static readonly Regex MultiSpace = new Regex(@"\s+", RegexOptions.Compiled);
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer();
        private static readonly Dictionary<string, string> SearchCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static NameResolver()
        {
            try
            {
                // 兼容 .NET 4.0 默认不启用 TLS 1.2 的情况（联网查询需要）。
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | (SecurityProtocolType)192;
            }
            catch { }
        }

        public static string ResolveOnline(string englishName, string kind)
        {
            string term = Clean(englishName);
            if (term.Length == 0) return "";

            // 纯中文名无需再查。
            if (IsAllCjk(term)) return term;

            string known = ResolveOffline(term);
            if (!string.IsNullOrEmpty(known)) return Clean(known);

            // 先按型号联网搜索品牌（例如未知型号 → 搜索标题里的中文品牌），再走在线翻译。
            string searched = SearchBrandOnline(term, kind);
            if (!string.IsNullOrEmpty(searched)) return Clean(searched);

            // 内置词表和在线搜索都未识别时，再走在线翻译。
            string online = TranslateOnline(term);
            if (!string.IsNullOrEmpty(online)) return Clean(online);

            // 网络不可用或没有中文译名时，保留英文原名。
            return term;
        }

        // 不联网的本地识别：命中已核验的型号品牌或内置词表时返回结果，否则返回 null。
        public static string ResolveOffline(string englishName)
        {
            string term = Clean(englishName);
            if (term.Length == 0) return null;
            if (IsAllCjk(term)) return term;

            foreach (string[] rule in ModelBrandRules)
            {
                if (rule == null || rule.Length < 2) continue;
                if (Regex.IsMatch(term, rule[0], RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                {
                    string replaced = Regex.Replace(term, rule[0], rule[1], RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                    return Clean(replaced);
                }
            }

            string mapped = ApplyGlossary(term);
            if (HasCjk(mapped)) return mapped;
            return null;
        }

        private static string ApplyGlossary(string term)
        {
            string result = term;
            foreach (string[] pair in Phrases)
            {
                if (pair == null || pair.Length < 2) continue;
                string pattern = Regex.Escape(pair[0]);
                result = Regex.Replace(result, pattern, pair[1], RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            }
            return Clean(result);
        }

        private static string SearchBrandOnline(string term, string kind)
        {
            string cacheKey = kind + "|" + term;
            lock (SearchCache)
            {
                string cached;
                if (SearchCache.TryGetValue(cacheKey, out cached)) return cached;
            }

            List<string> queries = BuildSearchQueries(term, kind);
            string modelToken = ExtractModelToken(term);
            string modelKey = RemoveSpaces(modelToken).ToLowerInvariant();
            string result = null;

            foreach (string query in queries)
            {
                string text = FetchSearchText(query);
                if (string.IsNullOrEmpty(text)) continue;
                string brand = PickBrand(text, term, modelKey);
                if (!string.IsNullOrEmpty(brand))
                {
                    result = ComposeWithBrand(term, brand);
                    StateStore.Log("name search online: " + term + " => " + result + " (query=" + query + ", brand=" + brand + ")");
                    break;
                }
            }

            lock (SearchCache) SearchCache[cacheKey] = result;
            return result;
        }

        private static List<string> BuildSearchQueries(string term, string kind)
        {
            List<string> queries = new List<string>();
            string suffix = "品牌";
            string k = (kind ?? "").ToLowerInvariant();
            if (k == "keyboard") suffix = "键盘";
            else if (k == "mouse") suffix = "鼠标";
            else if (k == "gamepad") suffix = "手柄";
            else if (k == "headset") suffix = "耳机";

            string baseName = Regex.Replace(term, @"-\d+$", "").Trim();
            if (baseName.Length == 0) baseName = term;
            queries.Add(baseName + " " + suffix);

            string model = ExtractModelToken(baseName);
            if (model.Length > 0)
            {
                string q2 = model + " " + suffix;
                if (!string.Equals(RemoveSpaces(q2), RemoveSpaces(queries[0]), StringComparison.OrdinalIgnoreCase))
                    queries.Add(q2);
            }
            return queries;
        }

        private static string ExtractModelToken(string term)
        {
            if (string.IsNullOrEmpty(term)) return "";
            Match m = Regex.Match(term, @"[A-Za-z]{1,10}[-\s]?\d{1,5}[A-Za-z0-9]*");
            if (m.Success) return m.Value.Trim();
            return "";
        }

        private static string FetchSearchText(string query)
        {
            // 优先使用对脚本请求较宽容的移动端搜索页；某个入口被风控/超时就切换到下一个。
            string[] entryPoints = new string[]
            {
                "https://m.sogou.com/web/searchList.jsp?keyword=",
                "https://quark.sm.cn/s?q=",
                "https://m.so.com/s?q="
            };
            foreach (string prefix in entryPoints)
            {
                try
                {
                    lock (SearchCache)
                    {
                        double elapsed = (DateTime.UtcNow - lastNetworkSearchUtc).TotalMilliseconds;
                        if (elapsed < 900) System.Threading.Thread.Sleep((int)(900 - elapsed));
                        lastNetworkSearchUtc = DateTime.UtcNow;
                    }

                    string url = prefix + Uri.EscapeDataString(query);
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    req.Method = "GET";
                    req.Timeout = 5000;
                    req.ReadWriteTimeout = 5000;
                    req.UserAgent = "Mozilla/5.0 (Linux; Android 12; Pixel 6) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36";
                    req.Accept = "text/html,application/xhtml+xml";
                    req.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9");
                    string html;
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (System.IO.Stream stream = resp.GetResponseStream())
                    using (System.IO.StreamReader reader = new System.IO.StreamReader(stream, Encoding.UTF8))
                    {
                        html = reader.ReadToEnd();
                    }
                    // 风控/验证码页面通常很短，直接跳过换下一个入口。
                    if (string.IsNullOrEmpty(html) || html.Length < 15000) continue;
                    string plain = Regex.Replace(html, @"<script[\s\S]*?</script>|<style[\s\S]*?</style>", " ");
                    plain = Regex.Replace(plain, @"<[^>]+>", " ");
                    plain = WebUtility.HtmlDecode(plain);
                    plain = MultiSpace.Replace(plain, " ").Trim();
                    if (plain.Length > 60000) plain = plain.Substring(0, 60000);
                    if (plain.Length > 200) return plain;
                }
                catch (Exception ex)
                {
                    StateStore.Log("name search attempt failed (" + prefix + "): " + ex.Message);
                }
            }
            return "";
        }

        private static string PickBrand(string text, string term, string modelKey)
        {
            Dictionary<string, int> scores = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            string looseModel = modelKey.Length >= 2 ? LoosePattern(modelKey) : "";
            string baseKey = RemoveSpaces(Regex.Replace(term, @"-\d+$", "")).ToLowerInvariant();

            // 1) 中文品牌名：要求品牌上下文窗口里同时出现型号，避免把页面上的无关品牌算进来。
            foreach (string brand in ChineseBrands)
            {
                int idx = 0;
                int found = 0;
                while (found < 4)
                {
                    int at = text.IndexOf(brand, idx, StringComparison.OrdinalIgnoreCase);
                    if (at < 0) break;
                    int a = Math.Max(0, at - 70);
                    int b = Math.Min(text.Length, at + brand.Length + 70);
                    string window = RemoveSpaces(text.Substring(a, b - a)).ToLowerInvariant();
                    bool nearModel = (modelKey.Length >= 2 && window.IndexOf(modelKey, StringComparison.Ordinal) >= 0) ||
                                     (baseKey.Length >= 4 && window.IndexOf(baseKey, StringComparison.Ordinal) >= 0);
                    if (nearModel)
                    {
                        AddScore(scores, brand, 2);
                        found++;
                    }
                    idx = at + brand.Length;
                }
            }

            // 2) 型号前面紧挨着的英文品牌词（如 PMO WAVE75、AJAZZ AKC087）。
            if (looseModel.Length > 0)
            {
                MatchCollection ms = Regex.Matches(text,
                    @"(?<![A-Za-z0-9])([A-Za-z][A-Za-z0-9]{1,12})\s*(?=" + looseModel + @")",
                    RegexOptions.IgnoreCase);
                foreach (Match m in ms)
                {
                    string token = m.Groups[1].Value.Trim();
                    if (token.Length < 2 || NonBrandWords.Contains(token)) continue;
                    string compactTerm = RemoveSpaces(term).ToLowerInvariant();
                    if (compactTerm.IndexOf(token.ToLowerInvariant(), StringComparison.Ordinal) >= 0) continue;
                    AddScore(scores, token, 1);
                }
            }

            if (scores.Count == 0) return null;

            string best = null;
            int bestScore = 0;
            foreach (KeyValuePair<string, int> kv in scores)
            {
                bool isChinese = HasCjk(kv.Key);
                int sc = kv.Value;
                if (!isChinese && sc < 1) continue;
                if (sc > bestScore || (sc == bestScore && isChinese && best != null && !HasCjk(best)))
                {
                    best = kv.Key;
                    bestScore = sc;
                }
            }
            return best;
        }

        private static void AddScore(Dictionary<string, int> scores, string key, int value)
        {
            int cur;
            scores.TryGetValue(key, out cur);
            scores[key] = cur + value;
        }

        private static string LoosePattern(string compact)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < compact.Length; i++)
            {
                if (i > 0) sb.Append(@"\s*");
                sb.Append(Regex.Escape(compact[i].ToString()));
            }
            return sb.ToString();
        }

        private static string ComposeWithBrand(string term, string brand)
        {
            if (string.IsNullOrEmpty(brand)) return term;
            string compactTerm = RemoveSpaces(term).ToLowerInvariant();
            string compactBrand = RemoveSpaces(brand).ToLowerInvariant();
            if (compactTerm.IndexOf(compactBrand, StringComparison.Ordinal) >= 0) return term;
            return brand + " " + term;
        }

        private static string RemoveSpaces(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            StringBuilder sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (!char.IsWhiteSpace(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        private static string TranslateOnline(string term)
        {
            HttpWebRequest req = null;
            try
            {
                string url = "https://api.mymemory.translated.net/get?q=" + Uri.EscapeDataString(term) + "&langpair=en|zh-CN";
                req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Timeout = 6000;
                req.ReadWriteTimeout = 6000;
                req.UserAgent = "DeviceBatteryTray/1.0";
                string text;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (System.IO.Stream stream = resp.GetResponseStream())
                using (System.IO.StreamReader reader = new System.IO.StreamReader(stream, Encoding.UTF8))
                {
                    text = reader.ReadToEnd();
                }
                if (string.IsNullOrEmpty(text)) return null;
                Dictionary<string, object> root = Serializer.Deserialize<Dictionary<string, object>>(text);
                if (root == null) return null;
                object dataObj;
                if (!root.TryGetValue("responseData", out dataObj)) return null;
                Dictionary<string, object> data = dataObj as Dictionary<string, object>;
                if (data == null) return null;
                object translatedObj;
                if (!data.TryGetValue("translatedText", out translatedObj)) return null;
                string translated = translatedObj as string;
                if (string.IsNullOrEmpty(translated)) return null;
                translated = WebUtility.HtmlDecode(translated).Trim();
                if (translated.IndexOf("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase) >= 0) return null;
                if (translated.Length == 0 || !HasCjk(translated)) return null;
                if (string.Equals(translated, term, StringComparison.OrdinalIgnoreCase)) return null;
                StateStore.Log("name lookup translate: " + term + " => " + translated);
                return translated;
            }
            catch (Exception ex)
            {
                StateStore.Log("name lookup failed (" + term + "): " + ex.Message);
                return null;
            }
        }

        private static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string s = MultiSpace.Replace(text.Trim(), " ");
            // 中文与中文之间的多余空格去掉。
            s = Regex.Replace(s, @"(?<=[\u4e00-\u9fff])\s+(?=[\u4e00-\u9fff])", "");
            return s.Trim();
        }

        private static bool HasCjk(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= 0x4E00 && c <= 0x9FFF) return true;
            }
            return false;
        }

        private static bool IsAllCjk(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            bool has = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= 0x4E00 && c <= 0x9FFF) { has = true; continue; }
                if (char.IsWhiteSpace(c) || char.IsPunctuation(c) || (c >= '0' && c <= '9')) continue;
                return false;
            }
            return has;
        }
    }
}