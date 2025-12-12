# 🤖 AutoMateX

<div align="center">

**Intelligent Automation Platform with AI/ML Capabilities**

Transform Mechanical, Electrical, and I&C requirements into automated workflows powered by machine learning.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-10-239120?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![ML.NET](https://img.shields.io/badge/ML.NET-3.0-FF6F00?style=for-the-badge)](https://dotnet.microsoft.com/apps/machinelearning-ai/ml-dotnet)
[![License](https://img.shields.io/badge/license-MIT-blue.svg?style=for-the-badge)](LICENSE)

[Features](#-features) • [Quick Start](#-quick-start) • [Documentation](#-documentation) • [API Reference](#-api-reference)

</div>

---

## 🌟 Overview

AutoMateX is an enterprise-grade ASP.NET Core Web API platform that combines intelligent automation with machine learning to streamline industrial and business workflows. Built with clean architecture principles, it offers robust requirements management, ML-powered automation scoring, and seamless Excel integration.

### Why AutoMateX?

- 🎯 **Smart Automation** - ML.NET powered scoring identifies automation opportunities automatically
- 🔄 **End-to-End Workflow** - From requirements capture to automated task execution
- 📊 **Data Integration** - Native Excel import/export and data flow visualization
- 🏗️ **Production Ready** - Enterprise patterns, error handling, and comprehensive API documentation
- 🚀 **Developer Friendly** - OpenAPI/Swagger docs, clean code, extensive examples

---

## ✨ Features

<table>
<tr>
<td width="50%">

### Core Capabilities

- ✅ **Requirements Management**
  - CRUD operations for Mechanical, Electrical & I&C
  - Automation potential analysis
  - Logic definition support

- ✅ **AI/ML Integration**
  - ML.NET SDCA regression model
  - Real-time automation scoring
  - Custom model training API

- ✅ **Data Flow Management**
  - Module interconnection mapping
  - Input/output configuration
  - Visual data flow tracking

</td>
<td width="50%">

### Technical Features

- ✅ **Excel Processing**
  - Import automation tasks from .xlsx
  - Export results and reports
  - Bulk operations support

- ✅ **REST API**
  - OpenAPI 3.0 specification
  - Interactive Swagger UI
  - Comprehensive endpoints

- ✅ **Enterprise Patterns**
  - Clean Architecture
  - SOLID principles
  - Dependency Injection
  - Custom middleware

</td>
</tr>
</table>

---

## 🚀 Quick Start

### Prerequisites

| Software | Version | Required |
|----------|---------|----------|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0+ | ✅ Yes |
| [Visual Studio Code](https://code.visualstudio.com/) | Latest | Recommended |
| [Git](https://git-scm.com/downloads) | Latest | ✅ Yes |
| [Postman](https://www.postman.com/downloads/) | Latest | For testing |

### Installation

```bash
# Clone the repository
git clone https://github.com/Rajar12345/AutoMateX.git
cd AutoMateX

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Access the Application

Once running, open your browser:

- 🌐 **Swagger UI**: https://localhost:7000
- 📄 **API Docs**: https://localhost:7000/openapi/v1.json
- 🔧 **API Base**: https://localhost:7000/api

> **Note**: Accept the SSL certificate warning for local development (click "Advanced" → "Proceed to localhost")

---

## 🧪 ML Model Training Workflow

Follow this complete workflow to test the AI/ML capabilities:

### 1️⃣ Check Initial Model Status

```http
GET https://localhost:7000/api/ML/model-info
```

**Expected Response:**
```json
{
  "modelExists": false,
  "message": "Model not trained yet. Use POST /api/ML/train to train the model."
}
```

### 2️⃣ Train the ML Model

```http
POST https://localhost:7000/api/ML/train
```

**Response:**
```json
{
  "success": true,
  "message": "ML model trained successfully",
  "trainingDataCount": 25,
  "modelPath": "automation_model.zip"
}
```

### 3️⃣ Verify Model Creation

```bash
# Windows PowerShell
Get-Item automation_model.zip | Select-Object Name, Length

# macOS/Linux
ls -lh automation_model.zip
```

### 4️⃣ Test Prediction

```http
POST https://localhost:7000/api/ML/predict
Content-Type: application/json

"Daily Excel report generation and email distribution"
```

**Response:**
```json
{
  "description": "Daily Excel report generation and email distribution",
  "automationScore": 0.91,
  "recommendation": "High automation potential",
  "modelUsed": "Trained ML Model"
}
```

### 5️⃣ Create ML-Scored Task

```http
POST https://localhost:7000/api/AutomationTasks
Content-Type: application/json

{
  "taskName": "Automated database backup and verification",
  "taskType": "Maintenance",
  "inputData": "{\"databases\": [\"production\", \"staging\"]}",
  "outputData": "{\"backupLocation\": \"s3://backups/\"}"
}
```

**Response:**
```json
{
  "id": 1,
  "taskName": "Automated database backup and verification",
  "isAutomated": true,
  "confidenceScore": 0.89
}
```

✅ **Success!** Your ML model is now actively scoring automation tasks.

---

## 📚 API Reference

### Requirements Management

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/Requirements` | GET | List all requirements |
| `/api/Requirements/{id}` | GET | Get specific requirement |
| `/api/Requirements` | POST | Create new requirement |
| `/api/Requirements/{id}` | PUT | Update requirement |
| `/api/Requirements/{id}` | DELETE | Delete requirement |
| `/api/Requirements/analyze` | POST | Analyze automation potential |

### Automation Tasks

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/AutomationTasks` | GET | List all tasks |
| `/api/AutomationTasks/{id}` | GET | Get specific task |
| `/api/AutomationTasks` | POST | Create task (auto ML-scored) |
| `/api/AutomationTasks/automated` | GET | Get automated tasks only |
| `/api/AutomationTasks/import-excel` | POST | Import from Excel file |
| `/api/AutomationTasks/export-excel` | POST | Export to Excel file |

### Machine Learning

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/ML/train` | POST | Train model with default data |
| `/api/ML/train-custom` | POST | Train with custom data |
| `/api/ML/model-info` | GET | Get model information |
| `/api/ML/predict` | POST | Test prediction |

### Modules Management

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/Modules` | GET | List all modules |
| `/api/Modules/{id}` | GET | Get specific module |
| `/api/Modules` | POST | Create new module |
| `/api/Modules/dataflow/{id}` | GET | Get module data flow |

---

## 📖 Usage Examples

### Create a Requirement

```http
POST /api/Requirements
Content-Type: application/json

{
  "requirementType": "Mechanical",
  "description": "Automated valve control for pressure regulation",
  "logicDefinition": "IF pressure > 100 PSI THEN close_valve",
  "isProcessed": false
}
```

### Analyze Automation Potential

```http
POST /api/Requirements/analyze
Content-Type: application/json

"Repetitive data entry from Excel to database"
```

**Response:**
```json
{
  "automationScore": 0.85,
  "recommendation": "High automation potential"
}
```

### Import Tasks from Excel

**Postman Setup:**
1. Method: `POST`
2. URL: `https://localhost:7000/api/AutomationTasks/import-excel`
3. Body: Select `form-data`
4. Key: `file` (change type to **File**)
5. Select your `.xlsx` file

---

## 🏗️ Project Structure

```
AutoMateX/
├── Controllers/              # API Controllers
│   ├── RequirementsController.cs
│   ├── ModulesController.cs
│   ├── AutomationTasksController.cs
│   └── MLController.cs
├── Models/                   # Domain Models
│   ├── UserRequirement.cs
│   ├── ApplicationModule.cs
│   └── AutomationTask.cs
├── Services/                 # Business Logic
│   ├── IMLService.cs
│   ├── MLService.cs
│   ├── IExcelService.cs
│   └── ExcelService.cs
├── Data/                     # Database Context
│   └── ApplicationDbContext.cs
├── DTOs/                     # Data Transfer Objects
├── Utilities/                # Helper Classes
├── Middleware/               # Custom Middleware
├── Extensions/               # Service Extensions
├── wwwroot/                  # Static Files
├── appsettings.json          # Configuration
├── Program.cs                # Entry Point
└── automation_model.zip      # Trained ML Model
```

---

## 🛠️ Technology Stack

**Backend Framework**
- ASP.NET Core 10.0 - Modern web framework
- C# 10 - Latest language features
- Entity Framework Core 10.0 - Database ORM

**Machine Learning**
- ML.NET 3.0 - Cross-platform ML framework
- SDCA Regression - Training algorithm

**Data Processing**
- ClosedXML - Excel file operations
- System.Text.Json - JSON serialization

**API & Documentation**
- OpenAPI 3.0 - API specification
- Swagger UI - Interactive documentation

**Database**
- SQL Server - Production database
- In-Memory Database - Development/Testing

---

## 🐛 Troubleshooting

<details>
<summary><strong>SSL Certificate Errors in Postman</strong></summary>

**Solution:**
1. Open Postman → Settings → General
2. Disable "SSL certificate verification"

Or trust the development certificate:
```bash
dotnet dev-certs https --trust
```
</details>

<details>
<summary><strong>Port Already in Use</strong></summary>

**Run on different port:**
```bash
dotnet run --urls "https://localhost:7001;http://localhost:5001"
```

**Or kill the existing process:**

Windows:
```powershell
netstat -ano | findstr :7000
taskkill /PID <PID> /F
```

macOS/Linux:
```bash
lsof -i :7000
kill -9 <PID>
```
</details>

<details>
<summary><strong>Build Errors</strong></summary>

**Clean and rebuild:**
```bash
dotnet clean
dotnet nuget locals all --clear
dotnet restore
dotnet build
```
</details>

<details>
<summary><strong>Excel Import Not Working</strong></summary>

**In Postman:**
1. Body → select `form-data`
2. Key: `file`
3. Change dropdown from "Text" to **File**
4. Select your `.xlsx` file
</details>

---

## 🤝 Contributing

Contributions are welcome! Here's how to get started:

1. **Fork** the repository
2. **Create** a feature branch: `git checkout -b feature/AmazingFeature`
3. **Commit** your changes: `git commit -m 'Add AmazingFeature'`
4. **Push** to the branch: `git push origin feature/AmazingFeature`
5. **Open** a Pull Request

Please ensure your code follows the existing style and includes appropriate tests.

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👤 Author

**Rajar**

- GitHub: [@Rajar12345](https://github.com/Rajar12345)
- Project: [AutoMateX](https://github.com/Rajar12345/AutoMateX)

---

## 🙏 Acknowledgments

- [ML.NET](https://dotnet.microsoft.com/apps/machinelearning-ai/ml-dotnet) - Microsoft's machine learning framework
- [ASP.NET Core](https://dotnet.microsoft.com/apps/aspnet) - Modern web framework
- [ClosedXML](https://github.com/ClosedXML/ClosedXML) - Excel processing library
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) - ORM framework

---

## 📞 Support

Having issues? Here's how to get help:

1. 📖 Check the [Troubleshooting](#-troubleshooting) section above
2. 🔍 Search [existing issues](https://github.com/Rajar12345/AutoMateX/issues)
3. 🐛 [Open a new issue](https://github.com/Rajar12345/AutoMateX/issues/new) with detailed information

---

## 🎯 Project Highlights

This project demonstrates professional-level skills in:

- ✅ **Clean Architecture** - Separation of concerns and SOLID principles
- ✅ **Machine Learning** - Real-world ML.NET implementation with training and prediction
- ✅ **REST API Design** - Industry-standard patterns and comprehensive documentation
- ✅ **Data Processing** - Complex data flow management and Excel integration
- ✅ **Database Operations** - EF Core with migrations and best practices
- ✅ **Code Quality** - Well-structured, maintainable, and testable code

---

<div align="center">

**⭐ Star this repo if you find it helpful!**

Built with ❤️ for Intelligent Automation

*Last Updated: December 2025*

</div>
