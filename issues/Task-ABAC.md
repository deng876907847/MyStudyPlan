# 任务：实现基于资源的 ABAC 授权（文档编辑示例）

目标
- 使用 ASP.NET Core 自定义 AuthorizationRequirement + AuthorizationHandler，实现“用户只能在同租户，且为文档所有者或 Editor 角色，且满足时间限制时可编辑”的 ABAC 规则。
- 在最小 Demo API 中通过 IAuthorizationService.AuthorizeAsync(user, resource, requirement) 执行资源授权。

交付物
- 可运行的 ApiSamples/AbacDemo 项目，支持：
  - GET /docs/{id} 返回示例文档
  - PUT /docs/{id} 尝试编辑，成功则 200，未授权则 403
- 授权规则代码 Abac/DocumentAuthorization.cs
- 说明：如何用请求头模拟用户/租户/角色并验证授权路径

步骤
- 添加文件 Abac/DocumentAuthorization.cs（Requirement + Handler）
- 创建 ApiSamples/AbacDemo（最小 Program.cs，注册授权策略与模拟认证中间件）
- 在 PUT /docs/{id} 中用 IAuthorizationService 对资源执行 AuthorizeAsync
- 用请求头模拟用户：
  - X-User: <sub>
  - X-Tenant: <tenant>
  - X-Roles: CommaSeparated (如 Editor)

验收标准
- 情况一：同租户 + 拥有者 → PUT 返回 200
- 情况二：同租户 + 角色 Editor + 文档非机密 → 200
- 情况三：跨租户 → 403
- 情况四：机密文档且非工作时间 + 非 AllowAfterHours → 403

运行
```
cd ApiSamples/AbacDemo
dotnet run
# 默认 8081
curl -H "X-User: u1" -H "X-Tenant: t1" -H "X-Roles: Editor" http://localhost:8081/docs/1
curl -X PUT -H "Content-Type: application/json" -H "X-User: u1" -H "X-Tenant: t1" -d "{\"title\":\"new\"}" http://localhost:8081/docs/1
```

可选拓展
- 把“时间窗口”改成从配置读取
- 为 Handler 添加单元测试
- 将 ABAC 决策的原因写入审计日志（允许/拒绝 + 条件）