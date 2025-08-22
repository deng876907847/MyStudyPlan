# API 安全清单（生产基线）
- 传输安全：强制 HTTPS/HSTS，TLS1.2+；代理后端链路加密
- 请求面：CORS 白名单；速率限制；RequestTimeouts；MaxRequestBodySize；模型验证约束；JSON 反序列化限制
- 身份与授权：JWT Issuer/Audience/ClockSkew 严格；短期 Token + 刷新；密钥轮换；最小权限策略
- 机密管理：环境变量/Secret Manager/Key Vault；连接串/密钥定期轮换；DB 最小权限账户
- 输出与隐私：日志脱敏（PII/Secrets）；统一 ProblemDetails；不向客户端泄漏堆栈
- 观测：X-Request-ID/CorrelationId 贯通；关键事件有结构化日志/trace
- 容器与主机：非 root、只读根 FS、cap_drop、资源限额、ulimit、健康检查、滚动发布
- 依赖与漏洞：定期升级依赖，镜像/依赖扫描，基线/渗透测试