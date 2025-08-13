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

### 5. MCP Katmanı (Python Flask)

```mermaid
graph LR
    A[MCP Server] --> B[Tool Registry]
    A --> C[Resource Management]
    A --> D[Model Registry]
    
    B --> E[get_recent_notes]
    B --> F[get_available_models]
    B --> G[add_model]
    
    C --> H[user://{id}]
    C --> I[models://list]
    
    D --> J[Model Config]
    D --> K[Model Metadata]
```

**Endpoints:**
- **/tools/run** - Tool çalıştırma
- **/resources/fetch** - Kaynak getirme
- **/models** - Model yönetimi

## 🔄 Veri Akış Detayları

### Mesaj Gönderme Süreci

1. **Kullanıcı Mesajı**
   ```
   Frontend → Backend → MongoDB → Ollama → Backend → MongoDB → Frontend
   ```

2. **Model Seçimi**
   ```
   Frontend → Backend → MCP Server → Backend → Frontend
   ```

3. **Görsel Analiz**
   ```
   Frontend → Backend → File System → Ollama → Backend → Frontend
   ```

### Session Yönetimi

```mermaid
stateDiagram-v2
    [*] --> NewSession
    NewSession --> ActiveSession
    ActiveSession --> MessageExchange
    MessageExchange --> ActiveSession
    ActiveSession --> ArchivedSession
    ArchivedSession --> [*]
    
    ActiveSession --> DeletedSession
    DeletedSession --> [*]
```

## 🔧 Konfigürasyon

### Environment Variables

```yaml
# Backend
MONGODB_CONNECTION_STRING: mongodb://admin:password123@mongodb:27017
MONGODB_DATABASE: minigpt
OLLAMA_API_URL: http://ollama:11434
MCP_API_URL: http://mcp:8081
UPLOAD_PATH: /data/uploads

# MongoDB
MONGO_INITDB_ROOT_USERNAME: admin
MONGO_INITDB_ROOT_PASSWORD: password123
```

### Docker Services

```yaml
services:
  mongodb:      # Veritabanı
  ollama:       # AI Engine
  mcp:          # Model Yönetimi
  backend:      # API Servisi
  frontend:     # Web Arayüzü
```

## 📊 Performans Metrikleri

### Sistem Gereksinimleri

| Bileşen | Minimum | Önerilen | Açıklama |
|---------|---------|----------|----------|
| **RAM** | 8GB | 16GB+ | AI modeller için |
| **CPU** | 4 çekirdek | 8 çekirdek+ | Paralel işlem |
| **GPU** | CPU | NVIDIA GPU | AI hızlandırma |
| **Disk** | 10GB | 50GB+ | Model depolama |

### Optimizasyon Stratejileri

1. **Model Caching** - Sık kullanılan modeller bellekte tutulur
2. **Connection Pooling** - MongoDB bağlantı havuzu
3. **Async Operations** - Asenkron işlemler
4. **Lazy Loading** - İhtiyaç anında model yükleme

## 🔒 Güvenlik

### Güvenlik Katmanları

```mermaid
graph TB
    A[Frontend] --> B[CORS Protection]
    B --> C[Backend API]
    C --> D[Input Validation]
    D --> E[Authentication]
    E --> F[Database]
    
    G[Environment Variables] --> H[Secure Config]
    I[HTTPS] --> J[Data Encryption]
```

### Güvenlik Önlemleri

- ✅ **CORS Configuration** - Cross-origin güvenliği
- ✅ **Input Validation** - Kullanıcı girdisi doğrulama
- ✅ **Environment Variables** - Hassas bilgi koruması
- ✅ **MongoDB Authentication** - Veritabanı güvenliği

## 🚀 Ölçeklenebilirlik

### Mikroservis Mimarisi

```mermaid
graph LR
    A[Load Balancer] --> B[Frontend Instances]
    A --> C[Backend Instances]
    A --> D[AI Engine Instances]
    
    B --> E[CDN]
    C --> F[Database Cluster]
    D --> G[Model Registry]
```

### Ölçeklendirme Stratejileri

1. **Horizontal Scaling** - Servis çoğaltma
2. **Database Sharding** - Veritabanı bölümleme
3. **Model Distribution** - Model dağıtımı
4. **Caching Layer** - Redis cache

## 🔍 Monitoring

### Logging Yapısı

```mermaid
graph LR
    A[Application Logs] --> B[Centralized Logging]
    B --> C[Log Analysis]
    C --> D[Alerting]
    
    E[Performance Metrics] --> F[Monitoring Dashboard]
    G[Error Tracking] --> H[Issue Resolution]
```

### Monitoring Metrikleri

- **Response Time** - API yanıt süreleri
- **Throughput** - İşlem kapasitesi
- **Error Rate** - Hata oranları
- **Resource Usage** - Kaynak kullanımı

---

Bu mimari dokümantasyonu, Mini GPT projesinin teknik detaylarını ve sistem akışını açıklamaktadır. Geliştirme ve bakım süreçlerinde referans olarak kullanılabilir.
