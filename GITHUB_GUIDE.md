# GitHub发布指南

## 📦 应该包含的文件/目录

### ✅ **必须包含的核心文件**

1. **源代码目录**
   - `Assets/TaoChi/` - **核心项目代码** ⭐
     - 所有 `.cs` 脚本文件
     - 所有 `.meta` 文件（Unity必需）
     - 场景文件 `.unity`
     - Prefabs
     - 材质和纹理（如果你有版权）

2. **项目配置文件**
   - `ProjectSettings/` - **保留重要设置，但排除用户特定设置**
     - 保留：所有 `.asset` 文件（除了 `EditorUserSettings.asset`）
     - 保留：`ProjectVersion.txt`
     - 保留：`TagManager.asset`
     - 保留：`InputManager.asset`
     - 保留：其他核心设置
   
   - `Packages/manifest.json` - **包依赖配置** ⭐
   - `Packages/packages-lock.json` - 可选，但建议保留

3. **核心资源（如果允许）**
   - `Assets/LeapMotionGestureDetection/` - 手势检测系统
   - `Assets/Samples/Ultraleap Tracking/` - Ultraleap示例
   - `Assets/TextMesh Pro/` - Unity内置包
   - `Assets/Resources/` - 资源文件

4. **文档文件**
   - `README.md` - 项目说明（需要创建）
   - `LICENSE` - 许可证文件（如果有）
   - 任何文档或说明文件

### ⚠️ **可选但建议包含**

1. **第三方资源（需检查许可证）**
   - `Assets/Simple Scroll-Snap/` - 如果许可证允许
   - `Assets/Demigiant/` - DOTween，通常可以包含
   - `Assets/SCI-FI UI Pack_Components V1/` - **需检查许可证**

2. **解决方案文件（可选）**
   - `.sln` 文件可以包含，但通常在 `.gitignore` 中排除

## ❌ 应该排除的文件/目录

### 🚫 **绝对不要提交**

1. **Unity生成文件**
   - `Library/` - **完全排除**（会自动重新生成）
   - `Temp/` - 临时文件
   - `Obj/` - 编译输出
   - `Logs/` - 日志文件
   - `UserSettings/` - 用户特定设置（布局等）

2. **构建产物**
   - `EXE/` - 编译后的可执行文件
   - `pottery_demo.app/` - Mac应用包
   - 所有 `.exe`, `.dll`, `.app` 文件
   - `EXE.zip` - 压缩的构建文件

3. **安装包文件**
   - `ultraleap-hand-tracking*.exe`
   - `ultraleap-hand-tracking*.zip`
   - 任何安装程序文件

4. **IDE和编辑器文件**
   - `.vs/` - Visual Studio
   - `.idea/` - JetBrains Rider
   - 所有 `.csproj` 文件（Unity会自动生成）
   - 所有 `.sln` 文件

5. **系统文件**
   - `.DS_Store` - macOS
   - `Thumbs.db` - Windows
   - 任何系统生成的临时文件

6. **第三方商业插件（需检查）**
   - `Assets/AVProVideo/` - **商业插件，不要提交**
   - 其他可能有许可证限制的资源

## 📝 发布步骤

### 步骤1：清理项目

```bash
# 删除构建文件
rm -rf EXE/
rm -rf pottery_demo.app/
rm -f *.exe *.zip

# 删除IDE文件
rm -rf .vs/
rm -rf .idea/
rm -f *.csproj *.sln

# 删除系统文件
find . -name ".DS_Store" -delete
find . -name "Thumbs.db" -delete
```

### 步骤2：创建 .gitignore

已经为你创建了 `.gitignore` 文件，包含所有应该排除的内容。

### 步骤3：创建 README.md

参考下面的 README 模板创建项目说明。

### 步骤4：检查许可证

**重要：** 在提交前，检查以下资源的许可证：

1. **SCI-FI UI Pack** - 通常在Unity Asset Store购买，不能直接分发
2. **AVProVideo** - 商业插件，不能提交
3. **Simple Scroll-Snap** - 检查是否允许开源使用
4. **DOTween** - 通常允许使用

### 步骤5：初始化Git仓库

```bash
# 初始化Git
git init

# 添加所有文件（.gitignore会自动过滤）
git add .

# 提交
git commit -m "Initial commit: VR Pottery Simulation System"

# 添加远程仓库
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git

# 推送
git push -u origin main
```

## 🔍 文件大小检查

在提交前检查仓库大小：

```bash
# 检查将要提交的文件大小
git ls-files | xargs du -ch | tail -1
```

**建议：**
- 如果仓库 > 100MB，考虑使用 Git LFS 或移除大文件
- 如果有大纹理或模型，考虑压缩或使用外部存储

## 📋 提交清单

- [ ] 已清理所有构建文件和临时文件
- [ ] 已创建并配置 `.gitignore`
- [ ] 已检查第三方资源许可证
- [ ] 已创建 `README.md`
- [ ] 已检查仓库大小（建议 < 100MB）
- [ ] 核心代码文件完整（`Assets/TaoChi/`）
- [ ] 项目配置文件完整（`ProjectSettings/`, `Packages/`）
- [ ] 已移除所有敏感信息（API密钥等）
- [ ] 已测试克隆后的项目是否可以正常打开

## 🎯 核心目录结构（提交后）

```
Leap_2_TaoChi/
├── .gitignore
├── README.md
├── Assets/
│   ├── TaoChi/              # ⭐ 核心代码
│   ├── LeapMotionGestureDetection/
│   ├── Samples/
│   ├── TextMesh Pro/
│   └── Resources/
├── ProjectSettings/         # ⭐ 项目设置
├── Packages/
│   ├── manifest.json        # ⭐ 依赖配置
│   └── packages-lock.json
└── (其他资源，如果许可证允许)
```

## ⚠️ 特别注意

1. **Newtonsoft.Json.dll** - 在 `Assets/TaoChi/` 中，如果是第三方库，考虑使用包管理器安装

2. **场景文件** - 确保 `Assets/TaoChi/Scenes/Main.unity` 和主要场景都已提交

3. **第三方包** - Ultraleap包会通过manifest.json自动下载，不需要提交整个包

4. **大文件** - 如果有视频、高分辨率纹理等，考虑使用Git LFS或外部链接
