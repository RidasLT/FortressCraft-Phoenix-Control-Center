using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml;
using Steamworks;

// Updates Workshop item 3861377380 through the logged-in Steam client, with the same Steam calls as the game's own upload.
// It cannot create an item, never touches the cover, the tags or the visibility, and stops if the item is not the expected one.
//   WorkshopUpdate check                                         prints the item, changes nothing
//   WorkshopUpdate unique                                        removes pictures that are there twice, keeps the later one
//   WorkshopUpdate fetch   <new folder>                          downloads the public content like a subscriber and copies it there
//   WorkshopUpdate plan    <content folder> <picture folder>     checks everything that would be sent, changes nothing
//   WorkshopUpdate publish <content folder> <picture folder>     sends it. Can be repeated: pictures that are there are skipped
static class Program
{
    const string Id = "InferSSD.PhoenixControlCenter", Title = "Phoenix Control Center", OldTitle = "Advanced Graphics Control Center";
    static readonly AppId_t App = new AppId_t(1038080);
    static readonly PublishedFileId_t Item = new PublishedFileId_t(3861377380);
    // Menu pictures of 0.3.3 ("ULTRA GI", Diagnostics), by the SHA-1 that Steam puts into their address.
    static readonly string[] Outdated = { "79C204764420B475A2A34AC87DE1C6FAEBE86F4B", "3EE15298AEC01259384AC8AAF2396A5165CDB12B" };
    class Stop : Exception { public Stop(string m) : base(m) { } }
    static void Need(bool ok, string why) { if (!ok) throw new Stop(why); }

    static T Wait<T>(SteamAPICall_t call, int seconds, string what)
    {
        T value = default; bool done = false, io = false;
        using var cr = CallResult<T>.Create((r, f) => { value = r; io = f; done = true; });
        cr.Set(call);
        for (var end = DateTime.UtcNow.AddSeconds(seconds); !done && DateTime.UtcNow < end; Thread.Sleep(100)) SteamAPI.RunCallbacks();
        Need(done, what + ": no answer from Steam, run check before anything else"); Need(!io, what + ": connection failure");
        return value;
    }

    static List<SteamUGCDetails_t> Mine()
    {
        var all = new List<SteamUGCDetails_t>();
        for (uint page = 1; ; page++)
        {
            var q = SteamUGC.CreateQueryUserUGCRequest(SteamUser.GetSteamID().GetAccountID(), EUserUGCList.k_EUserUGCList_Published,
                EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items, EUserUGCListSortOrder.k_EUserUGCListSortOrder_CreationOrderDesc, App, App, page);
            SteamUGC.SetAllowCachedResponse(q, 0);
            var r = Wait<SteamUGCQueryCompleted_t>(SteamUGC.SendQueryUGCRequest(q), 60, "list of items");
            Need(r.m_eResult == EResult.k_EResultOK, "list of items: " + r.m_eResult);
            for (uint i = 0; i < r.m_unNumResultsReturned; i++) { SteamUGC.GetQueryUGCResult(r.m_handle, i, out var d); all.Add(d); }
            SteamUGC.ReleaseQueryUGCRequest(q);
            if (r.m_unNumResultsReturned == 0 || all.Count >= r.m_unTotalMatchingResults) return all;
        }
    }

    sealed class State { public SteamUGCDetails_t D; public string Cover; public ulong Subscribers, Comments; public List<(string Name, string Url)> Pictures = new(); }
    static State Get()
    {
        var q = SteamUGC.CreateQueryUGCDetailsRequest(new[] { Item }, 1);
        SteamUGC.SetReturnLongDescription(q, true); SteamUGC.SetReturnAdditionalPreviews(q, true); SteamUGC.SetAllowCachedResponse(q, 0);
        var r = Wait<SteamUGCQueryCompleted_t>(SteamUGC.SendQueryUGCRequest(q), 60, "item");
        Need(r.m_eResult == EResult.k_EResultOK && r.m_unNumResultsReturned == 1, "item: " + r.m_eResult);
        var s = new State(); SteamUGC.GetQueryUGCResult(q, 0, out s.D); Need(s.D.m_eResult == EResult.k_EResultOK, "item: " + s.D.m_eResult);
        SteamUGC.GetQueryUGCPreviewURL(q, 0, out s.Cover, 1024);
        SteamUGC.GetQueryUGCStatistic(q, 0, EItemStatistic.k_EItemStatistic_NumSubscriptions, out s.Subscribers);
        SteamUGC.GetQueryUGCStatistic(q, 0, EItemStatistic.k_EItemStatistic_NumComments, out s.Comments);
        for (uint i = 0; i < SteamUGC.GetQueryUGCNumAdditionalPreviews(q, 0); i++)
        { SteamUGC.GetQueryUGCAdditionalPreview(q, 0, i, out string url, 1024, out string name, 260, out _); s.Pictures.Add((name, url)); }
        SteamUGC.ReleaseQueryUGCRequest(q); return s;
    }

