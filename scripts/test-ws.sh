#!/bin/bash
# Test WebSocket connection

WS_URL="${1:-ws://localhost:5001/ws}"

echo "Testing WebSocket at $WS_URL"
echo "================================"
echo ""
echo "Commands available:"
echo "  /help  - Show help"
echo "  /list  - List connected clients"
echo "  /echo <text> - Echo message"
echo "  /time  - Show server time"
echo "  <any text> - Broadcast to all clients"
echo ""
echo "Press Ctrl+C to exit"
echo "================================"
echo ""

# Check if websocat is installed
if ! command -v websocat &> /dev/null; then
    echo "websocat not found. Install with:"
    echo "  sudo apt-get install -y websocat"
    echo ""
    echo "Or use wscat (Node.js):"
    echo "  npm install -g wscat"
    echo "  wscat -c $WS_URL"
    exit 1
fi

websocat "$WS_URL"
