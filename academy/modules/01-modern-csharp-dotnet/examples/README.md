# Module 01 Examples

The examples form one progression rather than three unrelated samples:

1. [Anti-pattern](anti-pattern/README.md): mutable ownership and unbounded fan-out.
2. [Improved](improved/README.md): validated values and immutable snapshots.
3. [Production reference](production-reference/README.md): bounded concurrency,
   cancellation, failure observation, and deterministic shutdown.

`ModernDotNet.Examples` contains the teaching implementations and
`ModernDotNet.Examples.Tests` provides executable evidence. The projects are part
of the repository solution so the ordinary Release build and test gates include them.

Run only this example suite with:

```bash
dotnet test \
  academy/modules/01-modern-csharp-dotnet/examples/ModernDotNet.Examples.Tests/ModernDotNet.Examples.Tests.csproj \
  --configuration Release
```

The anti-pattern namespace compiles intentionally; its tests prove the unwanted
behavior rather than break the build. Never copy an anti-pattern into the reference
application.
