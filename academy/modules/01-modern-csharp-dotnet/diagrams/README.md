# Module 01 Diagrams

These diagrams explain boundaries and behavior that are difficult to communicate
as isolated code. Each diagram includes an accessible description and explicit omissions.

## From untrusted representation to durable invariant

```mermaid
flowchart LR
    A["Untrusted JSON, CSV, or CLI input"] --> B["Size and syntax checks"]
    B --> C["Normalized C# value construction"]
    C --> D["Authenticated tenant authorization"]
    D --> E["Domain operation and lifecycle policy"]
    E --> F["Database constraints and concurrency"]
    F --> G["Observable result"]
    B --> X["Structured validation failure"]
    C --> X
    D --> Y["Non-disclosing authorization failure"]
```

Description: external data crosses progressively stronger trust boundaries.
Language types reduce invalid in-process state, while authorization and database
constraints enforce facts the type cannot know. The diagram omits transport,
identity-provider, and SQL implementation details covered by later modules.

## Managed execution lifecycle

```mermaid
flowchart LR
    S["C# 14 source"] --> C["Roslyn compiler"]
    C --> I["IL and metadata"]
    I --> L["Runtime loading"]
    L --> J["Tiered JIT and profile-guided optimization"]
    J --> N["Native instructions for current process"]
    I --> A["Native AOT publish for a target RID"]
    A --> B["Self-contained native executable"]
```

Description: JIT and Native AOT are alternative execution/deployment paths from
compiled IL/metadata. The diagram omits ReadyToRun, detailed tier transitions,
and platform toolchains to keep the architecture choice visible.

## Bounded invoice-import pipeline

```mermaid
flowchart LR
    P["Async row producer"] -->|"WriteAsync waits when full"| Q["Bounded channel"]
    Q --> W1["Worker 1"]
    Q --> W2["Worker 2"]
    Q --> WN["Worker N"]
    W1 --> D["Constrained dependency"]
    W2 --> D
    WN --> D
    D --> M["Throughput, queue, latency, failure telemetry"]
```

Description: channel capacity bounds buffered items and worker count bounds
dependency concurrency. The diagram intentionally does not imply durability;
process failure can lose unfinished work.

## Failure and cancellation sequence

```mermaid
sequenceDiagram
    participant Caller
    participant Pipeline
    participant Producer
    participant Channel
    participant Worker
    Caller->>Pipeline: RunAsync(rows, handler, options, token)
    Pipeline->>Producer: Start with linked token
    Pipeline->>Worker: Start N supervised workers
    Producer->>Channel: WriteAsync(row)
    Channel->>Worker: Read row
    Worker->>Worker: Handler throws
    Worker->>Pipeline: Fault and cancel linked token
    Pipeline->>Channel: Complete writer
    Pipeline->>Producer: Cancellation interrupts blocked write
    Pipeline->>Pipeline: Observe all started tasks
    Pipeline-->>Caller: Surface worker root failure
```

Description: a worker failure cancels sibling work, unblocks the producer, and is
returned only after all started tasks are observed. The sequence omits retry and
durable recovery because this module's pipeline is intentionally process-local.

## Buffer ownership state

```mermaid
stateDiagram-v2
    [*] --> Rented
    Rented --> OwnedByProducer
    OwnedByProducer --> OwnedByConsumer: Explicit ownership transfer
    OwnedByConsumer --> Cleared: Consumer completes
    Cleared --> Returned: Return to pool
    Returned --> [*]
    OwnedByProducer --> Returned: Producer abandons in finally
```

Description: a pooled buffer has one logical owner and cannot be returned while
a consumer retains a view. Clearing is conditional on data policy. The diagram
omits pool-internal behavior and does not guarantee physical erasure of copies.

## JIT versus Native AOT decision

```mermaid
flowchart TD
    R["Measured startup, density, or JIT restriction?"] -->|"No"| J["Keep JIT baseline"]
    R -->|"Yes"| D["All dependencies pass AOT and trimming analysis?"]
    D -->|"No"| K["Remove incompatible behavior or keep JIT"]
    D -->|"Yes"| P["Publish for actual runtime identifier"]
    P --> T["Run contract, integration, startup, and diagnostic tests"]
    T -->|"Fails requirement"| J
    T -->|"Meets requirement"| C["Canary and retain rollback artifact"]
```

Description: AOT adoption begins with a measurable need and ends with operational
validation. The decision tree omits platform-specific compiler installation and
the complete Native AOT limitation list.
