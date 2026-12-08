# create-spreads: spread markets on STX.Sdk

A console program that lists spread markets on a basketball or football game as your app: the full game, the 1st half and the 1st quarter. It runs as a dry run unless you pass `--create`: every check runs on the exchange and nothing is created.

It needs an OAuth app that STX has granted the `markets.write` scope, run from an address on the app's IP allow-list. An API key cannot create markets. [List your own markets on STX](https://docs.stxapp.io/build/creating-markets/) explains how to get an app.

## Run

```bash
export STX_HOST=demo.stxapp.io STX_OAUTH_CLIENT_ID=your-client-id STX_OAUTH_CLIENT_SECRET=your-client-secret
dotnet run                          # a dry run on the next game that takes spreads
dotnet run -- --event <event_id>    # a game of your choice
dotnet run -- --create              # create the markets
```

```text
Charlotte Hornets at Boston Celtics (NBA), home team Boston Celtics
Dry run, nothing created (pass --create to create):
  spread       -6.5  valid
  spread       +4.5  valid
  spread_f2    -3.5  valid
  spread_r1    -1.5  valid
  spread       -6.0  rejected invalid_line
```

Each line is the home team's spread and ends in `.5`: `-6.5` means the home team wins by 7 or more, `+4.5` that it wins or loses by 4 or fewer. A whole number can push, so `-6` comes back `rejected` with `invalid_line`. `spread` is the full game, overtime included; `spread_f2` the 1st half and `spread_r1` the 1st quarter. A competition that offers the full game only answers the others `unsupported_rule`. Sending the same markets again answers `exists` with the same market ids.

This sample is not part of the repository's live runs: those run on hosted machines, which are not on any app's IP allow-list. Run it by hand from an allowed address.

See [Create markets](https://docs.stxapp.io/sdks/csharp/create-markets/#spreads) in the SDK guide.
