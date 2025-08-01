@echo off
REM 一鍵重啟 ASP.NET Core 網站
cd /d "C:\Users\anzhe\Desktop\project\shoppingweb\shoppingweb"
if not exist "shoppingweb.csproj" (
    echo [錯誤] 找不到 shoppingweb.csproj，請確認專案目錄正確！
    exit /b
)
echo 停止所有 dotnet 程序...
taskkill /IM dotnet.exe /F >nul 2>&1
REM 等待 2 秒
ping 127.0.0.1 -n 3 >nul

echo 重新啟動網站...
dotnet run

echo.
echo 網站已結束或發生錯誤，請檢查上方訊息。

