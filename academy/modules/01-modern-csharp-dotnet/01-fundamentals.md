# Fundamentals and Domain Modeling

## Start with meaning, not syntax

A type is an architectural boundary in miniature. It can communicate what a
value means, which states are valid, who may mutate it, and what equality means.
If those decisions are absent from the type system, they move into conventions,
comments, repeated validation, and production incidents.

Consider an invoice import record containing tenant ID, invoice number,
currency, amount, and due date. Five primitive values are easy to deserialize,
but their successful deserialization proves almost nothing:

- a `Guid` may be empty or belong to the wrong tenant;
- a `string` may be blank, incorrectly normalized, or represent an unsupported currency;
- a `decimal` may be zero, negative, or use an invalid scale;
- two dates may be individually valid while violating their relationship;
- the same invoice number may be valid for one tenant and a duplicate for another.

The correct boundary is staged:

```text
untrusted representation -> syntactic validation -> semantic value construction
-> authorization and tenant checks -> domain operation -> persistence constraint
```

No single C# feature replaces all stages. The type system reduces the number of
invalid states representable inside the trusted core; authorization and database
constraints still protect facts that a process-local value cannot know.

## Required and optional state

Nullable reference types annotate developer intent and enable compiler flow
analysis. They do not create a new runtime type or add runtime null checks.
`string` and `string?` are both `System.String` at runtime. Treating nullable
warnings as proof that null cannot occur across reflection, deserialization,
database, interop, or older-code boundaries is therefore unsafe.

Use four questions for every member:

1. Is absence meaningful in the domain?
2. Can the value be absent only during construction?
3. Does the boundary enforce the annotation at runtime?
4. What happens when old or external code violates the annotation?

```csharp
public sealed record ImportRow(
    string InvoiceNumber,
    string? PurchaseOrderReference);
```

This record communicates that a purchase-order reference may be absent. It does
not prove that `InvoiceNumber` is non-null after an untrusted serializer creates
the object. Validate at the boundary and construct trusted domain values.

The null-forgiving operator (`!`) suppresses compiler analysis; it does not
validate anything. Its responsible uses are narrow: a framework lifecycle the
compiler cannot model, a test deliberately constructing invalid state, or a
boundary already protected by a check the analyzer cannot understand. Every use
should answer, “What runtime fact makes this safe?”

## Required members and construction

`required` asks callers using object initialization to set a member. It improves
construction ergonomics but does not enforce a business invariant:

```csharp
public sealed class ImportOptions
{
    public required string SourceName { get; init; }
}
```

A caller can still assign an empty string, reflection can bypass ordinary
construction, and versioning a public type with a new required member can break
source compatibility. Use `required` for construction contracts; use validation
and domain types for semantic contracts.

Constructors are appropriate when an object cannot sensibly exist without its
dependencies or invariant state. Factories are useful when creation can fail,
requires normalization, chooses a subtype, or should return a result rather than
throw for expected invalid input.

## Class, record, struct, or record struct

Choose a type kind from semantics first and representation second.

| Type kind | Default equality | Allocation/location tendency | Good fit | Primary risk |
| --- | --- | --- | --- | --- |
| `class` | Reference identity | Object normally on managed heap | Stateful entities, services, polymorphic behavior | Accidental mutation and identity confusion |
| `record class` | Value-based across declared components | Object normally on managed heap | Immutable messages and snapshots | Expensive/deep equality or misleading `with` copies |
| `struct` | Value semantics with generated/default equality unless customized | Inline or stack/field/array storage depending on use | Small values with clear copy semantics | Defensive copies, boxing, large-copy cost |
| `readonly record struct` | Value-based | Inline value representation | Small domain values and identifiers | Default value may still be invalid |

“Structs live on the stack and classes live on the heap” is an interview red flag.
A struct can be embedded in a heap object, stored in an array, boxed, captured,
or promoted by compiler/runtime behavior. The architecture question is whether
copy semantics and value equality match the concept; allocation evidence comes
afterward.

An invoice identifier is a reasonable readonly record struct when it is small,
frequently compared, and should not be confused with other GUIDs:

```csharp
public readonly record struct InvoiceId(Guid Value)
{
    public static InvoiceId Create() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString("D");
}
```

The default `InvoiceId` still contains `Guid.Empty`. If empty is forbidden, a
factory or explicit constructor validation is required at trust boundaries.
Avoid claiming the wrapper makes invalid state impossible when the CLR can
always produce the zero-initialized default of a struct.

An invoice is an entity: continuity of identity matters while its state changes.
A class with controlled behavior is usually clearer than a record whose
value-based equality suggests two separately tracked invoices are interchangeable.

## Immutability is a boundary decision

Immutability improves local reasoning, safe sharing, and reliable equality. It
also creates copies, may complicate serializers/ORMs, and does not make referenced
objects immutable automatically.

```csharp
public sealed record ImportBatch(IReadOnlyList<ImportRow> Rows);
```

`IReadOnlyList<T>` exposes no mutation methods, but a caller may still retain and
mutate the underlying `List<T>`. The record is shallowly immutable. At a trust
boundary, copy to an array, immutable collection, or another owned representation
when snapshot semantics are required.

The decision is about ownership:

- If the producer retains mutation rights, the consumer needs a snapshot or an
  explicit observation contract.
- If ownership transfers, document that the producer must stop using the buffer.
- If data is shared, choose immutable data or synchronization.
- If allocation cost matters, measure copying and consider pooling only with an
  explicit lifetime protocol.

