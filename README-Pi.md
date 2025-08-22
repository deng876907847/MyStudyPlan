# 树莓派部署速查（Raspberry Pi, 64-bit OS）
## 1) 检查架构并安装 .NET
- uname -m → aarch64（推荐 64 位）
- 参考官方文档安装 .NET 8 Runtime（arm64）

## 2) 发布并复制设备程序
在开发机：
```
dotnet publish DeviceApp/DeviceApp.csproj -c Release -r linux-arm64 --self-contained false -o out/pi
scp -r out/pi/ pi@raspberrypi:/home/pi/deviceapp
```

## 3) 使用 systemd 常驻
把 pi/device-app.service 放到 /etc/systemd/system/device-app.service（修改 INGEST_URL/DEVICE_KEY）
```
sudo systemctl daemon-reload
sudo systemctl enable --now device-app
journalctl -u device-app -f
```

## 4) 联调
- API：docker compose up（监听 8080）
- 设备：查看日志，每 5s 上报一次，API 返回 202 Accepted