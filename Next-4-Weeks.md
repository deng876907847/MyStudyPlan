# 4 周进阶路线（每晚 30 分钟，晚 9 点）
固定节奏：
- 周一/三/五：ASP.NET 深水区（观测/安全/容器/诊断）
- 周二/四：英语（跟读+回忆卡+输出，主题围绕本周技术）
- 周六：IoT（树莓派）
- 周日：复盘与整理

第 1 周（观测与容器起步 + IoT 环境）
- 周一：RequestId 日志贯通 + 关键字段（路径/耗时/状态码）
- 周三：多阶段 Dockerfile + 非 root 运行，docker run 成功
- 周五：速率限制与健康检查，准备生产默认值
- 周六：树莓派安装 .NET，跑通 DeviceApp “Hello, Pi”
- 周日：复盘 + 记录 1 个卡点

第 2 周（安全基线）
- 周一：HTTPS/HSTS/安全响应头（X-Content-Type-Options, Referrer-Policy 等）
- 周三：RequestTimeouts/MaxRequestBodySize/模型验证约束
- 周五：日志脱敏（PII）与 JWT 配置硬化清单
- 周六：设备密钥校验流程与轮换策略草案
- 周日：复盘 + 英文输出 50 词

第 3 周（诊断与性能）
- 周一：dotnet-counters 关键指标与阈值
- 周三：dotnet-trace 火焰图基础
- 周五：dotnet-dump/gcdump 入门与现场保存流程
- 周六：设备上报加指数退避重试
- 周日：复盘 + 在社区发 1 个问题（用 MRE 模板）

第 4 周（容器生产化）
- 周一：只读 FS / cap_drop / ulimit 与健康检查
- 周三：多平台镜像（amd64/arm64）buildx + 私有仓库推送
- 周五：容器崩溃自动转储验证（生成并分析）
- 周六：设备离线缓存与批量重发；systemd 完善
- 周日：复盘 + 下月目标