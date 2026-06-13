# 🌤️ Weather Agent - Semantic Kernel 天气查询智能体

基于 Semantic Kernel 的天气查询 Agent，使用自然语言与 LLM 对话获取天气信息。

## 🚀 功能特性

- 🌍 查询任意城市当前天气
- 📅 获取未来几天天气预报
- 💬 自然语言对话
- 🔌 集成 OpenWeatherMap API

## 📦 前置要求

- .NET 8.0 SDK
- OpenAI API Key
- OpenWeatherMap API Key（可选，不配置会使用模拟数据）

## 🔧 配置方式

### 方式 1：使用 appsettings.json

复制 `appsettings.json.example` 为 `appsettings.json` 并填入你的 API Key：

```json
{
  "OpenAI": {
    "ApiKey": "sk-...",
    "Model": "gpt-4o-mini"
  },
  "Weather": {
    "ApiKey": "your-openweathermap-key"
  }
}
```

### 方式 2：使用环境变量

```powershell
$env:OPENAI_API_KEY = "sk-..."
$env:WEATHER_API_KEY = "your-key"
```

### 方式 3：使用 User Secrets

```powershell
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "sk-..."
dotnet user-secrets set "Weather:ApiKey" "your-key"
```

## 🏃 运行项目

```powershell
cd SK-Playground
dotnet restore
dotnet run
```

## 💬 使用示例

```
👤 你: 北京今天的天气怎么样？
🤖 Agent: 🌤️ 北京 当前天气：晴朗，温度 25°C...

👤 你: 上海未来3天会下雨吗？
🤖 Agent: 📅 上海 未来3天天气预报：...
```

## 📚 技术栈

- .NET 8.0
- Semantic Kernel 1.24.0
- OpenAI GPT-4o-mini
- OpenWeatherMap API
