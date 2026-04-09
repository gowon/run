# :runner: dnx runfile gowon/run:file.cs

Quickly and easily run any file in this repo using .NET 10 CLI: 

```pwsh
dotnet dnx runfile gowon/run:<file.cs>
```

Initialize git hooks:

```pwsh
dotnet tool restore
dotnet husky install
```

## References

- <https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps>
- <https://andrewlock.net/exploring-dotnet-10-preview-features-1-exploring-the-dotnet-run-app.cs/>
- <https://github.com/devlooped/runfile>
- <https://github.com/kzu/run>
- <https://github.com/devlooped/SmallSharp>
- <https://www.cazzulino.com/dotnet-actions.html>
- <https://github.com/dotmake-build/command-line>
