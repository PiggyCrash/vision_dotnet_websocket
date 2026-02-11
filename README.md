# C# WebSocket Deployment on Linux (WSL/Ubuntu)

This project demonstrates a simple yet robust WebSocket server and client implementation using .NET.

## Projects
- **Server**: ASP.NET Core Minimal API handling WebSocket connections at `/ws`.
- **Client**: Console application for interacting with the server.

## Data Process Flow

**Overall Flow:**
Client ➔ TCP Handshake ➔ HTTP Upgrade Request ➔ Server ➔ 101 Switching Protocols ➔ WebSocket Established ➔ Data Exchange

The connection involves two distinct handshakes before data can be exchanged:

```mermaid
sequenceDiagram
    participant Client
    participant Server
    
    Note over Client,Server: Phase 1: TCP Handshake (Layer 4)
    Client->>Server: SYN
    Server->>Client: SYN/ACK
    Client->>Server: ACK
    
    Note over Client,Server: Phase 2: WebSocket Handshake (Layer 7)
    Client->>Server: GET /ws (Upgrade: websocket)
    Server->>Client: 101 Switching Protocols
    
    Note over Client,Server: Phase 3: Bi-directional Data Loop
    loop Every Message
        Client->>Server: Send Data (Text/Binary)
        Server->>Client: Send Echo (Text/Binary)
    end
```

## Production Configuration
Add the following to your Nginx site configuration (`/etc/nginx/sites-available/default`):

```nginx
server {
    listen 80;
    server_name example.com;

    location /ws {
        proxy_pass http://localhost:5000/ws;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "Upgrade";
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        
        # Timeout settings for long-lived connections
        proxy_read_timeout 86400s;
        proxy_send_timeout 86400s;
    }
}
```

## Running the Application

### 
In WSL:
```bash
# 1. Start the Server
cd Server
dotnet run

# 2. (In another WSL terminal) Start the Client
cd Client
dotnet run
```
