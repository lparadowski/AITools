# AI Tools - Conversational Customer Management System

A demonstration project showcasing AI-powered natural language customer management using Claude AI with tool use capabilities. See the [companion UI application](https://github.com/lparadowski/ai-tools-ui) for the frontend interface.

## Overview

AI Tools is a .NET 9 Web API that enables conversational customer CRUD operations through natural language. Users can create, read, update, and delete customers by simply talking to Claude AI, which intelligently uses custom tools to perform database operations.

## Features

- **Natural Language Interface** - Interact with customer data using conversational prompts
- **AI-Powered Intent Detection** - Claude AI understands user intent and routes to appropriate tools
- **CRUD Operations via AI Tools** - Four custom tools (FindCustomer, CreateCustomer, UpdateCustomer, DeleteCustomer)
- **Fuzzy Name Matching** - Levenshtein distance algorithm suggests similar customer names
- **Conversation State Management** - Multi-turn conversations with caching for efficiency
- **Cost Tracking** - Real-time token usage and cost calculation per conversation
- **Prompt Caching** - Reduces API costs by caching system prompts and conversation history
- **Multiple AI Models** - Support for Claude 3.5 Haiku and Claude Sonnet 4.5

## Architecture

The project follows Clean Architecture principles

## Getting Started

### Prerequisites

- .NET 9 SDK
- MongoDB instance (local or Atlas)
- Anthropic API key

### Configuration

Configure using `appsettings.json` or user secrets:

```bash
dotnet user-secrets init --project src/API
```

**Required Settings:**

```json
{
  "AnthropicApiKey": "your-anthropic-api-key",
  "InfrastructureSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "AIToolsDB"
  }
}
```

### Running the Application

```bash
cd src/API
dotnet run
```

Navigate to `https://localhost:<port>/swagger` to access the API documentation.

## Usage Examples

### Example 1: Creating a Customer

**Request:**
```http
POST /api/v1/conversations
Content-Type: application/json

{
  "message": "Create a new customer named John Smith with email john@example.com and phone 555-1234",
  "aiModel": 0
}
```

The AI will asks for confirmation and perform the operation upon receiving it.

### Example 2: Finding a Customer with Fuzzy Matching

**Request:**
```json
{
  "message": "Find customer Jon Smyth",
  "aiModel": 0,
  "conversationId": "c3d4e5f6-1234-5678-90ab-cdef12345678"
}
```

**Response (if not exact match):**
```json
{
  "text": "I couldn't find a customer named 'Jon Smyth'. Did you mean: 'John Smith', 'John Smythe'?\n\n💰 Total conversation cost: $0.000456",
  "conversationId": "c3d4e5f6-1234-5678-90ab-cdef12345678",
  "intentType": 0,
  "timestamp": "2025-10-13T10:31:00Z"
}
```

### Example 3: Multi-Turn Conversation

**Turn 1 - Find:**
```json
{
  "message": "Find John Smith",
  "aiModel": 0
}
```

**Turn 2 - Update (using same conversationId):**
```json
{
  "conversationId": "c3d4e5f6-1234-5678-90ab-cdef12345678",
  "message": "Update his phone number to 555-9999",
  "aiModel": 0
}
```

## How It Works

### 1. Tool Registration
Claude AI is configured with four custom tools that map to customer operations:
- `FindCustomer` - Searches by full name with fuzzy matching
- `CreateCustomer` - Inserts new customer records
- `UpdateCustomer` - Modifies existing customer data
- `DeleteCustomer` - Removes customers from the database

### 2. Intent Detection
Claude analyzes natural language input and determines:
- Which tool to call
- What parameters to extract
- Whether it needs clarification

### 3. Tool Execution
The AI service:
1. Receives user message
2. Calls appropriate tool(s)
3. Processes tool results
4. Determines if action is final (CRUD) or intermediate (search)
5. Returns response with intent type and customer ID

### 4. Conversation Management
- Conversations cached in-memory (Redis-ready)
- Ephemeral prompt caching reduces costs for long conversations
- Automatic cost tracking per conversation

## Technology Stack

- **.NET 9** - Modern web API framework
- **Anthropic Claude API** - AI-powered conversational interface
- **MongoDB** - Document database for customer storage
- **xUnit + NSubstitute + FluentAssertions** - Testing stack
- **Clean Architecture** - Maintainable, testable code structure

## Companion UI Application

A modern Angular 20 web interface is available at [ai-tools-ui](https://github.com/lparadowski/ai-tools-ui), providing:
- Conversational chat interface with Claude AI
- Customer browsing and management
- Real-time AI interaction with message bubbles
- Model selection (Claude 3.5 Haiku / Sonnet 4.5)
- Responsive Material Design UI

## Testing

Run the test suite:

```bash
dotnet test
```

## Future Enhancements

- [ ] Redis cache implementation
- [ ] Handling several customers with a similar name
- [ ] Handling different AI Providers
- [ ] Audit logging

## License

MIT License

## Author

Leo Paradowski

## Note

This is a portfolio demonstration project showcasing:
- Clean Architecture implementation
- AI tool integration patterns
- Test-driven development
- Modern .NET practices
- Production-ready API design

Part of this README was generated with AI.

Always review AI-generated operations before using in production environments.
