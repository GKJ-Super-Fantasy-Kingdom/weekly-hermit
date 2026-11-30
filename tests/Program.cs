using System;
using System.Collections.Generic;
using System.Linq;
using WeeklyHermit;

static void Check(bool condition, string description)
{
    if (!condition) throw new Exception(description);
    Console.WriteLine("PASS " + description);
}

var days = Enumerable.Range(1, 29);
Check(days.Where(day => Schedule.IsRepeat(day, 7, false)).SequenceEqual(new[] { 9, 16, 23 }),
    "Standard run leaves Day 2 native and adds Days 9, 16 and 23");
Check(days.All(day => !Schedule.IsRepeat(day, 7, true)), "Challenge uses its authored schedule");
Check(!Schedule.IsRepeat(2, 1, false) && Schedule.IsRepeat(3, 1, false)
    && Schedule.IsRepeat(12, 5, false), "Configured interval is anchored to Day 2");
Check(days.All(day => !Schedule.IsRepeat(day, 7, false, enabled: false, firstReturnDay: 4)),
    "Disabling repeats overrides a custom first return day");
Check(days.Where(day => Schedule.IsRepeat(day, 5, false, firstReturnDay: 3))
        .SequenceEqual(new[] { 3, 8, 13, 18, 23, 28 }),
    "Explicit first return includes Day 3 and anchors later visits");
Check(days.All(day => !Schedule.IsRepeat(day, 5, true, firstReturnDay: 3))
    && !Schedule.IsRepeat(2, 5, false, firstReturnDay: 3), "Custom schedule leaves native and Challenge visits alone");
Check(days.All(day => Schedule.IsRepeat(day, 7, false, firstReturnDay: 2) == Schedule.IsRepeat(day, 7, false))
    && Schedule.IsRepeat(365, 365, false, firstReturnDay: 365),
    "Invalid early day uses automatic timing and the explicit upper boundary is valid");

static OfferDeck<string> Deck() => new(1234, 16, new List<string> { "A", "B", "C", "D", "E" });
var first = Deck();
var reload = Deck();
var offer = Enumerable.Range(0, 3).Select(_ => first.Draw()).ToArray();
Check(offer.Distinct().Count() == 3, "Offer has three distinct candidates");
Check(offer.SequenceEqual(Enumerable.Range(0, 3).Select(_ => reload.Draw())), "Same checkpoint reproduces the offer");
first.Shuffle(new List<string> { "B", "C" });
Check(new HashSet<string> { first.Draw(), first.Draw() }.SetEquals(new[] { "B", "C" })
    && first.Draw() == null, "Reduced pool cannot return an excluded candidate");
first.Shuffle(new List<string>());
Check(first.Draw() == null, "Empty pool terminates");

foreach (int count in new[] { 1, 2, 3 })
{
    var limited = new OfferDeck<string>(1234, 16, new List<string> { "A", "B", "C", "D", "E" }, count);
    Check(Enumerable.Range(0, count).Select(_ => limited.Draw()).SequenceEqual(offer.Take(count))
        && limited.Draw() == null, $"Choice limit {count} preserves the seeded draw and caps the opening offer");
    Check(!limited.CanReroll(count) && limited.CanReroll(count + 1),
        $"Reroll for {count} choices needs one extra eligible unit");
    var refreshed = new List<string> { "F", "G", "H", "I" };
    limited.Shuffle(refreshed);
    var rerolled = Enumerable.Range(0, count).Select(_ => limited.Draw()).ToArray();
    Check(rerolled.Distinct().Count() == count && rerolled.All(refreshed.Contains)
        && limited.Draw() == null, $"Reroll keeps the visit's choice limit of {count} and draws from the refreshed pool");
}

var modUnit = new Recruit("ModKnight", 80);
var rebalanced = new Recruit("Mage", 51);
var catalog = new Dictionary<string, Recruit>
{
    ["ModKnight"] = modUnit, ["Mage"] = rebalanced,
    ["OldMage"] = new Recruit("Mage", 1), ["Jailed"] = new Recruit("Jailed", 10),
    ["BrokenAlias"] = new Recruit("MissingCanonical", 12)
};
var unlocked = new List<string> { null, "", "Removed", "BrokenAlias", "OldMage", "Mage", "ModKnight", "Jailed" };
var banned = new HashSet<string> { "Jailed" };
var owned = new HashSet<string> { "Mage" };
bool hermitAllowsOwned = false, merchantAllowsRank = false;
List<Recruit> Pool() => RecruitmentPool.Read(unlocked, banned, key => catalog.GetValueOrDefault(key),
    unit => unit.Id, key => hermitAllowsOwned || !owned.Contains(key),
    unit => !owned.Contains(unit.Id) || merchantAllowsRank);
Check(Pool().SequenceEqual(new[] { modUnit }), "New registered foreign unit is eligible; native exclusivity filters owned unit even through an alias");
hermitAllowsOwned = true;
Check(Pool().SequenceEqual(new[] { modUnit }), "Merchant can veto an owned rank-up even when the Hermit allows it");
merchantAllowsRank = true;
Check(Pool().SequenceEqual(new[] { rebalanced, modUnit }), "Both policies allow rank-up; the canonical rebalanced prefab is offered once");
banned.Add("OldMage");
Check(Pool().SequenceEqual(new[] { modUnit }), "A ban saved under the legacy ID excludes the canonical ID too");
banned.Remove("OldMage");
var forward = new OfferDeck<Recruit>(1234, 16, Pool());
unlocked.Remove("ModKnight");
unlocked.Insert(0, "ModKnight");
var backward = new OfferDeck<Recruit>(1234, 16, Pool());
Check(Enumerable.Range(0, 2).All(i => forward.Draw() == backward.Draw()),
    "Reload reproduces the draw after changing registration order");
banned.Add("Mage");
Check(Pool().SequenceEqual(new[] { modUnit }), "Banish applies to canonical ID and its legacy unlock key");
var pending = new OfferDeck<Recruit>(23, 16, Pool());
Check(pending.Draw() == modUnit, "Pre-reload card exists");
catalog.Remove("ModKnight");
Check(new OfferDeck<Recruit>(23, 16, Pool()).Draw() == null,
    "Reload after content removal drops the offered unit and safely skips an empty pool");
catalog["ModKnight"] = new Recruit("ModKnight", 91);
Check(Pool().Single().Power == 91, "Reload uses current stats after same-ID replacement");

var handoff = new MapHandoff();
Check(!handoff.CanOpen(true, true, false, false) && !handoff.CanOpen(true, false, true, false)
    && !handoff.CanOpen(true, false, false, true), "Caravan guest, open screen and minimized screen each hold the Hermit");
Check(!handoff.CanOpen(true, false, false, false) && !handoff.CanOpen(false, false, false, false)
    && !handoff.CanOpen(true, false, false, false) && handoff.CanOpen(true, false, false, false),
    "A dialogue interrupts the handoff; opening requires two consecutive available frames");

record Recruit(string Id, int Power);
