# 🎯 幸运智选 (LuckyChose)

> 基于学术算法的智能彩票选号工具

## 项目结构

```
LuckyChose/
├── docker-compose.yml          # MySQL + Redis 基础设施
├── database/init.sql           # 数据库初始化脚本
├── src/
│   ├── backend/                # C# .NET 9 Web API 后端
│   │   └── LuckyChose.Api/
│   ├── mobile/                 # Vue 3 + Vant 4 移动端
│   └── admin/                  # Vue 3 + Element Plus 管理后台
```

## 技术栈

| 组件 | 技术 |
|------|------|
| 后端 | ASP.NET Core 9 Web API + EF Core |
| 数据库 | MySQL 8.0 + Redis 6.0 |
| 移动端 | Vue 3 + Vite + Vant 4 + Pinia |
| 管理后台 | Vue 3 + Vite + Element Plus + ECharts |
| 认证 | JWT (用户/管理员分离角色) |

## 核心算法

- **蓝球预测**: 加权马尔可夫链（4期加权，权重 0.1/0.2/0.3/0.4）
- **红球组合**: 频率统计 + 热温冷号三等分 + 4项约束优化
- 支持双色球和大乐透两种彩种

## 快速启动

### 1. 启动基础设施

```bash
docker compose up -d
```

### 2. 启动后端

```bash
cd src/backend/LuckyChose.Api
dotnet run
# Swagger: http://localhost:5000/swagger
```

### 3. 启动管理后台

```bash
cd src/admin
npm install
npm run dev
# 访问: http://localhost:5174
```

### 4. 启动移动端

```bash
cd src/mobile
npm install
npm run dev
# 访问: http://localhost:5173
```

## 默认管理员

- 用户名: `admin`
- 密码: `admin123`

## API 文档

启动后端后访问 Swagger UI: `http://localhost:5000/swagger`