    static void Print(State s)
    {
        Console.WriteLine($"item {s.D.m_nPublishedFileId} '{s.D.m_rgchTitle}' {s.D.m_eVisibility} tags={s.D.m_rgchTags} bytes={s.D.m_nFileSize} updated={DateTimeOffset.FromUnixTimeSeconds(s.D.m_rtimeUpdated):u}");
        Console.WriteLine($"subscribers={s.Subscribers} comments={s.Comments} votes={s.D.m_unVotesUp}/{s.D.m_unVotesDown} description={s.D.m_rgchDescription.Length} characters\ncover {s.D.m_nPreviewFileSize} bytes {s.Cover}");
        for (int i = 0; i < s.Pictures.Count; i++) Console.WriteLine($"picture {i} {s.Pictures[i].Name} {s.Pictures[i].Url}{(Old(s.Pictures[i].Url) ? "  OUTDATED" : "")}");
    }
    static bool Old(string url) => Outdated.Any(h => url.Contains(h, StringComparison.OrdinalIgnoreCase));

    static void Submit(UGCUpdateHandle_t h, string note, string what)
    {
        var r = Wait<SubmitItemUpdateResult_t>(SteamUGC.SubmitItemUpdate(h, note), 600, what);
        Console.WriteLine($"{what}: {r.m_eResult} needsAgreement={r.m_bUserNeedsToAcceptWorkshopLegalAgreement}");
        Need(r.m_eResult == EResult.k_EResultOK, what + " failed");
    }

