# ASP.NET 深入学习路线（含 AOP）
适用：已掌握 Web API/Controller/EF Core/JWT 的进阶阶段

## 0) AOP（横切关注点）在 .NET 的实践路径
- HTTP 边界：
  - Middleware（跨所有请求、最外层，如追踪/鉴权/限流/异常）：优先做这里
  - Endpoint Filters（Minimal API）/ MVC Filters（Controller）：接近端点，适合验证、模型绑定后处理、返回塑形
- 应用层：
  - 装饰器模式（Decorator）+ DI：最稳妥的 AOP（推荐，强类型、可测试、开销极低）
  - MediatR Pipeline Behaviors：命令/查询前后统一处理（验证、日志、性能）
  - 运行时代理（Castle DynamicProxy）或编译期织入（Fody/AspectInjector）：有场景但需权衡可维护性与性能
- 选型建议：能用 Middleware/Filter/Decorator 就别用织入；只有当切点分布极碎、且强烈需要“零侵入”时再评估代理/织入

常见切面清单：
- 结构化日志 + 关联 ID、审计日志
- 统一验证（FluentValidation）与错误（ProblemDetails）
- 性能计时与指标（OpenTelemetry/Prometheus）
- 缓存（Memory/Distributed/ResponseCache）与幂等键
- 重试/超时/舱壁（Polly）
- 权限（基于策略/资源/属性，必要时 ABAC）

## 1) 高质量 API 设计
- 问题细节：ProblemDetails + 验证错误一致化；错误码策略
- ETag/If-None-Match、If-Modified-Since 条件请求；Idempotency-Key
- 分页：偏移/游标；筛选/排序的规范化字段与校验
- 媒体类型：application/problem+json、application/json; 压缩/Content-Encoding
- 可选：GraphQL（HotChocolate）、gRPC（HTTP/2/3）、SignalR 实时

## 2) 性能与内存
- System.Text.Json Source Generation、Span/Memory、Pipelines 流式处理
- 大文件/大 JSON 流式读写（PipeReader/Asynchronous Streams）
- Response Caching/Redis 分布式缓存；缓存击穿/雪崩防护（单飞/抖动）
- Kestrel/HTTP/2/HTTP/3、连接与 TLS 调优；响应压缩

## 3) 安全纵深
- 授权：基于策略/要求、资源授权、Claims 转换、按租户/权限的 ABAC
- 机密与密钥：Data Protection 键管理、证书轮换、Key Vault
- mTLS、网关/反向代理的安全头（HSTS、X-Content-Type-Options、Referrer-Policy）
- 速率限制：按用户/令牌/设备/租户分区；RequestTimeouts/大小限制
- 日志脱敏、PII 管控；令牌最小化生命周期与刷新流

## 4) 可靠性与弹性
- Polly 策略：重试（抖动 backoff）、超时、舱壁、熔断；外部依赖的基线
- Outbox/Inbox、幂等、去重；消息队列（RabbitMQ/Kafka）
- 后台任务（IHostedService/BackgroundService）与队列（System.Threading.Channels）
- 事务边界与一致性（EF Core + 队列事务外化）

## 5) 观测与诊断
- OpenTelemetry：Traces + Metrics + Logs（OTLP 导出）
- 关联上下文（baggage）、采样策略、重要事件埋点
- 生产诊断：dotnet-counters/traces/dump/gcdump；线程池饥饿、Socket 耗尽排查

## 6) 测试与契约
- WebApplicationFactory 集成测试；Testcontainers 依赖容器化；端到端契约（Pact）
- 负载与回归基线；防回归的 Approval/Snapshot

## 7) 托管与发布
- Docker/K8s：只读 FS、非 root、cap_drop、健康探针、graceful shutdown
- Blue-Green/Canary、特性开关（App Configuration/LaunchDarkly）
- 多平台镜像（amd64/arm64）；镜像签名与漏洞扫描

---

# 8 周微学习计划（晚 9 点 × 30 分钟）
- Week 1：Middleware/Filters/Decorator 对比 + 最小切面（计时/日志）
- Week 2：验证/错误统一（FluentValidation + ProblemDetails）+ 端点过滤器
- Week 3：Polly（重试/超时/舱壁/熔断）+ Idempotency-Key
- Week 4：缓存策略（Memory/Redis + 单飞）+ ETag 条件请求
- Week 5：Otel（Trace/Metrics）+ 关键事件埋点与采样
- Week 6：System.Text.Json 源生成 + 流式上传下载
- Week 7：高级授权（资源/ABAC）+ 数据保护与机密轮换
- Week 8：契约测试（Pact）+ Testcontainers + 简单压测基线

每周交付物：一个可运行的最小样例（README + 代码）+ 学习日志（StudyLog.md）