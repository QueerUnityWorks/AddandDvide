# 发布 Number-JC 网页版

[在线试玩](https://queerunityworks.github.io/AddandDvide/) · [版本下载](https://github.com/QueerUnityWorks/AddandDvide/releases) · [部署记录](https://github.com/QueerUnityWorks/AddandDvide/actions/workflows/webgl.yml)

1. 在 Windows 上安装 ProjectSettings/ProjectVersion.txt 指定的 Unity 版本及 WebGL Build Support。保存场景并关闭编辑器。在项目根目录用 PowerShell 7 运行 `./Build-WebGL.ps1`。脚本使用 Unity Hub 默认安装目录，会将当前工作区切换到 WebGL 平台。
2. 在 GitHub 创建指向对应提交的正式 Release，标签使用 `v` 开头的版本号。发布前上传 `Logs/Publish/Number-JC-WebGL.zip`，保留文件名。只上传可信构建，压缩包中的 JavaScript 会在站点运行。
3. 发布后查看 Publish WebGL。工作流跳过预发布版本，校验文件和 WebAssembly 模块后部署到 GitHub Pages。Unity 构建在本机完成，仓库无需保存 Unity 登录信息。

如需回滚，在 Publish WebGL 的 Run workflow 中选择 main 并填写旧版本标签。回滚仅更新站点。

如需本地预览，在解压目录运行 `python -m http.server 8000 --bind 127.0.0.1`，打开 [本地游戏](http://127.0.0.1:8000/)。
