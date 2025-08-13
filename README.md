# 🤖 Mini GPT - Modern AI Sohbet Uygulaması

<div align="center">

![Mini GPT](https://img.shields.io/badge/Mini-GPT-blue?style=for-the-badge&logo=robot)
![React](https://img.shields.io/badge/React-18.2.0-61DAFB?style=for-the-badge&logo=react)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=.net)
![MongoDB](https://img.shields.io/badge/MongoDB-7.0-47A248?style=for-the-badge&logo=mongodb)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker)

**Modern, özelleştirilebilir AI sohbet uygulaması**  
MongoDB ile sohbet geçmişi, dinamik model yönetimi ve modern UI

[🚀 Hızlı Başlangıç](#-hızlı-başlangıç) • [📱 Özellikler](#-özellikler) • [🏗️ Mimari](#️-mimari) • [🔧 Kurulum](#-kurulum)

</div>

---

## 📱 Özellikler

### 🎨 **Modern Kullanıcı Arayüzü**
- **Responsive Tasarım**: Tailwind CSS ile modern ve uyumlu arayüz
- **Gerçek Zamanlı Sohbet**: Anlık mesajlaşma deneyimi
- **Sidebar Navigasyon**: Kolay sohbet geçmişi yönetimi
- **Loading Animasyonları**: Kullanıcı dostu geri bildirimler

### 🤖 **AI Model Yönetimi**
- **Çoklu Model Desteği**: Llama 3, LLaVA, Mistral, Code Llama
- **Dinamik Model Ekleme**: Yeni modeller kolayca eklenebilir
- **Model Seçimi**: Dropdown ile istediğiniz modeli seçin
- **Görsel Analiz**: LLaVA ile görsel yükleme ve analiz

### 💾 **Veri Yönetimi**
- **MongoDB Entegrasyonu**: Kalıcı sohbet geçmişi
- **Session Yönetimi**: Sohbet oturumları oluşturma ve silme
- **Otomatik Başlık**: Sohbet başlıkları otomatik oluşturulur
- **Mesaj Geçmişi**: Tüm konuşmalar kaydedilir

### 🔧 **Gelişmiş Özellikler**
- **MCP Server**: Model yönetimi için MCP protokolü
- **Docker Containerization**: Kolay dağıtım ve çalıştırma
- **CORS Desteği**: Güvenli cross-origin istekler
- **Environment Variables**: Güvenli konfigürasyon

---

## 🏗️ Mimari

### Sistem Akış Şeması

```mermaid
graph TB
    subgraph "Frontend (React)"
        A[Kullanıcı Arayüzü] --> B[Model Seçimi]
        A --> C[Mesaj Gönderme]
        A --> D[Sohbet Geçmişi]
        A --> E[Görsel Yükleme]
    end
    
    subgraph "Backend (.NET 8)"
        F[API Gateway] --> G[Model Service]
        F --> H[MongoDB Service]
        F --> I[Chat Controller]
        F --> J[Image Upload]
    end
    
    subgraph "AI Services"
        K[Ollama] --> L[Llama 3]
        K --> M[LLaVA]
        K --> N[Mistral]
        K --> O[Code Llama]
    end
    
    subgraph "Data Layer"
        P[MongoDB] --> Q[Sessions]
        P --> R[Messages]
    end
    
    subgraph "MCP Server"
        S[Model Management] --> T[Tool Registry]
        S --> U[Resource Management]
    end
    
    A --> F
    F --> K
    F --> P
    F --> S
    G --> S
```

### Teknoloji Stack

| Katman | Teknoloji | Açıklama |
|--------|-----------|----------|
| **Frontend** | React 18 + Vite + Tailwind CSS | Modern, responsive UI |
| **Backend** | .NET 8 Web API | RESTful API servisleri |
| **Database** | MongoDB 7.0 | NoSQL veritabanı |
| **AI Engine** | Ollama | Yerel AI model yönetimi |
| **MCP Server** | Python Flask | Model yönetimi protokolü |
| **Container** | Docker & Docker Compose | Kolay dağıtım |

---

## 🚀 Hızlı Başlangıç

### 📋 Gereksinimler

- **Docker Desktop** (Windows/Mac/Linux)
- **Docker Compose** (Docker ile birlikte gelir)
- **En az 8GB RAM** (AI modeller için)
- **İnternet Bağlantısı** (İlk kurulum için)

### ⚡ Tek Komutla Kurulum

```bash
# Projeyi klonlayın
git clone https://github.com/kullaniciadi/mini-gpt.git
cd mini-gpt

# Projeyi başlatın
docker compose up --build
```

### 🌐 Erişim Noktaları

| Servis | URL | Açıklama |
|--------|-----|----------|
| **Frontend** | http://localhost:3000 | Ana uygulama arayüzü |
| **Backend API** | http://localhost:5000 | REST API servisleri |
| **MongoDB** | localhost:27017 | Veritabanı |
| **Ollama** | http://localhost:11434 | AI model servisi |
| **MCP Server** | http://localhost:8081 | Model yönetimi |

---

## 📖 Kullanım Kılavuzu

### 🆕 Yeni Sohbet Başlatma

1. **Sol panelde** "Yeni Sohbet" butonuna tıklayın
2. **Model seçin** (Llama 3, LLaVA, Mistral, Code Llama)
3. **Mesajınızı yazın** ve Enter'a basın
4. **AI yanıtını bekleyin**

### 🖼️ Görsel Analiz

1. **LLaVA modelini seçin**
2. **Görsel yükleme** butonuna tıklayın (📷)
3. **Görseli seçin** ve yükleyin
4. **AI görseli analiz edecek**

### 📚 Sohbet Geçmişi

- **Sol panelde** tüm sohbetlerinizi görebilirsiniz
- **Sohbet başlıkları** otomatik oluşturulur
- **Çöp kutusu** ikonu ile sohbetleri silin
- **Tıklayarak** eski sohbetleri açın

### ⚙️ Model Yönetimi

#### Yeni Model Ekleme

**Backend'de model tanımlama:**
```csharp
// backend/Services/ModelService.cs
new AvailableModel 
{ 
    Name = "yeni-model", 
    DisplayName = "Yeni Model", 
    Description = "Model açıklaması",
    IsImageModel = false
}
```

**Ollama'ya model indirme:**
```bash
# Container'a bağlan
docker exec -it ollama bash

# Model indir
ollama pull yeni-model

# Mevcut modelleri listele
ollama list
```

---

## 🔌 API Dokümantasyonu

### Chat Endpoints

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `POST` | `/api/chat` | Mesaj gönderme ve AI yanıtı |
| `GET` | `/api/sessions` | Tüm sohbet oturumları |
| `GET` | `/api/sessions/{id}/messages` | Belirli sohbetin mesajları |
| `DELETE` | `/api/sessions/{id}` | Sohbet oturumu silme |

### Model Endpoints

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `GET` | `/api/models` | Mevcut AI modelleri |
| `POST` | `/api/models` | Yeni model ekleme |

### MCP Server Endpoints

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| `POST` | `/tools/run` | MCP tool çalıştırma |
| `POST` | `/resources/fetch` | MCP kaynak getirme |
| `GET` | `/tools` | Mevcut araçları listele |
| `GET` | `/resources` | Mevcut kaynakları listele |

---

## 🔒 Güvenlik

- ✅ **MongoDB Authentication** - Veritabanı güvenliği
- ✅ **CORS Configuration** - Cross-origin güvenliği
- ✅ **Environment Variables** - Hassas bilgi koruması
- ✅ **Input Validation** - Kullanıcı girdisi doğrulama

---

## 📊 Performans

### Sistem Gereksinimleri

| Bileşen | Minimum | Önerilen |
|---------|---------|----------|
| **RAM** | 8GB | 16GB+ |
| **CPU** | 4 çekirdek | 8 çekirdek+ |
| **GPU** | CPU | NVIDIA GPU |
| **Disk** | 10GB | 50GB+ |

### Optimizasyon İpuçları

- **GPU kullanın** - AI modelleri çok daha hızlı çalışır
- **SSD disk** - Model yükleme sürelerini kısaltır
- **Yeterli RAM** - Çoklu model çalıştırma için gerekli

---

## 🐛 Sorun Giderme

### Sık Karşılaşılan Sorunlar

**1. Docker Build Hatası**
```bash
# Container'ları temizle
docker compose down
docker system prune -a
docker compose up --build
```

**2. Model İndirme Hatası**
```bash
# Ollama container'ına bağlan
docker exec -it ollama bash
ollama pull llama3
```

**3. MongoDB Bağlantı Hatası**
```bash
# MongoDB container'ını kontrol et
docker logs mini-gpt-mongodb
```

**4. Port Çakışması**
```yaml
# docker-compose.yml'de portları değiştirin
ports:
  - "3001:3000"  # Frontend
  - "5001:5000"  # Backend
```

---

## 🤝 Katkıda Bulunma

Projeye katkıda bulunmak istiyorsanız:

1. **Fork yapın** - Projeyi kendi hesabınıza kopyalayın
2. **Branch oluşturun** - `git checkout -b feature/yeni-ozellik`
3. **Değişiklik yapın** - Kodunuzu yazın ve test edin
4. **Commit yapın** - `git commit -m 'Yeni özellik eklendi'`
5. **Push yapın** - `git push origin feature/yeni-ozellik`
6. **Pull Request açın** - Değişikliklerinizi gönderin

### Geliştirme Kurulumu

```bash
# Geliştirme ortamı için
git clone https://github.com/kullaniciadi/mini-gpt.git
cd mini-gpt

# Frontend geliştirme
cd frontend
npm install
npm run dev

# Backend geliştirme
cd ../backend
dotnet restore
dotnet run
```

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) altında lisanslanmıştır.

---

## 🙏 Teşekkürler

- **Ollama** - Yerel AI model yönetimi
- **Meta** - Llama 3 modeli
- **Mistral AI** - Mistral modeli
- **Microsoft** - .NET 8 framework
- **MongoDB** - NoSQL veritabanı

---

<div align="center">

**⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!**

[GitHub'da Görüntüle](https://github.com/kullaniciadi/mini-gpt) • [Sorun Bildir](https://github.com/kullaniciadi/mini-gpt/issues) • [Katkıda Bulun](https://github.com/kullaniciadi/mini-gpt/pulls)

</div>
