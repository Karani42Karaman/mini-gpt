# 🏗️ Mini GPT - Sistem Mimarisi

## 📋 Genel Bakış

Mini GPT, modern bir AI sohbet uygulamasıdır. Mikroservis mimarisi kullanarak React frontend, .NET 8 backend, MongoDB veritabanı ve Ollama AI engine'ini bir araya getirir.

## 🔄 Sistem Akış Şeması

### Ana Sistem Akışı

```mermaid
graph TB
    subgraph "🌐 Frontend Layer"
        A[React App] --> B[Model Selection]
        A --> C[Chat Interface]
        A --> D[Session Management]
        A --> E[Image Upload]
    end
    
    subgraph "🔧 Backend Layer"
        F[.NET 8 API] --> G[Model Service]
        F --> H[MongoDB Service]
        F --> I[Chat Controller]
        F --> J[Image Handler]
    end
    
    subgraph "🤖 AI Layer"
        K[Ollama Engine] --> L[Llama 3 Model]
        K --> M[LLaVA Model]
        K --> N[Mistral Model]
        K --> O[Code Llama Model]
    end
    
    subgraph "💾 Data Layer"
        P[MongoDB] --> Q[Chat Sessions]
        P --> R[Chat Messages]
        P --> S[User Data]
    end
    
    subgraph "🔌 MCP Layer"
        T[MCP Server] --> U[Tool Registry]
        T --> V[Resource Management]
        T --> W[Model Registry]
    end
    
    A --> F
    F --> K
    F --> P
    F --> T
    G --> W
```

### Detaylı Veri Akışı

```mermaid
sequenceDiagram
    participant U as User
    participant F as Frontend
    participant B as Backend
    participant M as MongoDB
    participant O as Ollama
    participant MCP as MCP Server
    
    U->>F: Mesaj gönder
    F->>B: POST /api/chat
    B->>M: Session kontrolü
    M-->>B: Session bilgisi
    B->>M: Mesaj kaydet
    B->>O: AI isteği gönder
    O-->>B: AI yanıtı
    B->>M: AI yanıtını kaydet
    B-->>F: Yanıt döndür
    F-->>U: Mesajı göster
    
    Note over U,MCP: Model Yönetimi
    U->>F: Model seç
    F->>B: GET /api/models
    B->>MCP: Model listesi iste
    MCP-->>B: Model listesi
    B-->>F: Modelleri döndür
    F-->>U: Model seçeneklerini göster
```

## 🏛️ Mimari Katmanları

### 1. Frontend Katmanı (React)

```mermaid
graph LR
    A[App.jsx] --> B[Chat Component]
    A --> C[Sidebar Component]
    A --> D[Model Selector]
    B --> E[Message List]
    B --> F[Input Area]
    C --> G[Session List]
    C --> H[New Chat Button]
```

**Teknolojiler:**
- **React 18** - Modern UI framework
- **Vite** - Hızlı build tool
- **Tailwind CSS** - Utility-first CSS
- **Lucide React** - Modern ikonlar

### 2. Backend Katmanı (.NET 8)

```mermaid
graph TB
    A[Program.cs] --> B[Controllers]
    A --> C[Services]
    A --> D[Models]
    
    B --> E[ChatController]
    B --> F[ModelController]
    B --> G[SessionController]
    
    C --> H[MongoDBService]
    C --> I[ModelService]
    
    D --> J[ChatMessage]
    D --> K[ChatSession]
    D --> L[AvailableModel]
```

**Teknolojiler:**
- **.NET 8** - Modern web framework
- **MongoDB.Driver** - NoSQL veritabanı
- **CORS** - Cross-origin güvenlik
- **Dependency Injection** - Loose coupling

### 3. AI Katmanı (Ollama)

```mermaid
graph LR
    A[Ollama Engine] --> B[Llama 3]
    A --> C[LLaVA]
    A --> D[Mistral]
    A --> E[Code Llama]
    
    B --> F[Text Generation]
    C --> G[Image Analysis]
    D --> H[Fast Inference]
    E --> I[Code Generation]
```

**Özellikler:**
- **Yerel Çalışma** - İnternet bağımsız
- **Çoklu Model** - Aynı anda birden fazla model
- **GPU Desteği** - Hızlandırılmış işlem
- **Dinamik Yükleme** - İhtiyaç anında model yükleme

### 4. Veri Katmanı (MongoDB)

```mermaid
graph TB
    A[MongoDB Database] --> B[Chat Sessions]
    A --> C[Chat Messages]
    A --> D[User Preferences]
    
    B --> E[Session ID]
    B --> F[Title]
    B --> G[Model Used]
    B --> H[Created Date]
    
    C --> I[Message ID]
    C --> J[Session ID]
    C --> K[Role]
    C --> L[Content]
    C --> M[Timestamp]
```

**Koleksiyonlar:**
- **sessions** - Sohbet oturumları
- **messages** - Mesaj geçmişi
- **models** - Model konfigürasyonları

Bu mimari dokümantasyonu, Mini GPT projesinin teknik detaylarını ve sistem akışını açıklamaktadır. Geliştirme ve bakım süreçlerinde referans olarak kullanılabilir.
