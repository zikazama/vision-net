#!/bin/bash
# Build and publish both projects for production

SCRIPT_DIR="$(dirname "$0")"
ROOT_DIR="$SCRIPT_DIR/.."

echo "Publishing REST API Demo..."
cd "$ROOT_DIR/RestApiDemo"
dotnet publish -c Release -o ./publish
echo "Published to RestApiDemo/publish/"
echo ""

echo "Publishing WebSocket Demo..."
cd "$ROOT_DIR/WebSocketDemo"
dotnet publish -c Release -o ./publish
echo "Published to WebSocketDemo/publish/"
echo ""

echo "================================"
echo "Build complete!"
echo ""
echo "Run published apps:"
echo "  ./RestApiDemo/publish/RestApiDemo"
echo "  ./WebSocketDemo/publish/WebSocketDemo"
