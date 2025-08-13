# Mini-ChatGPT Full — MCP + LLAVA + Image Upload

Bu paket aşağıdakileri içerir:
- Ollama (llava ve llama3 modelleri)
- MCP server (Python FastMCP via mcp SDK)
- .NET 8 backend (image upload, MCP client via HTTP, calls Ollama)
- React frontend with image upload

### Çalıştırma
1. Docker ve Docker Compose kurulu olmalı.
2. Proje kök dizininde:
   docker compose up --build

### Notlar / Important
- Ollama konteyneri `llava` modelini çekecektir (`ollama pull llava`). Bu dosya büyük olabilir.
- `uploads` adlı Docker volume, backend ve ollama tarafından paylaşılmaktadır. Frontend görsel yüklediğinde backend bu klasöre kaydeder; Ollama konteyneri bu dosyaya erişebilir.
- MCP server bu örnekte FastMCP tabanlıdır ve gerçek MCP SDK'sını kullanır. Backend basit HTTP çağrılarıyla MCP server araçlarını kullanır.
- Performans: Görsel modeller yüksek RAM/VRAM gerektirir. CPU ile yavaş çalışır veya çalışmayabilir.
