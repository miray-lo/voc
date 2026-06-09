# voc
單字卡程式 WordCards
視窗程式設計 (II) 上課練習 (8) — 資料檔讀取與自訂類別集合
---
專案說明
本程式為 C# Windows Forms 單字卡應用程式，可讀取 TSV 格式的單字資料檔，並以單字卡方式顯示英文單字、音標與解釋，同時支援 MP3 音效播放。
---
功能說明
左側單字清單，可點選切換單字
顯示單字、音標、解釋
點選單字或按鍵盤即可播放 MP3 發音
Enter：切換到下一個單字並播放
Space：重複播放目前單字
Play / Stop：自動依序播放所有單字（每 2 秒切換一次）
雙擊單字可開啟編輯視窗，修改後自動儲存回 WordCards.txt
---
專案結構
```
WordCards/
├── Program.cs                  # 程式進入點
├── frmWordCards.cs             # 主表單
├── frmWordCards.Designer.cs    # 主表單介面設計
├── frmEditWord.cs              # 編輯單字表單
├── frmEditWord.Designer.cs     # 編輯表單介面設計
├── WordItem.cs                 # 單字類別
├── WordCollection.cs           # 單字集合類別
├── WordCards.csproj            # 專案設定
├── WordCards.txt               # 單字資料檔 (UTF-16, TSV格式)
├── WordCards_Logo.png          # 程式 Logo
├── WordCards.ico               # 程式圖示
└── Sound/
    └── A/
        └── *.mp3               # 單字發音音效檔
```
---
資料檔格式
`WordCards.txt` 為 Unicode (UTF-16) 編碼的 TSV 檔案，每行一筆單字，欄位以 Tab 分隔：
```
單字	音標	音檔路徑	解釋1	解釋2 ...
```
範例：
```
abacus  `æbəkəs  Sound\A\abacus.mp3  <aba-=abax-:一種計算工具>  一種利用小圓石幫助計算的工具
```
---
類別說明
`WordItem`
儲存單一單字的資料，包含 Word、Phonogram、SoundPath、Explain 四個屬性。
建構子接受 TSV 單行字串，自動分割欄位
`ToString()` 回傳單字名稱，供 ListBox 顯示
`ToLineString()` 將物件轉回 TSV 格式字串，供存檔使用
`WordCollection`
繼承 `Collection<WordItem>`，管理所有單字。
`LoadFromStringArray(string[] lines)`：從字串陣列載入單字
`SaveToFile(string filePath)`：將單字集合儲存回檔案
---
開發環境
Visual Studio 2022 / 2026
.NET Framework 4.8
C# Windows Forms
---
建置與執行
用 Visual Studio 開啟 `WordCards.csproj`
按 F5 執行，或在終端機執行：
```powershell
dotnet build WordCards.csproj
.\bin\Debug\WordCards.exe
```
確認 `WordCards.txt`、`WordCards_Logo.png` 及 `Sound\A\` 資料夾都在 `bin\Debug\` 目錄下。
---
