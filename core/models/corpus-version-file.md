# CorpusVersionFile (https://docs.exegia.co/core/models/corpus-version-file)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `path` | `String` | File path. |
| `kind` | `VersionFileKind` | Change kind. |

**Depends on** [VersionFileKind](/core/models/version-file-kind)

**Used by** [CorpusVersion](/core/models/corpus-version)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CorpusVersionFile.ts" href="/reference/models/CorpusVersionFile.ts">Download CorpusVersionFile.ts</a>

```typescript
/** One changed file in a corpus version. */
export interface CorpusVersionFile {
  /** File path. */
  path: string
  /** Change kind. */
  kind: VersionFileKind
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CorpusVersionFile.rs" href="/reference/models/CorpusVersionFile.rs">Download CorpusVersionFile.rs</a>

```rust
/// One changed file in a corpus version.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusVersionFile {
    /// File path.
    pub path: String,
    /// Change kind.
    pub kind: VersionFileKind,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CorpusVersionFile.py" href="/reference/models/CorpusVersionFile.py">Download CorpusVersionFile.py</a>

```python
CorpusVersionFile = TypedDict("CorpusVersionFile", {
    "path": "str",
    "kind": "VersionFileKind",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CorpusVersionFile.swift" href="/reference/models/CorpusVersionFile.swift">Download CorpusVersionFile.swift</a>

```swift
/// One changed file in a corpus version.
public struct CorpusVersionFile: Codable, Equatable, Sendable {
    /// File path.
    public var path: String
    /// Change kind.
    public var kind: VersionFileKind

    public init(path: String, kind: VersionFileKind) {
        self.path = path
        self.kind = kind
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CorpusVersionFile.kt" href="/reference/models/CorpusVersionFile.kt">Download CorpusVersionFile.kt</a>

```kotlin
@Serializable
data class CorpusVersionFile(
    val `path`: String,
    val `kind`: VersionFileKind,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CorpusVersionFile.cs" href="/reference/models/CorpusVersionFile.cs">Download CorpusVersionFile.cs</a>

```csharp
public record CorpusVersionFile
{
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("kind")]
    public required VersionFileKind @kind { get; init; }
}
```

</Tab>
</Tabs>
