# 使用 GitHub Desktop 创建仓库指南

## 📋 前置准备

1. **安装 GitHub Desktop**
   - 如果还没安装：https://desktop.github.com/
   - 登录你的 GitHub 账号

2. **准备项目**
   - 确保已经创建了 `.gitignore` 文件（已完成 ✅）
   - 清理不必要的文件（可选项）

## 🚀 详细步骤

### 步骤 1: 创建本地仓库

#### 方法 A: 在当前项目文件夹创建（推荐）

1. 打开 **GitHub Desktop**
   
2. 点击左上角菜单：
   - **File** → **Add Local Repository...**
   - 或按快捷键 `Cmd + O` (Mac) / `Ctrl + O` (Windows)

3. 点击 **"Create a New Repository on Your Hard Drive"** 按钮
   - 或者直接选择当前项目文件夹

4. 填写信息：
   - **Name**: `Leap_2_TaoChi` (或你想要的仓库名)
   - **Local Path**: `/Users/huilinghuang/Desktop/Leap_2_TaoChi`
   - **Git Ignore**: 选择 **Unity** (会自动识别 Unity 项目)
   - **License**: 可选择（如 MIT License）
   - **Initialize this repository with a README**: **不要勾选**（因为我们已经有了）

5. 点击 **"Create Repository"**

#### 方法 B: 如果项目已经有 .git 文件夹

如果项目已经初始化过 Git，直接：
1. **File** → **Add Local Repository...**
2. 选择项目文件夹：`/Users/huilinghuang/Desktop/Leap_2_TaoChi`
3. 点击 **"Add Repository"**

### 步骤 2: 检查文件状态

创建仓库后，GitHub Desktop 会显示：

1. **左侧文件列表** - 显示所有待提交的文件
   - ✅ **绿色勾选** = 已暂存（staged）
   - ⚠️ **黄色感叹号** = 未暂存（unstaged）
   - ❌ **红色X** = 被忽略（在 .gitignore 中）

2. **底部提交信息框**
   - Summary（必需）
   - Description（可选）

### 步骤 3: 选择要提交的文件

1. **查看文件列表**
   - 应该看到很多文件，但 `Library/`, `EXE/`, `Logs/` 等应该已经被忽略（红色X）

2. **全选所有文件**
   - 点击文件列表上方的复选框 **"Select All"**
   - 或者手动勾选需要的文件

3. **检查 .gitignore 是否生效**
   - 确认以下文件/文件夹被忽略（显示红色X）：
     - ✅ `Library/`
     - ✅ `Temp/`
     - ✅ `Logs/`
     - ✅ `EXE/`
     - ✅ `*.exe`, `*.dll`
     - ✅ `UserSettings/`

### 步骤 4: 提交文件（首次提交）

1. **填写提交信息**
   - **Summary**: `Initial commit: VR Pottery Simulation System`
   - **Description**（可选）:
     ```
     - Procedural mesh generation system
     - Ultraleap hand tracking integration
     - Real-time deformation algorithm
     - Material and lighting system
     ```

2. **点击 "Commit to main"** 按钮
   - 这会创建你的第一个提交

### 步骤 5: 发布到 GitHub

提交后，你会看到：

1. **"Publish repository"** 按钮出现在顶部
   - 点击这个按钮

2. **填写发布信息**
   - **Name**: `Leap_2_TaoChi` (或你想要的名字)
   - **Description**: `VR Pottery Simulation System with Ultraleap Hand Tracking`
   - **Keep this code private**: 
     - ☑️ 勾选 = 私有仓库（只有你能看到）
     - ☐ 不勾选 = 公开仓库（所有人可见）

3. **点击 "Publish Repository"**
   - GitHub Desktop 会自动上传所有提交的文件

### 步骤 6: 等待上传完成

1. 上传进度会显示在 GitHub Desktop 底部
2. 上传完成后，会显示：
   - ✅ "Successfully published repository"
   - 会有一个链接可以直接打开 GitHub 网页

