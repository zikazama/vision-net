#!/bin/bash
# Run WebSocket Demo

cd "$(dirname "$0")/../WebSocketDemo"
echo "Starting WebSocket Server on port 5001..."
dotnet run
