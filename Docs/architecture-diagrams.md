# DCA Bot Background Service - Architecture Overview

## System Architecture

```mermaid
graph TB
    subgraph "ASP.NET Core Application"
        API[Web API Controllers]
        BG[DcaBotSchedulerService<br/>Background Service]
        EXEC[DcaBotExecutor<br/>Business Logic]
        DB_CTX[AppDb<br/>EF Core DbContext]
    end
    
    subgraph "External Services"
        EXCHANGE[Exchange API<br/>Bitkub/Binance]
    end
    
    subgraph "Database"
        USERS[(Users)]
        BOTS[(Bots)]
        WALLETS[(Wallets)]
        HISTORY[(Execution History)]
    end
    
    API -->|CRUD Operations| DB_CTX
    BG -->|Every 1 minute| EXEC
    EXEC -->|Query Bots| DB_CTX
    EXEC -->|Update Wallets| DB_CTX
    EXEC -->|Record Execution| DB_CTX
    EXEC -.->|Get Price/Trade| EXCHANGE
    
    DB_CTX --> USERS
    DB_CTX --> BOTS
    DB_CTX --> WALLETS
    DB_CTX --> HISTORY
    
    style BG fill:#e1f5ff
    style EXEC fill:#fff9e1
    style DB_CTX fill:#f0f0f0
```

## Service Lifecycle

```mermaid
sequenceDiagram
    participant App as Application
    participant Scheduler as DcaBotSchedulerService
    participant Scope as Service Scope
    participant Executor as DcaBotExecutor
    participant DB as Database
    
    App->>Scheduler: Start Application
    activate Scheduler
    Scheduler->>Scheduler: Wait 5 seconds (initialization)
    
    loop Every 1 Minute
        Scheduler->>Scheduler: Get Current Time (HH:mm)
        Scheduler->>Scope: Create Service Scope
        activate Scope
        Scope->>Executor: Get DcaBotExecutor
        activate Executor
        
        Executor->>DB: Query Active Bots<br/>WHERE time = currentTime<br/>AND not executed today
        DB-->>Executor: List of Bots
        
        loop For Each Bot
            Executor->>DB: Load Bot Wallets
            DB-->>Executor: THB & Crypto Wallets
            
            alt Sufficient Balance
                Executor->>Executor: Execute Trading Logic
                Executor->>DB: Update Wallets
                Executor->>DB: Set LastExecutedAt
                Executor->>DB: Save Execution History
            else Insufficient Balance
                Executor->>Executor: Log Warning & Skip
            end
        end
        
        deactivate Executor
        Scope->>Scope: Dispose Scope
        deactivate Scope
        
        Scheduler->>Scheduler: Wait 1 Minute
    end
    
    App->>Scheduler: Stop Application
    Scheduler->>Scheduler: Graceful Shutdown
    deactivate Scheduler
```

## Execution Flow

```mermaid
flowchart TD
    START([Scheduler Timer Triggers]) --> GET_TIME[Get Current Time<br/>e.g., 09:00]
    GET_TIME --> CREATE_SCOPE[Create Service Scope]
    CREATE_SCOPE --> QUERY[Query Database:<br/>Active Bots with<br/>time = 09:00]
    
    QUERY --> CHECK_BOTS{Bots Found?}
    CHECK_BOTS -->|No| LOG_NONE[Log: No Bots] --> WAIT
    CHECK_BOTS -->|Yes| CHECK_EXEC{Already Executed<br/>Today?}
    
    CHECK_EXEC -->|Yes| SKIP[Skip Bot] --> NEXT_BOT
    CHECK_EXEC -->|No| LOAD_WALLETS[Load Bot Wallets]
    
    LOAD_WALLETS --> CHECK_BALANCE{Sufficient<br/>THB Balance?}
    CHECK_BALANCE -->|No| LOG_WARN[Log Warning] --> NEXT_BOT
    CHECK_BALANCE -->|Yes| EXECUTE[Execute DCA Trade]
    
    EXECUTE --> UPDATE_WALLETS[Update Wallet Balances]
    UPDATE_WALLETS --> MARK_EXEC[Set LastExecutedAt]
    MARK_EXEC --> SAVE_HISTORY[Save Execution History]
    SAVE_HISTORY --> LOG_SUCCESS[Log Success]
    LOG_SUCCESS --> NEXT_BOT{More Bots?}
    
    NEXT_BOT -->|Yes| CHECK_EXEC
    NEXT_BOT -->|No| DISPOSE[Dispose Scope]
    DISPOSE --> WAIT[Wait 1 Minute]
    WAIT --> START
    
    style EXECUTE fill:#90EE90
    style LOG_WARN fill:#FFD700
    style SKIP fill:#FFA500
```

