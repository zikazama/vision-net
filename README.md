# C# REST API & WebSocket Demo

Simple REST API and WebSocket applications using C# (.NET 8) for Linux deployment.

## Project Structure

```
.
├── RestApiDemo/          # REST API application (port 5000)
├── WebSocketDemo/        # WebSocket application (port 5001)
├── scripts/              # Helper scripts
│   ├── run-rest.sh       # Run REST API
│   ├── run-ws.sh         # Run WebSocket server
│   ├── test-rest.sh      # Test REST endpoints
│   ├── test-ws.sh        # Test WebSocket connection
│   └── publish.sh        # Build for production
└── README.md
```

## Prerequisites

### WSL2 + Ubuntu (Windows)

```powershell
# PowerShell (Admin)
wsl --install
wsl --set-default-version 2
```

### Install .NET SDK 8.0 (Ubuntu/WSL)

```bash
sudo apt-get update && sudo apt-get upgrade -y
sudo apt-get install -y dotnet-sdk-8.0
dotnet --version
```

### Install testing tools

```bash
sudo apt-get install -y curl jq websocat
```

## Quick Start

### 1. Run REST API

```bash
cd RestApiDemo
dotnet run
```

Server starts at `http://localhost:5000`

### 2. Run WebSocket Server

```bash
cd WebSocketDemo
dotnet run
```

Server starts at `ws://localhost:5001/ws`

## REST API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Health check |
| GET | `/api/items` | List all items |
| GET | `/api/items/{id}` | Get item by ID |
| POST | `/api/items` | Create new item |
| PUT | `/api/items/{id}` | Update item |
| DELETE | `/api/items/{id}` | Delete item |

### Test REST API

```bash
# Health check
curl http://localhost:5000/health

# Get all items
curl http://localhost:5000/api/items

# Get single item
curl http://localhost:5000/api/items/1

# Create item
curl -X POST http://localhost:5000/api/items \
  -H "Content-Type: application/json" \
  -d '{"name":"Test","description":"Test item"}'

# Update item
curl -X PUT http://localhost:5000/api/items/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"Updated","description":"Updated item"}'

# Delete item
curl -X DELETE http://localhost:5000/api/items/1
```

Or use the test script:
```bash
./scripts/test-rest.sh
```

## WebSocket Usage

### Connect with websocat

```bash
websocat ws://localhost:5001/ws
```

### Available Commands

| Command | Description |
|---------|-------------|
| `/help` | Show available commands |
| `/list` | List connected clients |
| `/echo <text>` | Echo message back |
| `/time` | Show server time |
| `<any text>` | Broadcast to all clients |

### Test WebSocket

```bash
./scripts/test-ws.sh
```

## Development Mode (Hot Reload)

```bash
# REST API with hot reload
cd RestApiDemo
dotnet watch run

# WebSocket with hot reload
cd WebSocketDemo
dotnet watch run
```

## Production Build

```bash
# Build both projects
./scripts/publish.sh

# Run published binaries
./RestApiDemo/publish/RestApiDemo
./WebSocketDemo/publish/WebSocketDemo
```

## Access from Windows Browser

Both servers bind to `0.0.0.0`, accessible from Windows at:
- REST API: `http://localhost:5000`
- WebSocket: `ws://localhost:5001/ws`

If localhost doesn't work, find WSL IP:
```bash
ip addr show eth0 | grep inet
# Use: http://172.x.x.x:5000
```

## Using Helper Scripts

```bash
# Make scripts executable
chmod +x scripts/*.sh

# Run REST API
./scripts/run-rest.sh

# Run WebSocket server
./scripts/run-ws.sh

# Test REST API
./scripts/test-rest.sh

# Test WebSocket
./scripts/test-ws.sh

# Build for production
./scripts/publish.sh
```
# vision-net
