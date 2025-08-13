import React, { useState } from 'react'
const API_BASE = import.meta.env.VITE_API_URL ?? 'http://localhost:5000';

export default function App() {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const [image, setImage] = useState(null);

  async function send() {
    if (!input.trim()) return;
    const userMessage = { role: 'user', text: input };
    setMessages(m => [...m, userMessage]);
    setInput('');
    setLoading(true);
    try {
      const res = await fetch(`${API_BASE}/api/ask-with-tools`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ prompt: userMessage.text })
      });

      const data = await res.json();
      const assistantText = data.assistant || data.raw || 'No response';
      setMessages(m => [...m, { role: 'assistant', text: assistantText }]);
    } catch (e) {
      setMessages(m => [...m, { role: 'assistant', text: 'Error: ' + e.message }]);
    } finally {
      setLoading(false);
    }
  }

  async function uploadImage() {
    if (!image) return;
    setLoading(true);
    const form = new FormData();
    form.append('image', image);
    try {
      const res = await fetch(`${API_BASE}/api/upload-image`, { method: 'POST', body: form });
      const data = await res.json();
      setMessages(m => [...m, { role: 'assistant', text: 'Image processed: ' + JSON.stringify(data) }]);
    } catch (e) {
      setMessages(m => [...m, { role: 'assistant', text: 'Upload error: ' + e.message }]);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div style={{ maxWidth: 900, margin: '20px auto', fontFamily: 'Arial, sans-serif' }}>
      <h2>Mini ChatGPT — Local (LLAVA + MCP)</h2>
      <div style={{ border: '1px solid #ddd', padding: 10, minHeight: 300, borderRadius: 8, background: '#fafafa' }}>
        {messages.length === 0 && <div style={{ color: '#666' }}>Merhaba! Sorunu yaz, ya da görsel yükle.</div>}
        {messages.map((m, i) => (
          <div key={i} style={{ margin: '8px 0', textAlign: m.role === 'user' ? 'right' : 'left' }}>
            <div style={{
              display: 'inline-block',
              padding: '8px 12px',
              borderRadius: 12,
              background: m.role === 'user' ? '#cfe9ff' : '#fff',
              border: m.role === 'assistant' ? '1px solid #eee' : 'none',
              maxWidth: '80%'
            }}>
              <pre style={{ margin: 0, whiteSpace: 'pre-wrap' }}>{m.text}</pre>
            </div>
          </div>
        ))}
      </div>

      <div style={{ display: 'flex', marginTop: 10 }}>
        <input value={input} onChange={e => setInput(e.target.value)} style={{ flex: 1, padding: 10, borderRadius: 6, border: '1px solid #ccc' }} onKeyDown={e => { if (e.key === 'Enter') send(); }} />
        <button onClick={send} disabled={loading} style={{ marginLeft: 8, padding: '10px 16px', borderRadius: 6 }}>Gönder</button>
      </div>

      <div style={{ marginTop: 12 }}>
        <input type="file" accept="image/*" onChange={e => setImage(e.target.files[0])} />
        <button onClick={uploadImage} disabled={loading || !image} style={{ marginLeft: 8 }}>Görsel Yükle</button>
      </div>
    </div>
  )
}
