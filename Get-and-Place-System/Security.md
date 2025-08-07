# Security Policy

## Reporting Security Vulnerabilities

If you discover a security vulnerability in the Ollama AI Unity package, please report it to us privately.

**Please do not report security vulnerabilities through public GitHub issues.**

Instead, please send an email to ["https://security@Mysticals.com"] with:

- A description of the vulnerability
- Steps to reproduce the issue
- Potential impact assessment
- Any suggested fixes (if available)

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 1.0.x   | :white_check_mark: |

## Security Considerations

### Local Network Communication

### This package communicates with a local Ollama instance. Ensure your Ollama server

- Is properly secured and not exposed to external networks
- Uses appropriate authentication if required
- Is kept up to date with security patches

### Asset Management

- Only register trusted assets with the AI system
- Validate asset paths and prevent directory traversal
- Implement proper access controls for asset registration

### Prompt Injection

- Be aware that user prompts are sent to the AI model
- Implement input validation as needed for your use case
- Consider sanitizing prompts in production environments

For questions about security, contact: ["https://security@Mysticals.com"]
