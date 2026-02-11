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