# NOTICE

OpenKleins-CSharp 是《环行旅舍》的本地服务端、运行时补丁和安装器

本项目用于互操作性研究和数字保存，目的是让使用者合法持有的客户端能够连接本地服务端。本项目与《环行旅舍》的开发方、运营方无任何关联，也未获得其授权或认可

## 游戏内容与知识产权

《环行旅舍》及其全部内容，包括但不限于程序代码、美术资源、模型、音频、文本、配置数据和 UI 资源，一切权利归其原权利人所有

本仓库不包含以下内容：

- 游戏二进制文件
- `GameAssembly.dll`
- `*.assets` 资源文件
- 游戏原版 Lua 文件及其副本
- IL2CPP 反编译产物
- 游戏配置表
- `bk.zip` 及其解包内容
- 用户存档

运行时导出的配置快照和存档保存在使用者自己的机器上

## 与原项目的关系

本项目受 [AkiharaHoshina](https://github.com/AkiharaHoshina) 的 OpenKleins 项目启发

本项目独立依据开发者本机上的游戏反编译结果进行开发，未使用其源代码

OpenKleins-CSharp 的使用 GPL-3.0 许可证授权，具体见 [LICENSE](LICENSE)

## 第三方组件

本项目使用或随发布版本提供以下第三方组件，各组件的著作权归其原作者所有，并遵循各自的许可证

| 组件 | 用途 | 许可证 |
|---|---|---|
| BepInEx | 游戏插件加载器 | LGPL-2.1 |
| HarmonyX / 0Harmony | 运行时方法补丁 | MIT |
| Il2CppInterop | IL2CPP 互操作 | LGPL-2.1 |
| LiteNetLib | 客户端与服务端通信 | MIT |
| MessagePack for C# | 内部消息序列化 | MIT |
| Serilog | 服务端日志 | Apache-2.0 |
| Serilog.Sinks.Console | 控制台日志输出 | Apache-2.0 |
| Serilog.Sinks.File | 文件日志输出 | Apache-2.0 |
| Microsoft.Extensions.Hosting | 服务端宿主 | MIT |
| .NET Runtime | 运行时和基础库 | MIT |

完整的版权声明、上游链接和许可证文本见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) 与 [licenses](licenses/README.md)

`loader/` 目录中的 BepInEx 及其依赖保持原项目的许可证和版权声明

`OpenKleins.Patcher` 在编译时引用使用者客户端中的 `Assembly-CSharp`、`Il2Cppmscorlib`、`UnityEngine` 和 `BestHTTP` 等程序集
