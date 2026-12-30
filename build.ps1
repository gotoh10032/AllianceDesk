param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$version='1.0.2903.40'
$sha='EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$metadata=Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata\*\Windows.winmd" |
    Where-Object { $_.Directory.Name -match '^\d+\.\d+\.\d+\.\d+$' } |
    Sort-Object { [version]$_.Directory.Name } -Descending | Select-Object -First 1
if(!$metadata){throw 'Install Windows SDK 10 or 11 with UnionMetadata.'}
New-Item -ItemType Directory -Force .deps,dist | Out-Null
if(!(Test-Path .deps/webview.zip)){
    Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile .deps/webview.zip
}
if((Get-FileHash .deps/webview.zip).Hash -ne $sha){throw 'WebView2 package checksum mismatch.'}
Expand-Archive .deps/webview.zip .deps/sdk -Force
$libs='Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll'
foreach($lib in $libs){Copy-Item ".deps/sdk/lib/net462/$lib" dist}
Copy-Item .deps/sdk/runtimes/win-x64/native/WebView2Loader.dll dist
Copy-Item .deps/sdk/LICENSE.txt dist/WebView2-LICENSE.txt
Copy-Item .deps/sdk/NOTICE.txt dist/WebView2-NOTICE.txt
Copy-Item LICENSE,README.md dist
$sources=(Get-ChildItem src -Filter *.cs).FullName
$flags=@('/nologo','/codepage:65001','/platform:x64','/optimize','/debug-','/r:System.Runtime.dll','/r:System.Runtime.WindowsRuntime.dll','/r:System.Web.Extensions.dll',"/r:$($metadata.FullName)")
foreach($lib in $libs){$flags+="/r:dist/$lib"}
foreach($script in 'frame.js','watch.js','clean.js'){$flags+="/resource:src/$script,$script"}
& $compiler @flags /target:winexe /main:Desk /out:dist/AllianceDesk.exe @sources
if($LASTEXITCODE){throw 'Compile failed.'}
if($Test){
    & $compiler @flags /main:Hover /out:.deps/hover.exe @sources tests\Hover.cs
    if($LASTEXITCODE){throw 'Test compile failed.'}
    Push-Location .deps
    try{ ./hover.exe; if($LASTEXITCODE){throw 'Test failed.'} }finally{Pop-Location}
}



