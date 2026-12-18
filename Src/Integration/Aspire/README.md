# 2sxc logs in Aspire

Use a local DNN 10.3.3 or Oqtane development site with 2sxc installed.
Both plugins forward `ToSic.*` logs through Microsoft.Extensions.Logging (MEL).
The standalone dashboard runs locally without Docker or an Aspire AppHost.

## Install the Aspire CLI on Windows

1. Open a terminal and run `aspire --version`. If it prints a version, go to step 3.
2. If the command is missing, install the CLI with WinGet.

   ```sh
   winget install --id Microsoft.Aspire --exact
   ```

   If WinGet is unavailable, run `dotnet tool install -g Aspire.Cli` with the .NET SDK.
   Reopen the terminal and verify the installation with `aspire --version`.
3. Run `aspire dashboard run --help`. If the dashboard command is missing, update the CLI
   using `winget upgrade --id Microsoft.Aspire --exact` or `dotnet tool update -g Aspire.Cli`,
   depending on how you installed it.

## Build in Visual Studio

1. Check `2sxc-build.config.json`. `DnnTargets` lists website roots and `OqtaneTargets` lists `Oqtane.Server` folders.
   For Oqtane, build the server first and stop its debug process so the DLLs are unlocked.
2. Open `2sxc Multi-Target.sln` in **Debug**. Under **Platforms → Platform Integration Tests**, right-click the desired project and choose **Build**.
   - `ToSic.Sxc.Dnn.Aspire` copies to each website's `bin`.
   - `ToSic.Sxc.Oqtane.Aspire` asks each `Oqtane.Server.csproj` for its Debug output folder.
3. Enable MEL on each site you use.
   - **DNN** — Set `<add key="Logging:2sxc:UseMel" value="true" />` under `appSettings` in `web.config`.
   - **Oqtane** — Set `"2sxc": { "UseMel": true }` inside `Logging` in `appsettings.json` beside `Oqtane.Server.dll`. Recheck after rebuilding Oqtane.

**Build Solution** skips both plugins. Before the first manual build, note which [files listed below](#remove-the-demo-manually) already exist.
Each platform uses **six DLLs** (one plugin and five dependencies). A manual Debug build updates the plugin,
copies its PDB for debugging and adds only missing dependencies.
If a shared DLL differs, the build stops before copying. Check which extension owns it.

## Start the dashboard and check the logs

Run this command in a terminal. Both plugins send logs and traces to the local OTLP/HTTP port `4318`.

```sh
aspire dashboard run --otlp-http-url http://127.0.0.1:4318 --application-name 2sxc
```

1. Open the private login URL printed by Aspire. Keep the terminal running and restart the sites.
2. In **Structured logs**, select **All sources** and search for `RenderInternal`.
3. Load a page with an uncached 2sxc module on each site. After a few seconds, look for a new **Debug** entry
   from `2sxc-dnn` (segment `module`) or `2sxc-oqtane` (segment `oqt-view`) for each site you opened.
4. Open the entry and check `DurationMilliseconds`. Follow **Trace** to see the matching request.
   Reload the page and confirm that a new trace appears. Search for a `LogGroupId` to isolate one module.

## Remove the demo manually

1. Press **Ctrl+C** to stop the dashboard. Stop the sites before deleting files.
2. To stop exporting, remove the Aspire plugin DLL and its PDB from each site you used.
3. For a full cleanup, remove only dependencies that the demo added and that no other extension uses.
   Keep any files that were already present or whose origin is unclear.
4. Restore the original `UseMel` settings if you want the previous logging mode, then restart the sites.

### DNN — `<DnnTarget>\bin\`

Plugin — `ToSic.Sxc.Dnn.Aspire.dll` and `ToSic.Sxc.Dnn.Aspire.pdb`

Dependencies copied only if missing

```text
Google.Protobuf.dll
Grpc.Core.Api.dll
Serilog.dll
Serilog.Sinks.OpenTelemetry.dll
System.Threading.Channels.dll
```

The plugin sends telemetry over HTTP. DNN still needs `Grpc.Core.Api.dll` to scan the Serilog sink's types.

### Oqtane — `<OqtaneTarget>\bin\Debug\<framework>\`

Use the folder containing `Oqtane.Server.dll`, for example `Oqtane.Server\bin\Debug\net11.0\`.

Plugin — `ToSic.Sxc.Oqtane.Aspire.dll` and `ToSic.Sxc.Oqtane.Aspire.pdb`

Dependencies copied only if missing

```text
OpenTelemetry.dll
OpenTelemetry.Api.dll
OpenTelemetry.Api.ProviderBuilderExtensions.dll
OpenTelemetry.Exporter.OpenTelemetryProtocol.dll
OpenTelemetry.Extensions.Hosting.dll
```

## More info

- [Aspire CLI installation options](https://aspire.dev/get-started/install-cli/)
- [Upgrade Aspire](https://aka.ms/aspire/update)
- [Standalone dashboard and OpenTelemetry](https://aspire.dev/dashboard/standalone/)
