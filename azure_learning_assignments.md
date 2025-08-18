# Azure Services Learning Assignments

## Prerequisites
- Azure Resource Group access
- Visual Studio or VS Code with Azure Functions extension
- Azure CLI or Azure PowerShell (optional but recommended)

## Assignment 1: Basic Azure Functions Setup
**Goal**: Get comfortable with Azure Functions basics and timer triggers

### Tasks:
1. **Create your first Function App**
   - In Azure portal, create a new Function App in your resource group
   - Choose .NET 6+ runtime stack
   - Configure basic settings (consumption plan is fine for learning)

2. **Build a Timer-Triggered Function**
   - Create a new timer-triggered function locally using VS Code/Visual Studio
   - Set it to run every 2 minutes: `0 */2 * * * *`
   - Have it log current timestamp and a custom message
   - Deploy to your Azure Function App

3. **Monitor and Debug**
   - Use Application Insights to monitor your function executions
   - Practice viewing logs in the Azure portal
   - Modify the timer schedule and redeploy

**Expected Output**: A working timer function that logs messages every 2 minutes

---

## Assignment 2: Cosmos DB Foundation
**Goal**: Set up Cosmos DB and learn basic operations

### Tasks:
1. **Create Cosmos DB Account**
   - Create Azure Cosmos DB account (Core SQL API)
   - Create a database called "LearningDB"
   - Create a container called "Orders" with partition key "/customerId"

2. **Build Data Access Functions**
   - Create a new HTTP-triggered function for CRUD operations
   - Install `Microsoft.Azure.Cosmos` NuGet package
   - Implement endpoints for:
     - `POST /orders` - Create new order
     - `GET /orders/{customerId}` - Get orders by customer
     - `PUT /orders/{id}` - Update order status
     - `DELETE /orders/{id}` - Delete order

3. **Sample Data Model**
   ```csharp
   public class Order
   {
       public string id { get; set; } = Guid.NewGuid().ToString();
       public string customerId { get; set; }
       public string productName { get; set; }
       public decimal amount { get; set; }
       public string status { get; set; } = "pending";
       public DateTime createdAt { get; set; } = DateTime.UtcNow;
   }
   ```

**Expected Output**: HTTP API that can create, read, update, and delete orders in Cosmos DB.




