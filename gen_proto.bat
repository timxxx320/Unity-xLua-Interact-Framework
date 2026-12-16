@echo off
chcp 65001 >nul
if not exist "Assets\Scripts\CSharp\Network\Proto" mkdir "Assets\Scripts\CSharp\Network\Proto"
.\Tools\bin\protoc.exe -I=Protocols --csharp_out=Assets/Scripts/CSharp/Network/Proto Protocols/GameProtocol.proto
if %errorlevel% neq 0 (
    echo [ERROR] Protobuf 编译失败！
    pause
    exit /b 1
)
echo [OK] GameProtocol.cs 生成成功！
pause