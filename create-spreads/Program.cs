// Spread markets on a basketball or football game, created as your app: the full game, the
// 1st half and the 1st quarter, each line being the home team's spread. A dry run (every check,
// nothing created) unless you pass --create.
//
// It needs an OAuth app that STX has granted the markets.write scope, run from an address on the
// app's IP allow-list. An API key cannot create markets.
//
//   STX_HOST=demo.stxapp.io STX_OAUTH_CLIENT_ID=... STX_OAUTH_CLIENT_SECRET=... dotnet run
//   dotnet run -- --event <event_id>      # a game of your choice
//   dotnet run -- --create                # create the markets
//
// Without --event it uses the first scheduled game, starting in more than an hour, that takes
// spreads.

using STX.Sdk;
using STX.Sdk.Models;

using var app = new STXClient(new STXClientOptions { Scope = "events markets.write" });

// Which event types take spreads, from the exchange's market types.
var types = await app.GetMarketTypesAsync();
if (!types.TryGetValue(STXMarketRule.Spread, out var spread) || !(spread.CanCreateOn("basketball_game") || spread.CanCreateOn("football_game")))
{
    Console.WriteLine($"{app.Host} does not create spread markets.");
    return 1;
}

var game = await FindGameAsync(Arg("--event"));
if (game is null)
{
    Console.WriteLine("No scheduled basketball or football game takes spreads right now.");
    return 1;
}
var home = game.Participants?.FirstOrDefault(p => p?["role"]?.ToString() == "home")?["name"]?.ToString() ?? "?";
Console.WriteLine($"{game.Title} ({game.Competition}), home team {home}");

// Each line is the home team's spread: -6.5 means the home team wins by 7 or more, 4.5 that it
// wins or loses by 4 or fewer. A whole number can push, so -6 is refused. Some competitions take
// the full game only; the 1st half and quarter then come back unsupported_rule.
STXNewMarket[] markets =
[
    STXNewMarket.Spread(-6.5),
    STXNewMarket.Spread(4.5),
    STXNewMarket.Spread(-3.5, STXMarketRule.SpreadFirstHalf),
    STXNewMarket.Spread(-1.5, STXMarketRule.SpreadFirstQuarter),
    STXNewMarket.Spread(-6),
];
var create = args.Contains("--create");
var results = await app.CreateMarketsAsync(game.EventId!, markets, dryRun: !create);
if (!create) Console.WriteLine("Dry run, nothing created (pass --create to create):");
foreach (var r in results)
    Console.WriteLine($"  {r.Market.Rule,-11} {r.Market.Line,5:+0.0;-0.0}  {r.Status,-8} {r.MarketId}{r.Reason}");
return 0;

async Task<Event?> FindGameAsync(string? eventId)
{
    if (eventId is not null)
        return (await app.GetEventsAsync(eventIds: [eventId])).FirstOrDefault();
    await foreach (var e in app.GetAllEventsAsync(status: "scheduled", sortBy: "start_time", sortDirection: "asc"))
    {
        var startsSoon = e.StartTime is { } start && DateTimeOffset.FromUnixTimeMilliseconds(start / 1000) < DateTimeOffset.UtcNow.AddHours(1);
        if (!startsSoon && e.EventType is { } type && spread.CanCreateOn(type)) return e;
    }
    return null;
}

string? Arg(string name)
{
    var i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
}
