$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force build/app | Out-Null
$version = '1.0.1901.177'
Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile build/sdk.zip -UseBasicParsing
Expand-Archive build/sdk.zip build/sdk -Force
Copy-Item build/sdk/lib/net462/Microsoft.Web.WebView2.Core.dll,build/sdk/lib/net462/Microsoft.Web.WebView2.WinForms.dll,build/sdk/runtimes/win-x64/native/WebView2Loader.dll build/app
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /win32icon:src\icon.ico /out:build\app\Petlya.exe /resource:src\Petlya.html,ui /reference:build\app\Microsoft.Web.WebView2.Core.dll /reference:build\app\Microsoft.Web.WebView2.WinForms.dll src\Petlya.cs
if ($LASTEXITCODE) {throw 'Build failed'}
