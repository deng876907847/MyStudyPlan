# .NET 生产诊断速查
## 1) 活体指标（先看）
dotnet-counters monitor --counters System.Runtime,Microsoft.AspNetCore.Hosting,Microsoft.AspNetCore.Server.Kestrel -p <PID>

关注：CPU、ThreadPool Queue Length、GC Heap Size、% Time in GC、Kestrel 请求队列/失败率

## 2) 火焰图（高 CPU/延迟）
dotnet-trace collect -p <PID> --providers Microsoft-AspNetCore-Hosting,System.Threading.Tasks.TplEventSource --format Speedscope
# 使用 speedscope.app 打开 .nettrace

## 3) 内存
dotnet-gcdump collect -p <PID>
dotnet-dump collect -p <PID>
dotnet-dump analyze dump.dmp
> dumpheap -stat
> gcroot <addr>

## 4) 容器/主机崩溃自动转储
环境变量（.NET 6+）：
- DOTNET_DbgEnableMiniDump=1
- DOTNET_DbgMiniDumpType=2
- DOTNET_DbgMiniDumpName=/tmp/dumps/%e_%p_%t.dmp

## 5) 线程池饥饿判定
- counters：Queue Length 升高
- trace：同步等待热点
- 修复：全链路 async、避免 Wait/Result、控制并发与超时

## 6) 现场保存顺序
counters → trace（CPU）/ dump（崩溃或内存）→ 标注时间线/版本 → 回放复盘