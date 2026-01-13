#!/bin/bash
# Test REST API endpoints

BASE_URL="${1:-http://localhost:5000}"

echo "Testing REST API at $BASE_URL"
echo "================================"
echo ""

# Health check
echo "1. Health Check"
curl -s "$BASE_URL/health" | jq .
echo ""

# Get all items
echo "2. GET /api/items (List all)"
curl -s "$BASE_URL/api/items" | jq .
echo ""

# Get single item
echo "3. GET /api/items/1 (Get by ID)"
curl -s "$BASE_URL/api/items/1" | jq .
echo ""

# Create new item
echo "4. POST /api/items (Create new)"
curl -s -X POST "$BASE_URL/api/items" \
  -H "Content-Type: application/json" \
  -d '{"name":"New Item","description":"Created via test script"}' | jq .
echo ""

# Update item
echo "5. PUT /api/items/1 (Update)"
curl -s -X PUT "$BASE_URL/api/items/1" \
  -H "Content-Type: application/json" \
  -d '{"name":"Updated Item","description":"Modified via test script"}' | jq .
echo ""

# Get all items again
echo "6. GET /api/items (After changes)"
curl -s "$BASE_URL/api/items" | jq .
echo ""

# Delete item
echo "7. DELETE /api/items/4"
curl -s -X DELETE "$BASE_URL/api/items/4" -w "Status: %{http_code}\n"
echo ""

echo "================================"
echo "All tests completed!"
