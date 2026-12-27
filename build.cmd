@echo off
cd /d "%~dp0"
if not exist ..\Win64 mkdir ..\Win64
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /out:..\Win64\GreatTree.exe /resource:Art\0.png,land /resource:Art\1.png,actors /resource:Art\2.png,plants /resource:Art\3.png,woods /resource:Art\4.png,extras /r:System.Drawing.dll /r:System.Windows.Forms.dll *.cs
