@echo off
cd /d "%~dp0"
if not exist ..\Win64 mkdir ..\Win64
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /out:..\Win64\GreatTree.exe /resource:Art\0.png,land /resource:Art\1.png,actors /resource:Art\2.png,plants /resource:Art\5.png,woods /resource:Art\6.png,winter /resource:Art\7.png,sky /resource:Art\8.png,town /resource:Art\9.png,relics /resource:Art\10.png,festival /resource:Art\11.png,tree /resource:Art\4.png,extras /resource:Art\12.png,wildlife /resource:Art\13.png,isle /resource:Art\14.png,plush /resource:Art\15.png,fleece /resource:Art\16.png,ember /resource:Art\17.png,ochre /r:System.Drawing.dll /r:System.Windows.Forms.dll *.cs
