[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpfDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if (-not (Test-Path $csc)) {
    Write-Error "未找到 .NET Framework 4.x 编译器: $csc"
    exit 1
}

& $csc `
  /nologo `
  /target:winexe `
  /optimize+ `
  /platform:x64 `
  /win32manifest:"$PSScriptRoot\src\app.manifest" `
  /win32icon:"$PSScriptRoot\icon.ico" `
  /out:"$PSScriptRoot\QingYiDict.exe" `
  /r:"System.dll" `
  /r:"System.Drawing.dll" `
  /r:"System.Windows.Forms.dll" `
  /r:"System.Web.Extensions.dll" `
  /r:"$wpfDir\WindowsBase.dll" `
  /r:"$wpfDir\UIAutomationClient.dll" `
  /r:"$wpfDir\UIAutomationTypes.dll" `
  /r:"$PSScriptRoot\lib\Microsoft.Web.WebView2.Core.dll" `
  /r:"$PSScriptRoot\lib\Microsoft.Web.WebView2.WinForms.dll" `
  "$PSScriptRoot\src\Program.cs"

if ($LASTEXITCODE -eq 0) {
    Write-Output "编译成功: $PSScriptRoot\QingYiDict.exe"
} else {
    exit $LASTEXITCODE
}
