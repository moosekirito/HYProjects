@echo off
setlocal EnableDelayedExpansion

:: 設定來源檔案的完整路徑
set "sourceIniFile=%~dp0DBServer.ini"
set "sourceLcFile=%~dp0_CO.lc"
for %%A in ("%~dp0..") do set "parent=%%~fA"

:: 設定目標資料夾清單，依需求新增或減少
set "targetFolder[0]=%parent%\DemoSolution\ServiceIntro\bin\Debug\"
set "targetFolder[1]=%parent%\DemoSolution\CoService\"

:: 檢查來源檔案是否存在
if not exist "%sourceIniFile%" (
    echo 錯誤: 找不到來源檔案 "%sourceIniFile%"
    pause
    exit /b 1
)

:: 遍歷目標資料夾清單，將來源檔案複製到每個目標資料夾
for /L %%i in (0,1,1) do (
    set "currentTarget=!targetFolder[%%i]!"
    :: 檢查目標資料夾是否存在
    if not exist "!currentTarget!" (
        echo 警告: 找不到目標資料夾 "!currentTarget!"，將略過
    ) else (
        echo 複製到 "!currentTarget!"
        copy /Y "%sourceIniFile%" "!currentTarget!"
        copy /Y "%sourceLcFile%" "!currentTarget!"
    )
)

echo 完成
pause
