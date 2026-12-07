# EMC 启界

基于 .NET 10、Avalonia 12.0.1 和 LiquidGlassAvaloniaUI 0.2.0 的 Windows 桌面应用骨架。工作台提供可拖动的玻璃透镜和三种材质预设，材质调节页可实时修改折射、模糊和色散。

## 从源码运行

使用 .NET 10 SDK，在项目根目录运行：

```powershell
dotnet restore
dotnet run --project src/EmcQijie --no-restore
```

## 发布 Windows x64 版本

```powershell
dotnet publish src/EmcQijie -c Release -r win-x64 --self-contained -o artifacts/win-x64
```

打开 `artifacts/win-x64/EmcQijie.exe`。分发时保留该目录中的文件。

## 项目结构

- `src/EmcQijie/Views` 包含主窗口、导航和演示交互。
- `src/EmcQijie/Styles` 包含窗口配色和可复用控件样式。
- `src/EmcQijie/ViewModels/GlassMaterial.cs` 管理折射、模糊、色散和预设状态。
- `src/EmcQijie/Assets/fjord.png` 是为透镜演示生成的峡湾背景。透镜采样应用窗口内的内容。
- `vendor/LiquidGlassAvaloniaUI` 保存 [上游 v0.2.0 源码](https://github.com/KaranocaVe/LiquidGlassAvaloniaUI/tree/v0.2.0/LiquidGlassAvaloniaUI) 和 MIT 许可证。项目调整了 `LiquidGlassVisualRenderer` 的裁剪顺序，让偏离窗口原点的透镜也能采样到正确的背景。

<details>
<summary>内置 ImageGen 背景提示词</summary>

```text
Use case: photorealistic-natural. Asset type: landscape background photograph for the main liquid glass showcase in a Windows desktop starter app (image only, absolutely no UI). Cinematic aerial photography of a deep alpine lake or Norwegian fjord at blue hour, indigo sky, layered rocky mountain ridges above still reflective cobalt water, pale turquoise teal glacial mist and a soft, thin coral-pink sunset on the right horizon. Wide landscape 16:9 composition, with an eye-catching right-to-center high-contrast descending mountain ridge and a few bright thin bands of ripples across the water, clearly visible boundaries to show refraction. Left third darker and calmer for a text overlay rendered by the app. Rich restrained modern editorial color grade, elegant, crisp, atmospheric. No people, no buildings, no text, no logos, no borders, no cards, no overlays.
```

</details>
