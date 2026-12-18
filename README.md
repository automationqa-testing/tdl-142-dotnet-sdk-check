# tdl-142-dotnet-sdk-check

Tiny C# console project to check TDL-142 (.NET SDK support in the dotnet image).

| Branch | global.json asks for | Expected result |
|---|---|---|
| `sdk-10` (same as `main`) | SDK 10.0.100, net10.0 | restore and build succeed (checkpoint 4) |
| `sdk-12` | SDK 12.0.100 (not installed) | FAILED with `dotnet_sdk_unsupported`, installed SDKs listed (checkpoint 5) |
| `bad-restore` | no global.json, net8.0, a NuGet package that does not exist | FAILED with `dotnet_restore_failed: <tool output>` (checkpoint 6, second part) |
