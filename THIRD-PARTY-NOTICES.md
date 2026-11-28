# Third-Party Notices

| 组件 | 版本或来源 | 用途 | 许可证 |
|---|---|---|---|
| BepInEx | 6.0.0-be.697, loader/BepInEx | 游戏插件加载器 | LGPL-2.1 |
| HarmonyX / 0Harmony | loader/BepInEx/core | 运行时方法补丁 | MIT |
| Il2CppInterop | loader/BepInEx/core | IL2CPP 互操作 | LGPL-2.1 |
| Cpp2IL / LibCpp2IL | loader/BepInEx/core | IL2CPP 分析依赖 | 见 BepInEx 上游 |
| AsmResolver | loader/BepInEx/core | 程序集分析依赖 | MIT |
| Mono.Cecil / MonoMod | loader/BepInEx/core | 程序集和运行时补丁依赖 | MIT 或见上游 |
| Iced | loader/BepInEx/core | x86 指令解码依赖 | MIT |
| Gee.External.Capstone | loader/BepInEx/core | 反汇编依赖 | 见 BepInEx 上游 |
| Doorstop | loader/winhttp.dll | BepInEx 注入器 | 见 BepInEx 上游 |
| LiteNetLib | 2.1.5 | 客户端和服务端通信 | MIT |
| MessagePack for C# | 3.1.12 | 内部消息序列化 | MIT |
| Serilog | 4.4.0 | 服务端日志 | Apache-2.0 |
| Serilog.Sinks.Console | 6.1.1 | 控制台日志输出 | Apache-2.0 |
| Serilog.Sinks.File | 7.0.0 | 文件日志输出 | Apache-2.0 |
| Microsoft.Extensions.Hosting | 11.0.0 | 服务端宿主 | MIT |
| .NET Runtime | net10.0 / loader dotnet 6.0 | 运行时和基础库 | MIT |

## 各组件说明

### BepInEx

BepInEx 以 LGPL-2.1 发布

- 上游项目：https://github.com/BepInEx/BepInEx
- 本仓库中的 `loader/BepInEx` 是上游构建，未由本项目修改
- 许可证说明见 [licenses/BepInEx-NOTICE.txt](licenses/BepInEx-NOTICE.txt)
- 完整许可证文本：[licenses/LGPL-2.1.txt](licenses/LGPL-2.1.txt)

### HarmonyX

HarmonyX 以 MIT 发布

- 上游项目：https://github.com/BepInEx/HarmonyX
- 本地许可证副本：[licenses/HarmonyX-LICENSE.txt](licenses/HarmonyX-LICENSE.txt)
- 版权声明：Copyright (c) 2020 BepInEx

### Il2CppInterop

Il2CppInterop 以 LGPL-2.1 发布

- 上游项目：https://github.com/BepInEx/Il2CppInterop
- 本仓库中的程序集是上游构建，未由本项目修改
- 完整许可证文本：[licenses/LGPL-2.1.txt](licenses/LGPL-2.1.txt)

### LiteNetLib

LiteNetLib 以 MIT 发布

- 上游项目：https://github.com/RevenantX/LiteNetLib
- 版权声明：Copyright 2026 Ruslan Pyrch
- 许可证文本：[licenses/MIT.txt](licenses/MIT.txt)

### MessagePack for C#

MessagePack for C# 以 MIT 发布

- 上游项目：https://github.com/MessagePack-CSharp/MessagePack-CSharp
- 版权声明：Copyright (c) Yoshifumi Kawai and contributors
- 许可证文本：[licenses/MIT.txt](licenses/MIT.txt)

### Serilog

Serilog、Serilog.Sinks.Console 和 Serilog.Sinks.File 以 Apache-2.0 发布

- 上游项目：https://serilog.net/
- 版权声明：Copyright (c) Serilog Contributors
- 许可证文本：[licenses/Apache-2.0.txt](licenses/Apache-2.0.txt)

### Microsoft.Extensions.Hosting

Microsoft.Extensions.Hosting 以 MIT 发布

- 上游项目：https://github.com/dotnet/runtime
- 版权声明：Copyright (c) Microsoft Corporation
- 许可证文本：[licenses/MIT.txt](licenses/MIT.txt)

### .NET Runtime

.NET Runtime 以 MIT 发布，并带有自己的第三方通知文件

- 上游项目：https://github.com/dotnet/runtime
- 许可证文本：[licenses/DotNet-LICENSE.txt](licenses/DotNet-LICENSE.txt)
- 第三方通知：[licenses/DotNet-ThirdPartyNotices.txt](licenses/DotNet-ThirdPartyNotices.txt)

## 许可证文件索引

| 文件 | 内容 |
|---|---|
| [licenses/GPL-3.0.txt](licenses/GPL-3.0.txt) | 本项目原创代码使用的 GPL-3.0 全文 |
| [licenses/AGPL-3.0.txt](licenses/AGPL-3.0.txt) | 原项目参考的 AGPL-3.0 全文 |
| [licenses/MIT.txt](licenses/MIT.txt) | MIT 许可证文本 |
| [licenses/Apache-2.0.txt](licenses/Apache-2.0.txt) | Apache-2.0 许可证全文 |
| [licenses/LGPL-2.1.txt](licenses/LGPL-2.1.txt) | LGPL-2.1 许可证全文 |
| [licenses/LGPL-2.1-NOTICE.txt](licenses/LGPL-2.1-NOTICE.txt) | LGPL-2.1 源码获取和分发说明 |
| [licenses/BepInEx-NOTICE.txt](licenses/BepInEx-NOTICE.txt) | BepInEx 及其运行时依赖说明 |
| [licenses/DotNet-LICENSE.txt](licenses/DotNet-LICENSE.txt) | .NET Runtime 许可证 |
| [licenses/DotNet-ThirdPartyNotices.txt](licenses/DotNet-ThirdPartyNotices.txt) | .NET Runtime 第三方通知 |

## 游戏内容

本仓库不包含《环行旅舍》的游戏二进制、资源包、原版 Lua、配置表或存档

`OpenKleins.Patcher` 编译时可能引用使用者客户端中的程序集，但这些程序集不随本仓库分发

游戏内容及其知识产权归属见 [NOTICE.md](NOTICE.md)
