# 可重用經驗

## GitHub Pages 靜態網站發布

**適用範圍：** 單頁或多頁靜態網站，不需要伺服器端執行環境。

- 使用 GitHub Actions 作為 Pages Source；在 `.github/workflows/` 根目錄放置一個 workflow 檔案。
- 靜態內容可先複製到專用發佈資料夾，再交由 `actions/upload-pages-artifact` 與 `actions/deploy-pages` 發布；repository 同時包含遊戲原始碼或內部知識文件時，避免把整個根目錄當作網站 artifact。
- Repository Settings 的 Pages Source 必須選 GitHub Actions。第一次部署後，檢查 Actions run 結果與公開網址是否可載入。
- 在 GitHub 新增檔案時，先確認路徑欄位代表目錄還是檔名；把含檔名的目錄路徑再填一次檔名，會意外建立巢狀目錄，workflow 不會被辨識。

## Commit 作者 email 隱私

**適用範圍：** 對公開 repository 使用 GitHub 網頁編輯器或命令列 Git。

- 在 repository 本機設定 `user.name` 與 `user.email`；使用 GitHub 帳號設定頁顯示的專屬 `users.noreply.github.com` 地址。
- GitHub 的「Keep my email addresses private」設定不會改寫既有 commit。推送前以 `git log --format=%ae` 確認作者地址；若有非 noreply 地址，停止推送並處理歷史。
- 命令列 push 可能需要 Git Credential Manager 建立本機持續登入憑證。沒有授權前不要自行批准 OAuth；可先完成本機工作，再請使用者手動授權並接續。
- 改寫已發布歷史會改變 commit ID；`--force-with-lease` 可避免覆蓋其他人剛推送的變更，但 force push 單獨不能保證移除 GitHub 快取、fork 或其他 clone 中的舊 commit。

## 概念到賽道規格

**適用範圍：** 遊戲仍在概念階段、尚無可玩的賽道編輯器時。

- 將已確定的氛圍、路線、彎角和路面挑戰記錄為可驗證的賽道規格，並清楚標示哪些數值仍是估算。
- 每個彎角要連到駕駛決策（煞車點、入彎速度、走線或路面回饋），而不是只列景觀名稱。
- 在灰盒原型中以圈速、煞車距離、橫向加速度與路面摩擦差異驗證規格，再更新設計文件。

## Unity WheelCollider 原型起步

**適用範圍：** Unity 6 的單車物理原型、使用 WheelCollider 的街道車輛。

- 將車體 Rigidbody 與四個 WheelCollider 分開設定；每個輪子可獨立調整轉向、馬達扭力、煞車和輪胎摩擦曲線。
- 後輪驅動時先把總輸出扭力分配到兩個後輪，避免把整具引擎扭力各自套用到每個輪子而使驅動力加倍。
- 以 `FixedUpdate` 更新馬達、轉向與煞車，以 `RigidbodyInterpolation.Interpolate` 平滑顯示車身；輪胎模型使用 WheelCollider slip 與摩擦曲線，而不是以程式直接修正車身角速度模擬漂移。
- 車輛控制腳本與場景、Unity Editor 編譯結果需分開記錄。只提交腳本骨架時，明確列出尚未在 Editor 驗證的限制，不宣稱已有可玩版本。
- 將初版灰盒建立流程做成 `Assets/Editor` 下的選單工具，可降低場景手動配置遺漏；生成後仍需在 Unity Editor 實際執行、檢查 WheelCollider 接地、碰撞、輸入和畫面效果。
- 編輯器工具生成後要保存 Mesh 與 Material 等資產到 `Assets/`，再由場景引用；只用 `new Mesh()` 或 `new Material()` 建立暫存物件，可能造成場景重載時引用不持久。
- 起終點計時可先使用橫跨全路寬的 trigger，依車輛通過方向判定起跑與完圈，並加短暫冷卻避免同次穿越重複觸發。它適用於單圈封閉賽道原型；正式比賽仍要補檢查點、倒轉判定、圈數限制與計時起跑流程。
- 以中心線灰盒點位估算公里級賽道時，先用統一比例放大路線坐標，再由場景工具量測實際 mesh 長度；比例值只用來接近設計目標，不能取代 Editor 中的量測與可駕駛性檢查。