## Equality is part of the model

Records synthesize equality, but the generated behavior is only correct when
every component's equality matches the domain. Arrays compare by reference, not
by sequence content. Culture-sensitive strings, floating-point values, and
collections can all surprise a naïve value-object design.

For money, amount plus currency determines equality; `decimal` is a useful base
representation for many accounting cases, but precision, rounding, scale,
currency rules, and database representation still need an explicit contract.
Generic math does not remove those domain decisions.

For tenant-scoped invoice numbers, invoice number alone is not globally unique.
The conceptual key is `(TenantId, InvoiceNumber)`, and the database must enforce
the same boundary. A value object can make the scope visible but cannot discover
a concurrent duplicate without shared state.

## Pattern matching and closed decisions

Pattern matching can make state-dependent behavior explicit:

```csharp
public static bool CanCancel(InvoiceStatus status) => status switch
{
    InvoiceStatus.Draft or
    InvoiceStatus.Submitted or
    InvoiceStatus.Approved => true,
    InvoiceStatus.Paid or
    InvoiceStatus.Cancelled => false,
    _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
};
```

The final arm protects against future enum values, corrupted data, or unsafe
casts. A switch expression is useful when the set is deliberately closed and the
decision belongs near the caller. If every new subtype or state requires edits
across many switches, the model may be missing cohesive behavior or a policy
boundary. Replacing every switch with polymorphism is equally mechanical; choose
the representation that keeps the decision discoverable and change-safe.

Property and relational patterns are valuable for validation and routing, but
complex nested patterns can become a compressed rules engine. Extract named
predicates or policies when readers must mentally simulate precedence.

## Collection expressions and collection choice

Collection expressions improve syntax:

```csharp
string[] terminalStatuses = ["Paid", "Cancelled"];
```

They do not select the correct data structure. Choose based on operations,
ownership, mutation, ordering, equality, volume, and construction frequency:

- array for fixed-size, contiguous data and low overhead;
- `List<T>` for ordered, mutable growth and indexed access;
- `HashSet<T>` for uniqueness and membership under a suitable comparer;
- `Dictionary<TKey,TValue>` for keyed lookup;
- immutable collections for persistent snapshots with controlled updates;
- frozen collections for build-once/read-many lookup after measuring construction
  and lookup trade-offs;
- concurrent collections when multiple threads truly share mutable state;
- channels for asynchronous ownership transfer and backpressure, not random access.

Returning `IEnumerable<T>` can hide repeated database queries, deferred failures,
or multiple enumeration. Public contracts should make material execution and
ownership semantics visible.

## C# 14 features as decisions

C# 14 adds extension members, null-conditional assignment, first-class span
conversions, `field`-backed properties, more partial members, modifiers on simple
lambda parameters, unbound generic `nameof`, user-defined compound assignment,
and file-based app directives. The complete list belongs in the official release
notes; the academy evaluates adoption.

### Null-conditional assignment

```csharp
diagnostics?.LastInvoiceNumber = parsedInvoiceNumber;
```

The right side is not evaluated when the receiver is null. This is concise for
optional instrumentation or UI state. It is risky when silently skipping a
required operation would hide a defect. Concision does not decide whether absence
is legitimate.

### Field-backed properties

The contextual `field` keyword can add validation without declaring a separate
backing field:

```csharp
public string SourceName
{
    get;
    init => field = string.IsNullOrWhiteSpace(value)
        ? throw new ArgumentException("Source name is required.", nameof(value))
        : value.Trim();
}
```

This is suitable for local construction invariants. It does not replace a domain
type when normalization, failure reporting, serialization, or reuse needs a
named policy. Teams must also consider analyzer, IDE, generator, and build-server
support before broad adoption.

### Extension members

Extension members can group operations and properties around a receiver without
modifying its source. They are useful for cohesive adapters and domain-specific
operations over external types. They can also create a hidden global surface,
ambiguous resolution, or the illusion that a foreign type owns business behavior.
Prefer discoverable modules, narrow namespaces, and behavior near the data it
truly owns.

### First-class span conversions

C# 14 makes spans compose more naturally with arrays, overload resolution, and
generic inference. The semantic rule remains unchanged: spans are temporary
views with strict lifetime constraints. Easier syntax is not permission to add
span-based overloads everywhere.

## Source generators and partial members

Source generators can move repetitive metadata and validation into compilation,
support trimming/AOT scenarios, and make generated artifacts inspectable. They
also increase build-system complexity, diagnostic design obligations, IDE load,
and compatibility surface.

An incremental generator should transform stable inputs into deterministic
outputs and avoid retaining mutable compiler objects. Generated code requires
tests just like handwritten code. If a small explicit implementation is clear
and rarely changes, generation is unnecessary.

Partial constructors and events can improve generator/user collaboration in C#
14, but the ownership contract must be obvious: which declaration defines the
surface, which implements it, and how diagnostics appear when one side is missing.

## Fundamentals review checklist

Before approving a model, ask:

- Does the type express identity, equality, ownership, and optionality honestly?
- Can a default value violate an invariant?
- Are compiler annotations being mistaken for runtime validation?
- Is immutability deep enough for the boundary?
- Are collection execution and mutation semantics visible?
- Does a new language feature reduce risk or merely reduce characters?
- Is a domain rule duplicated across construction, API, persistence, and database?
- What executable evidence would reveal that the model is wrong?

Continue with [runtime and execution internals](02-internals.md).
