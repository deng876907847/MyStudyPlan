# 任务：为下游 HTTP 调用添加 Polly 弹性（重试/超时/熔断/舱壁）

目标
- 通过 HttpClientFactory + Polly，配置：总体超时、每次尝试超时、指数退避重试（带抖动）、熔断、舱壁。
- 提供演示端点触发不同策略，观察行为。

交付物
- 可运行的 ApiSamples/ResilienceDemo 项目，端点：
  - GET /resilience/retry    → 调用 httpstat.us/500，触发重试
  - GET /resilience/timeout  → 调用 httpbin.org/delay/5，触发每次尝试超时
  - GET /resilience/circuit  → 连续失败后返回熔断状态
- 策略注册代码 Resilience/PollySetup.cs

验收标准
- /retry 返回最终失败状态码（>=500），并在控制台看到多次请求（重试）
- /timeout 返回 408/504 或超时异常被处理为 504（示例直接回传状态）
- 连续多次请求 /circuit，返回中包含 CircuitState=Open

运行
```
cd ApiSamples/ResilienceDemo
dotnet run
# 默认 8082
curl http://localhost:8082/resilience/retry
curl http://localhost:8082/resilience/timeout
curl http://localhost:8082/resilience/circuit
```

可选拓展
- 为策略添加日志回调（OnRetry/OnBreak/OnReset）并输出计数
- 在 OpenTelemetry 中记录外部依赖的重试与熔断事件
- 为非幂等请求禁用重试或使用幂等键