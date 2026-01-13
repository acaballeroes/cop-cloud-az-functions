# Use the official Microsoft .NET SDK image
FROM mcr.microsoft.com/devcontainers/dotnet:8.0


ENV NODE_EXTRA_CA_CERTS=/etc/ssl/certs/ca-certificates.crt
# Copy corporate CA certificates (for environments with SSL inspection)
COPY certs/ /usr/local/share/ca-certificates/
# RUN update-ca-certificates 2>/dev/null || true
RUN update-ca-certificates