#!/bin/bash
# Run REST API Demo

cd "$(dirname "$0")/../RestApiDemo"
echo "Starting REST API on port 5000..."
dotnet run
