# 学习仓库：ASP.NET 深水区 + IoT（树莓派） + 英语
作者：@deng876907847

本仓库用于晚间 30 分钟学习计划：以 ASP.NET Web API 的生产能力（容器化、安全、观测与故障诊断）为主线，并串联一个 IoT 最小闭环（树莓派设备上报 → API 接收）。同时配套英语学习与复盘模板。

## 目录结构
```
.
├─ ApiSamples/
│  └─ IoTIngestApi/
│     ├─ Program.cs
│     ├─ IoTIngestApi.csproj
│     └─ appsettings.json
├─ DeviceApp/
│  ├─ Program.cs
│  └─ DeviceApp.csproj
├─ pi/
│  └─ device-app.service
├─ .github/
│  └─ ISSUE_TEMPLATE/
│     ├─ daily-log.md
│     └─ blocking-issue.md
├─ Dockerfile
├─ docker-compose.yml
├─ .gitignore
├─ Next-4-Weeks.md
├─ StudyLog.md
├─ Question-MRE.md
├─ Security-Checklist.md
├─ Crash-Diagnostics.md
└─ README-Pi.md
```

## 快速开始
1) 本地运行 API（无需容器）
- 进入 ApiSamples/IoTIngestApi，设置环境变量 DEVICE_KEY（设备密钥）：
```
cd ApiSamples/IoTIngestApi
set DEVICE_KEY=change-me   # Windows PowerShell: $env:DEVICE_KEY="change-me"
dotnet run
```
- 健康检查：GET http://localhost:8080/health
- Ingest 端点（模拟）：POST http://localhost:8080/ingest，Header: X-Device-Key: change-me

2) 运行设备侧模拟（可先在本机跑）
```
cd DeviceApp
set INGEST_URL=http://localhost:8080
set DEVICE_KEY=change-me
dotnet run
```

3) 使用 Docker 容器化 API
```
# 构建并启动
docker compose up --build
# 停止
docker compose down
```
默认监听 8080 端口，启用非 root 运行、只读根文件系统、资源限额和转储卷。

4) 为树莓派部署设备程序（详见 README-Pi.md）
- 在开发机发布 linux-arm64
- scp 复制至树莓派
- 使用 systemd 常驻运行，设置环境变量（INGEST_URL, DEVICE_KEY）

## 学习节奏（晚 9 点 × 30 分钟）
- 周一/三/五：ASP.NET 深水区（容器、安全、诊断、观测）
- 周二/周四：英语（跟读→回忆卡→输出）
- 周六：IoT（树莓派）探索
- 周日：复盘与整理

使用文件：
- Next-4-Weeks.md：4 周任务清单
- StudyLog.md：每天 3 分钟总结模板
- Question-MRE.md：技术提问（最小可复现）模板
- Security-Checklist.md：生产安全基线
- Crash-Diagnostics.md：崩溃与性能诊断 Runbook

## 构建多平台镜像（含树莓派 arm64）
```
docker buildx create --use
docker buildx build --platform linux/amd64,linux/arm64 -t yourrepo/iot-ingest-api:latest --push .
```

## 常见问题
- 401 Unauthorized：确认 API 环境变量 DEVICE_KEY 与设备请求头 X-DEVICE-Key 一致。
- 429 Too Many Requests：命中速率限制策略；调低设备发送频率或调整策略。
- 容器崩溃定位：参见 Crash-Diagnostics.md，并查看 docker-compose.yml 中的转储卷 /tmp/dumps。

祝学习顺利！遇到卡点，用 Question-MRE.md 记录并在周末统一提问。