    static int Main(string[] a)
    {
        string mode = a.Length > 0 ? a[0] : "";
        if (!(mode is "check" or "unique" && a.Length == 1) && !(mode == "fetch" && a.Length == 2) && !(mode is "plan" or "publish" && a.Length == 3)) { Console.WriteLine("usage: check | plan <content> <pictures> | publish <content> <pictures>"); return 1; }
        if (!SteamAPI.Init()) { Console.WriteLine("SteamAPI.Init failed"); return 2; }
        try
        {
            Need(SteamUtils.GetAppID() == App && SteamUser.BLoggedOn(), "wrong app or not logged on");
            var mine = Mine(); var before = Get(); Print(before);
            foreach (var d in mine.Where(d => d.m_nPublishedFileId != Item)) Console.WriteLine($"other item {d.m_nPublishedFileId} '{d.m_rgchTitle}' {d.m_eVisibility}");
            Need(before.D.m_ulSteamIDOwner == SteamUser.GetSteamID().m_SteamID && mine.Any(d => d.m_nPublishedFileId == Item), "the logged-in account does not own the item");
            Console.WriteLine("PASS the logged-in account owns the item");
            if (mode == "check") return 0;
            if (mode == "unique")
            {
                // The last part of the address is the SHA-1 of the picture.
                string Hash(int i) => before.Pictures[i].Url.TrimEnd('/').Split('/').Last();
                for (int i = before.Pictures.Count - 1; i >= 0; i--)
                    if (Enumerable.Range(i + 1, before.Pictures.Count - i - 1).Any(j => Hash(j) == Hash(i)))
                    {
                        var u = SteamUGC.StartItemUpdate(App, Item); Need(SteamUGC.RemoveItemPreview(u, (uint)i), "removal refused");
                        Submit(u, null, $"removed duplicate {i} {before.Pictures[i].Name}");
                    }
                Thread.Sleep(4000); Print(Get()); return 0;
            }
            if (mode == "fetch")
            {
                Need(!Directory.Exists(a[1]), "the folder exists already"); Need(SteamUGC.DownloadItem(Item, true), "download refused");
                bool ready = false; for (var end = DateTime.UtcNow.AddSeconds(80); !ready && DateTime.UtcNow < end; Thread.Sleep(500))
                { SteamAPI.RunCallbacks(); uint f = SteamUGC.GetItemState(Item); ready = (f & (uint)EItemState.k_EItemStateInstalled) != 0 && (f & (uint)(EItemState.k_EItemStateNeedsUpdate | EItemState.k_EItemStateDownloading | EItemState.k_EItemStateDownloadPending)) == 0; }
                Need(ready && SteamUGC.GetItemInstallInfo(Item, out ulong onDisk, out string from, 1024, out uint stamp), "not downloaded in time");
                SteamUGC.GetItemInstallInfo(Item, out onDisk, out from, 1024, out stamp);
                Console.WriteLine($"downloaded {onDisk} bytes, version {DateTimeOffset.FromUnixTimeSeconds(stamp):u}, state {(EItemState)SteamUGC.GetItemState(Item)}, {from}");
                Directory.CreateDirectory(a[1]);
                foreach (var f in Directory.GetFiles(from, "*", SearchOption.AllDirectories)) { var to = Path.Combine(a[1], Path.GetRelativePath(from, f)); Directory.CreateDirectory(Path.GetDirectoryName(to)); File.Copy(f, to); Console.WriteLine("file " + Path.GetRelativePath(from, f)); }
                return 0;
            }

            Need(before.D.m_rgchTitle == OldTitle || before.D.m_rgchTitle == Title, "unexpected title");
            Need(before.D.m_eVisibility == ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic, "the item is not Public");
            string content = Path.GetFullPath(a[1]);
            var files = Directory.GetFiles(content, "*", SearchOption.AllDirectories);
            Need(files.Select(Path.GetFileName).OrderBy(n => n, StringComparer.Ordinal).SequenceEqual(new[] { "mod.config", "plugin_" + Id + ".dll" }), "the content folder must hold exactly mod.config and the plugin");
            var x = new XmlDocument(); x.Load(Path.Combine(content, "mod.config")); string V(string n) => x.SelectSingleNode("/ModConfiguration/" + n).InnerText;
            Need(V("Id") == Id && V("Name") == Title && V("Version") == "1" && V("Visability") == "Public", "not the prepared mod.config");
            string text = V("Description").Replace("\r\n", "\n"), note = V("ChangeNode"); int bytes = System.Text.Encoding.UTF8.GetByteCount(text); Need(bytes < 8000, "description too long");
            var pictures = Directory.GetFiles(Path.GetFullPath(a[2])).Where(p => Path.GetFileName(p)[0] == '0' && Path.GetExtension(p) is ".png" or ".jpg").OrderBy(p => p, StringComparer.Ordinal).ToArray();
            Need(pictures.Length == 3 && pictures.All(p => new FileInfo(p).Length < 1000000), "three pictures below 1 MB expected");
            long size = files.Sum(f => new FileInfo(f).Length);
            Console.WriteLine($"to send: title '{Title}', description {bytes} bytes, content {size} bytes, note '{note}'\nremove {before.Pictures.Count(p => Old(p.Url))} outdated pictures, add {string.Join(", ", pictures.Select(Path.GetFileName))}");
            if (mode == "plan") return 0;

            var h = SteamUGC.StartItemUpdate(App, Item);
            Need(SteamUGC.SetItemTitle(h, Title) && SteamUGC.SetItemDescription(h, text) && SteamUGC.SetItemContent(h, content), "a value was refused");
            Submit(h, note, "mod, title, description");
            for (int i = before.Pictures.Count - 1; i >= 0; i--) // from the end, so that the other numbers stay valid
                if (Old(before.Pictures[i].Url))
                {
                    h = SteamUGC.StartItemUpdate(App, Item); Need(SteamUGC.RemoveItemPreview(h, (uint)i), "removal refused");
                    Submit(h, null, "removed outdated picture " + before.Pictures[i].Name);
                }
            foreach (var p in pictures.Where(p => !before.Pictures.Any(b => b.Name == Path.GetFileName(p)))) // one by one, so that Steam keeps the order
            {
                h = SteamUGC.StartItemUpdate(App, Item); Need(SteamUGC.AddItemPreviewFile(h, p, EItemPreviewType.k_EItemPreviewType_Image), "picture refused");
                Submit(h, null, Path.GetFileName(p));
            }

            Thread.Sleep(5000); var now = Get(); Print(now); bool all = true;
            void Check(bool ok, string w) { all &= ok; Console.WriteLine((ok ? "PASS " : "FAIL ") + w); }
            Check(now.D.m_nPublishedFileId == Item && now.D.m_rgchTitle == Title, "same item, new title");
            Check(now.D.m_eVisibility == ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic, "Public");
            Check(now.D.m_rgchDescription.Replace("\r\n", "\n") == text, "description identical");
            Check(now.D.m_nFileSize == size, $"content {now.D.m_nFileSize} of {size} bytes");
            Check(now.Cover == before.Cover && now.D.m_nPreviewFileSize == before.D.m_nPreviewFileSize, "cover unchanged");
            Check(now.D.m_rgchTags.Split(',').OrderBy(t => t).SequenceEqual(before.D.m_rgchTags.Split(',').OrderBy(t => t)), "tags unchanged: " + now.D.m_rgchTags);
            Check(!now.Pictures.Any(p => Old(p.Url)) && now.Pictures.Select(p => p.Name).TakeLast(3).SequenceEqual(pictures.Select(Path.GetFileName)), "gallery: outdated pictures gone, three new ones in order at the end");
            Check(before.Pictures.Where(p => !Old(p.Url)).All(p => now.Pictures.Any(n => n.Url == p.Url)), "other pictures kept");
            Check(now.Subscribers >= before.Subscribers && now.Comments >= before.Comments, "subscribers and comments kept");
            var later = Mine();
            Check(later.Count == mine.Count && mine.Where(d => d.m_nPublishedFileId != Item).All(d => later.Any(e => e.m_nPublishedFileId == d.m_nPublishedFileId && e.m_rtimeUpdated == d.m_rtimeUpdated && e.m_rgchTitle == d.m_rgchTitle && e.m_nFileSize == d.m_nFileSize && e.m_eVisibility == d.m_eVisibility)), "no new item, other items unchanged");
            return all ? 0 : 5;
        }
        catch (Stop e) { Console.WriteLine("STOPPED: " + e.Message); return 4; }
        finally { SteamAPI.Shutdown(); }
    }
}
