# TouchDisplayMapper

Windows 触摸屏映射修复工具，用于多显示器场景下把触摸输入重新绑定到真正的触摸屏。

## 运行

直接运行：

```powershell
.\publish\win-x64-single\TouchDisplayMapper.exe
```

或从项目目录构建：

```powershell
dotnet build --configfile NuGet.Config
```

发布自包含单文件：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o .\publish\win-x64-single
```

## 使用步骤

1. 点击“显示编号”，确认每个物理显示器对应的编号。
2. 在列表中选择真正支持触摸的显示器。
3. 检查“自动跳过屏幕数”。默认值为目标屏幕编号减 1。
4. 点击“开始映射”。
5. Windows 官方触摸屏设置向导出现后，程序会自动按 Enter 跳过非目标屏幕。
6. 当提示出现在目标触摸屏时，用手指点一下该屏幕。
7. 回到工具点击“验证触摸”，确认触摸点落在目标屏幕上。

## 说明

该工具使用 Windows 自带的 `MultiDigiMon.exe` 完成系统级触摸显示器映射，不直接修改驱动或注册表。目标屏幕上的一次真实触摸确认仍然需要人工完成，这是 Windows 官方配置流程的关键确认步骤。
