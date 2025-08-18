使用 Squirrel.Windows 打包與發佈教學
為什麼要用 Squirrel.Windows？

Squirrel.Windows 是一個用來打包、安裝和自動更新 Windows 桌面應用程式的工具。
它的特點是：

1.生成 安裝程式（Setup.exe）。

2.支援 自動更新（透過 GitHub Release、檔案伺服器或自訂 URL）。

由於 Visual Studio 預設不會幫我們生成完整的「自動更新安裝包」，因此我們需要透過 NuGet Package Explorer 和 Squirrel.Windows 手動建立 .nupkg 套件，再用 Squirrel --releasify 轉換成安裝包。

教學步驟
1. 下載 NuGet Package Explorer
從 NuGet 官方 或 Microsoft Store 下載並安裝 NuGet Package Explorer。
👉 原因：它可以幫我們建立 .nupkg 套件（Squirrel 的輸入檔案），並填寫必要的 metadata（應用名稱、版本、作者等）。

2. 在專案中安裝 Squirrel.Windows
在需要的專案上安裝套件（只需要一次）：
👉 原因：這會下載 Squirrel.dll，讓我們能在程式中使用 using Squirrel; 來呼叫安裝／更新 API。

3. 手動引用 Squirrel.dll
有時候 Visual Studio 找不到套件裡的 DLL，需要在 .csproj 中手動加入：
<ItemGroup>
  <Reference Include="Squirrel">
    <HintPath>$(UserProfile)\.nuget\packages\squirrel.windows\2.0.1\lib\net45\Squirrel.dll</HintPath>
  </Reference>
</ItemGroup>
👉 原因：避免 using Squirrel; 時出現 找不到命名空間 的錯誤。

4. 建立新的 NuGet 套件
打開 NuGet Package Explorer → 建立新套件。
👉 原因：Squirrel 需要 .nupkg 作為輸入檔案，這個檔案就是應用程式的「原始包」。

5. 填寫基本資料
在 NuGet Package Explorer 中填寫：
Id（應用程式名稱）
Version（應用版本，例如 1.0.0）
Authors
Description
👉 原因：這些欄位是生成安裝包的必要 metadata，後續自動更新也依賴版本號判斷。

6. 加入 lib 資料夾
在 NuGet Package Explorer 中，新增一個 lib 資料夾。
👉 原因：NuGet 套件的結構必須有 lib 資料夾，Squirrel 會在這裡尋找應用程式檔案。

7. 加入 .NET Framework 4.5 資料夾
在 lib 底下建立 net45 資料夾。
👉 原因：你的專案是針對 .NET Framework 4.5 開發的，所以必須放在 lib\net45\ 底下，這樣 NuGet 才能正確辨識。

8. 放入 Release 內容
將 Visual Studio 編譯後的 bin\Release 裡的檔案，全部複製到 lib\net45\ 資料夾中。
👉 原因：這些就是你要打包的應用程式，包含 .exe 和相關 DLL。

9. 生成 .nupkg 檔案
儲存 .nupkg 檔案，例如 MyApp.1.0.0.nupkg。
👉 原因：這是 Squirrel 的輸入格式。

10. 使用 Squirrel 生成安裝包
打開 Package Manager Console 或命令提示字元，輸入：
Squirrel --releasify MyApp.1.0.0.nupkg
👉 這會生成：
Setup.exe（安裝程式）
RELEASES（版本更新清單）
MyApp-1.0.0-full.nupkg（完整包，用於安裝／更新）

11. 上傳到 GitHub Release
建立一個 GitHub Release，把 Setup.exe、RELEASES、和 .nupkg 檔案上傳。
👉 原因：Squirrel 支援透過 GitHub Release 進行自動更新，你的應用程式在執行 UpdateManager 時會檢查這些檔案，判斷是否需要更新。