Continue development, using DTO's, understand the best pattern when using DTO's.
[Implement order endpoints](https://chatgpt.com/c/689ee0d7-b378-832d-890b-6b1c375d2209)

- [x] Create the interface that interact with the database structure
- [x] Restructure the code into a meaningful folder structure
- [x] Setup a local database to test?
- [x] Add a single endpoint
- [ ] Deploy the database
- [ ] Deploy a function that interacts with the database
- [x] Change into use of DTOs
- [ ] Write a test

---

## Assignment 3: External API Integration
**Goal**: Learn to call external APIs from Azure Functions

### Tasks:
1. **Weather Service Function**
   - Create a timer-triggered function (runs every hour)
   - Call a free weather API (like OpenWeatherMap or WeatherAPI)
   - Store weather data in your Cosmos DB
   - Create a separate container called "WeatherData"

2. **HTTP Client Best Practices**
   - Use `HttpClientFactory` for HTTP calls
   - Implement proper error handling and retry logic
   - Add logging for API calls and responses

3. **Configuration Management**
   - Store API keys in Azure Key Vault or Function App Configuration
   - Use dependency injection for services

**Expected Output**: Function that periodically fetches weather data and stores it in Cosmos DB

---

## Assignment 4: Service Bus Messaging
**Goal**: Understand message queues and asynchronous processing

### Tasks:
1. **Create Service Bus Namespace**
   - Create Azure Service Bus namespace in your resource group
   - Create a queue called "order-processing"
   - Create a topic called "notifications" with subscriptions for "email" and "sms"

2. **Message Producer Function**
   - Modify your order creation function from Assignment 2
   - When an order is created, send a message to the "order-processing" queue
   - Include order details in the message

3. **Message Consumer Function**
   - Create a Service Bus queue-triggered function
   - Process messages from "order-processing" queue
   - Simulate order processing (add delays, update order status)
   - Send completion notification to "notifications" topic

4. **Notification Handlers**
   - Create two functions triggered by Service Bus topic subscriptions
   - One for email notifications (just log the message)
   - One for SMS notifications (just log the message)

**Expected Output**: Complete message-driven order processing workflow

---

## Assignment 5: Cosmos DB Change Feed
**Goal**: Learn database-triggered functions using Change Feed

### Tasks:
1. **Set up Change Feed Function**
   - Create a Cosmos DB-triggered function
   - Monitor changes to your "Orders" container
   - Use Change Feed to detect when orders are modified

2. **Audit Trail System**
   - Create an "OrderAudit" container
   - When an order changes, log the change with:
     - Original order data
     - New order data
     - Timestamp
     - Change type (created, updated)

3. **Business Logic Triggers**
   - If order status changes to "completed", trigger a thank-you message to Service Bus
   - If order amount > $1000, trigger a high-value order notification

**Expected Output**: Automatic audit logging and business rule execution based on database changes

---

## Assignment 6: Advanced Integration Project
**Goal**: Combine all services in a realistic scenario

### Tasks:
1. **E-commerce Order System**
   - HTTP function: Accept new orders
   - Cosmos DB: Store orders and customer data
   - Service Bus: Queue order processing and notifications
   - Change Feed: Audit trail and business rules
   - Timer function: Daily sales reports
   - External API: Validate addresses or process payments (mock)

2. **Monitoring and Observability**
   - Set up comprehensive Application Insights
   - Create custom metrics and alerts
   - Implement structured logging throughout

3. **Error Handling and Resilience**
   - Dead letter queues for failed messages
   - Retry policies for external API calls
   - Circuit breaker patterns

**Expected Output**: Complete, production-ready order processing system

---

## Assignment 7: Security and Performance
**Goal**: Implement security best practices and optimize performance

### Tasks:
1. **Security Hardening**
   - Implement Azure AD authentication for HTTP functions
   - Use Managed Identity for service connections
   - Move all secrets to Azure Key Vault
   - Implement input validation and sanitization

2. **Performance Optimization**
   - Implement connection pooling for Cosmos DB
   - Use async/await patterns properly
   - Optimize Cosmos DB queries with proper indexing
   - Implement caching where appropriate

3. **Cost Optimization**
   - Review and optimize Cosmos DB RU consumption
   - Implement appropriate Function App scaling settings
   - Monitor and analyze costs

**Expected Output**: Secure, performant, and cost-optimized solution

---

## Learning Resources

### Documentation Links:
- [Azure Functions C# developer reference](https://docs.microsoft.com/en-us/azure/azure-functions/functions-dotnet-class-library)
- [Azure Cosmos DB .NET SDK](https://docs.microsoft.com/en-us/azure/cosmos-db/sql-api-sdk-dotnet-standard)
- [Azure Service Bus .NET SDK](https://docs.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dotnet-get-started-with-queues)

### Sample Code Patterns:
- Use dependency injection in Function Apps
- Implement proper async/await patterns
- Follow SOLID principles in your function design
- Use structured logging with ILogger

### Testing Strategy:
- Unit test your business logic separately from Azure-specific code
- Use Azure Functions Core Tools for local testing
- Consider integration tests with Azure services

---

## Completion Checklist
- [ ] Timer-triggered functions working
- [ ] Cosmos DB CRUD operations implemented
- [ ] External API integration successful
- [ ] Service Bus messaging flow complete
- [ ] Change Feed triggers operational
- [ ] End-to-end system integration working
- [ ] Security measures implemented
- [ ] Performance optimizations applied

## Next Steps
After completing these assignments, consider exploring:
- Azure Logic Apps for complex workflows
- Azure Event Grid for event-driven architectures
- Azure API Management for API governance
- Azure Container Instances or App Service for different hosting models