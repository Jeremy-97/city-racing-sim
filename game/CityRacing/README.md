# 街城計畫 Unity 原型

Unity 6 PC 單車計時原型，基準車輛為前置引擎、後輪驅動街道跑車。安裝 Unity 6 Editor 後開啟專案，使用選單 `City Racing > Build North Harbor Graybox` 產生初版封閉賽道、車輛、追車鏡頭與速度 HUD。

## 操作

- `W` / `↑`：油門
- `S` / `↓`：煞車
- `A` / `D` 或方向鍵：轉向
- `Space`：手煞車
- `R`：車輛重置

目前控制器是可調校的第一版基準，不含 ABS、TCS、檔位 HUD、計時器或完整輪胎模型；引擎扭力曲線、齒比、煞車分配和表面摩擦需在灰盒測試後再校正。場景生成器與控制器尚未由 Unity Editor 編譯或執行驗證。
