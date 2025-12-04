# GitHub发布快速清单

## ✅ 必须包含 (MUST INCLUDE)

1. **核心代码** ⭐
   - `Assets/TaoChi/` - **全部内容**（这是你的主要项目代码）

2. **项目配置** ⭐
   - `ProjectSettings/` - 保留，但排除 `EditorUserSettings.asset`
   - `Packages/manifest.json` - 必需

3. **核心资源**
   - `Assets/LeapMotionGestureDetection/` - 手势检测
   - `Assets/Samples/Ultraleap Tracking/` - Ultraleap示例
   - `Assets/TextMesh Pro/` - Unity包
   - `Assets/Resources/` - 资源文件

4. **文档**
   - `README.md` - 已创建
   - `.gitignore` - 已创建

## ❌ 必须排除 (MUST EXCLUDE)

1. **Unity自动生成**
   - `Library/` - 完全排除
   - `Temp/` - 临时文件
   - `Logs/` - 日志
   - `UserSettings/` - 用户设置
   - `Obj/` - 编译输出

2. **构建产物**
   - `EXE/` - 可执行文件
   - `pottery_demo.app/` - Mac应用
   - 所有 `.exe`, `.dll`, `.app`

3. **安装包**
   - `ultraleap-hand-tracking*.exe/zip`
   - `EXE.zip`

4. **IDE文件**
   - `.vs/`, `.idea/`
   - 所有 `.csproj`, `.sln` 文件

5. **商业插件** ⚠️
   - `Assets/AVProVideo/` - **不要提交**（商业插件）

## ⚠️ 需检查许可证 (CHECK LICENSE)

以下资源需要检查是否允许开源发布：

- [ ] `Assets/SCI-FI UI Pack_Components V1/` - Unity Asset Store资源
- [ ] `Assets/Simple Scroll-Snap/` - 检查许可证
- [ ] `Assets/Demigiant/` (DOTween) - 通常可以

## 🚀 快速发布命令

```bash
# 1. 确保在项目根目录
cd /Users/huilinghuang/Desktop/Leap_2_TaoChi

# 2. 初始化Git（如果还没初始化）
git init

# 3. 添加所有文件（.gitignore会自动过滤）
git add .

# 4. 提交
git commit -m "Initial commit: VR Pottery Simulation System"

# 5. 在GitHub创建仓库后，添加远程地址
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git

# 6. 推送
git push -u origin main
```

## 📊 预计仓库大小

- 核心代码 (`Assets/TaoChi/`): ~1-2 MB
- 手势检测系统: ~5-10 MB  
- Ultraleap示例: ~20-30 MB
- 其他资源: ~10-50 MB

**总计估算**: 50-100 MB (在可接受范围内)

## ⚡ 发布前检查

- [ ] 已清理所有 `.exe`, `.dll`, `.app` 文件
- [ ] 已检查第三方资源许可证
- [ ] 已阅读并理解 `.gitignore` 内容
- [ ] 已更新 `README.md` 中的个人信息
- [ ] 已测试：克隆后能否在Unity中正常打开

## 📝 建议

如果仓库太大（>100MB），考虑：

1. 使用 Git LFS 存储大文件
2. 移除不必要的资源包
3. 使用外部链接引用大型资源
4. 压缩纹理和模型文件