## Service Scoping Pattern

```mermaid
graph LR
    subgraph "Singleton Scope"
        SCHEDULER[DcaBotSchedulerService<br/>Lifetime: Application]
    end
    
    subgraph "Scoped - Iteration 1"
        SCOPE1[Service Scope 1]
        EXEC1[DcaBotExecutor]
        DB1[AppDb Context]
        
        SCOPE1 --> EXEC1
        SCOPE1 --> DB1
        EXEC1 --> DB1
    end
    
    subgraph "Scoped - Iteration 2"
        SCOPE2[Service Scope 2]
        EXEC2[DcaBotExecutor]
        DB2[AppDb Context]
        
        SCOPE2 --> EXEC2
        SCOPE2 --> DB2
        EXEC2 --> DB2
    end
    
    SCHEDULER -->|Creates| SCOPE1
    SCHEDULER -->|Creates| SCOPE2
    
    SCOPE1 -.->|Disposed After Use| X1[X]
    SCOPE2 -.->|Disposed After Use| X2[X]
    
    style SCHEDULER fill:#e1f5ff
    style SCOPE1 fill:#fff9e1
    style SCOPE2 fill:#fff9e1
    style X1 fill:#ff6b6b
    style X2 fill:#ff6b6b
```

**Why Scoping Matters:**
- Background services are **Singletons** (live for entire application lifetime)
- EF Core DbContext should be **Scoped** (short-lived, per operation)
- Creating a scope ensures proper DbContext lifecycle management
- Each iteration gets a fresh DbContext, preventing stale data issues

## Time-Based Execution

```mermaid
gantt
    title Daily Bot Execution Timeline
    dateFormat HH:mm
    axisFormat %H:%M
    
    section Bot A (09:00)
    Check 08:59 : 08:59, 1m
    Execute 09:00 : crit, 09:00, 1m
    Skip 09:01 : 09:01, 1m
    Skip 09:02 : 09:02, 1m
    
    section Bot B (12:00)
    Check 11:59 : 11:59, 1m
    Execute 12:00 : crit, 12:00, 1m
    Skip 12:01 : 12:01, 1m
    
    section Bot C (15:30)
    Check 15:29 : 15:29, 1m
    Execute 15:30 : crit, 15:30, 1m
    Skip 15:31 : 15:31, 1m
```

## Data Model Relationships

```mermaid
erDiagram
    User ||--o{ Bot : owns
    User ||--o{ Wallet : has
    Bot ||--o{ Wallet : has
    Bot ||--o{ BotExecution : records
    
    User {
        Guid UserId PK
        string Name
    }
    
    Bot {
        Guid BotId PK
        string Name
        string Symbol
        string Time
        BotStatus Status
        DateTime LastExecutedAt
        Guid OwnerId FK
    }
    
    Wallet {
        Guid Id PK
        string Currency
        decimal Amount
        decimal AvailableAmount
        Guid UserId FK
        Guid BotId FK
    }
    
    BotExecution {
        Guid Id PK
        Guid BotId FK
        DateTime ExecutedAt
        bool Success
        string ErrorMessage
        decimal PurchaseAmount
        decimal CryptoAmount
        decimal Price
    }
```

## Deployment Scenarios

### Single Instance (Simple)
```mermaid
graph LR
    CLIENT[API Clients] --> APP[ASP.NET Core App<br/>+ Background Service]
    APP --> DB[(PostgreSQL)]
    APP --> EXCHANGE[Exchange API]
    
    style APP fill:#90EE90
```

**Pros:** Simple, no coordination needed  
**Cons:** Single point of failure

### Multiple Instances (High Availability)
```mermaid
graph LR
    CLIENT[API Clients] --> LB[Load Balancer]
    LB --> APP1[App Instance 1<br/>+ Scheduler]
    LB --> APP2[App Instance 2<br/>+ Scheduler]
    
    APP1 --> LOCK[Distributed Lock<br/>Redis/SQL]
    APP2 --> LOCK
    
    LOCK --> DB[(PostgreSQL)]
    APP1 --> EXCHANGE[Exchange API]
    APP2 --> EXCHANGE
    
    style APP1 fill:#90EE90
    style APP2 fill:#90EE90
    style LOCK fill:#FFD700
```

**Pros:** High availability, load distribution  
**Cons:** Needs distributed locking to prevent duplicate executions

## Summary

This architecture provides:

✅ **Separation of Concerns**: API controllers separate from background processing  
✅ **Proper Resource Management**: Service scoping for DbContext  
✅ **Reliability**: Error handling prevents cascade failures  
✅ **Scalability**: Can be extended with distributed locking  
✅ **Maintainability**: Clear, testable components