## 🎯 完整流程图

```
1. 打开 GitHub Desktop
   ↓
2. File → Add Local Repository → Create New
   ↓
3. 选择项目文件夹，设置仓库名
   ↓
4. 检查文件，确认 .gitignore 生效
   ↓
5. 勾选所有需要的文件
   ↓
6. 填写提交信息，点击 Commit
   ↓
7. 点击 "Publish repository"
   ↓
8. 设置公开/私有，点击 Publish
   ↓
9. ✅ 完成！仓库已创建在 GitHub
```

## 🔍 常见问题解决

### 问题 1: 文件太多，上传很慢

**解决方案**:
1. 检查 `.gitignore` 是否正确配置
2. 确认大文件被忽略（如 `Library/`）
3. 如果还是很大，可以先排除一些资源包

### 问题 2: 看到很多不应该提交的文件

**解决方案**:
1. 检查 `.gitignore` 文件是否存在
2. 在 GitHub Desktop 中：
   - 右键点击文件 → **Ignore**
   - 或者手动编辑 `.gitignore`

### 问题 3: 提交时提示文件被锁定

**解决方案**:
1. 关闭 Unity 编辑器
2. 重新尝试提交

### 问题 4: 想删除已提交的文件

**解决方案**:
1. 在 GitHub Desktop 中右键点击文件
2. 选择 **"Discard changes"** 或 **"Delete"**
3. 然后再次提交

## 📝 后续更新

当你修改代码后：

1. **GitHub Desktop 会自动检测变化**
   - 修改的文件会显示在左侧
   
2. **勾选要提交的文件**

3. **填写提交信息**

4. **点击 "Commit to main"**

5. **点击 "Push origin"** 上传到 GitHub

## 💡 提示

### 提交前检查清单

- [ ] 确认 `.gitignore` 文件存在
- [ ] 检查大文件是否被忽略（Library, EXE等）
- [ ] 确认核心代码都在 `Assets/TaoChi/`
- [ ] README.md 已更新个人信息
- [ ] 没有包含敏感信息（API密钥等）
- [ ] Unity 编辑器已关闭

### 最佳实践

1. **提交频率**: 完成一个功能后提交一次
2. **提交信息**: 写清楚做了什么改动
3. **分支管理**: 可以创建分支来测试新功能
4. **备份**: 定期推送到 GitHub

## 🎨 界面说明

### GitHub Desktop 主要区域

```
┌─────────────────────────────────────┐
│  [Repository Name]  [Branch: main]  │  ← 仓库和分支名
├─────────────────────────────────────┤
│                                     │
│  Changes (待提交的文件列表)           │
│  ┌──────────────────────────────┐  │
│  │ ☑️ Assets/TaoChi/...         │  │
│  │ ☑️ ProjectSettings/...       │  │
│  │ ❌ Library/ (ignored)        │  │
│  └──────────────────────────────┘  │
│                                     │
├─────────────────────────────────────┤
│ Summary: [填写提交信息]              │  ← 提交信息
│ Description:                        │
│                                     │
│ [Commit to main] [Publish repo]     │  ← 操作按钮
└─────────────────────────────────────┘
```

## ✅ 完成后的验证

发布成功后：

1. 点击 **"View on GitHub"** 打开网页
2. 确认仓库包含：
   - ✅ `README.md`
   - ✅ `.gitignore`
   - ✅ `Assets/TaoChi/` 文件夹
   - ✅ `ProjectSettings/` 文件夹
   - ✅ `Packages/manifest.json`
3. 确认仓库大小合理（< 100MB）

## 🔗 相关链接

- GitHub Desktop 下载: https://desktop.github.com/
- GitHub 账户设置: https://github.com/settings/profile
- Unity Git 最佳实践: https://docs.unity3d.com/Manual/VersionControl.html

---

**现在你可以开始创建仓库了！如果遇到任何问题，随时告诉我。** 🚀
