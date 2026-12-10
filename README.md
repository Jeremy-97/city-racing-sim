# 街城計畫｜City Racing Sim

一款以擬真駕駛為核心、聚焦城市街道賽道的賽車遊戲概念專案。

## 願景

讓玩家在具有城市層次的街道上，感受車輛操控、輪胎抓地、煞車與路面回饋。窄路幅、密集彎角、不同鋪面和高低差構成主要駕駛挑戰。

## 目前進度

- 已確認：擬真風格、城市街道賽道方向。
- 已建立：概念首頁與 GitHub Pages 自動部署流程。
- 已規劃：虛構澄灣市與北港環道初版規格、Unity 6 PC 單車計時方向。
- 原型準備中：`game/CityRacing` 含 Unity 專案骨架、WheelCollider 車輛控制器和操作說明；尚未建立場景或由 Unity Editor 編譯驗證。

## 專案內容

- index.html：可直接部署的專案首頁原型。
- knowledge/plan.md：願景、目前狀態與開發路線圖。
- .github/workflows/deploy.yml：推送至 main 時自動發布 GitHub Pages，亦支援手動執行。
- game/CityRacing：Unity 車輛原型來源與專案設定。
- knowledge/track-01.md、knowledge/driving-model.md：首條賽道與駕駛模型規格。

## 本機預覽

以瀏覽器開啟 index.html 即可預覽，無需安裝套件或建置工具。

## GitHub Pages

Pages Source 已設定為 GitHub Actions。每次推送至 main 都會觸發部署；部署網址可在 Settings → Pages 查看。
