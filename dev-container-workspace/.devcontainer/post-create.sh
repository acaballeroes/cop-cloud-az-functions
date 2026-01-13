#!/bin/bash

# Post-create script to set up the development environment

echo "Setting up Azure Functions development environment..."

# Verify Azure CLI installation
echo "Azure CLI version:"
az --version

# Verify Azure Functions Core Tools installation
echo "Azure Functions Core Tools version:"
func --version

# Verify Node.js installation
echo "Node.js version:"
node --version

# Install additional npm packages if needed
# npm install -g @azure/storage-blob @azure/storage-queue

# Login information
echo ""
echo "========================================="
echo "Development environment is ready!"
echo "========================================="
echo ""
echo "Quick start commands:"
echo "  - Create new function: func new"
echo "  - Start function locally: func start"
echo "  - Login to Azure: az login"
echo "  - Deploy to Azure: func azure functionapp publish <app-name>"
echo ""
echo "Azurite is running on:"
echo "  - Blob Service: http://localhost:10000"
echo "  - Queue Service: http://localhost:10001"
echo "  - Table Service: http://localhost:10002"
echo ""
echo "Connection String for local development:"
echo "  UseDevelopmentStorage=true"
echo "========================================="