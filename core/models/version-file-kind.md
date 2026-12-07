# VersionFileKind (https://docs.exegia.co/core/models/version-file-kind)

## Values [#values]

`added` · `modified` · `deleted`

**Used by** [CorpusVersionFile](/core/models/corpus-version-file)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="VersionFileKind.ts" href="/reference/models/VersionFileKind.ts">Download VersionFileKind.ts</a>

```typescript
/** Kind of change recorded in a corpus version. */
export type VersionFileKind = "added" | "modified" | "deleted"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="VersionFileKind.rs" href="/reference/models/VersionFileKind.rs">Download VersionFileKind.rs</a>

```rust
/// Kind of change recorded in a corpus version.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum VersionFileKind {
    /// `added`
    #[serde(rename = "added")]
    Added,
    /// `modified`
    #[serde(rename = "modified")]
    Modified,
    /// `deleted`
    #[serde(rename = "deleted")]
    Deleted,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="VersionFileKind.py" href="/reference/models/VersionFileKind.py">Download VersionFileKind.py</a>

```python
type VersionFileKind = Literal["added", "modified", "deleted"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="VersionFileKind.swift" href="/reference/models/VersionFileKind.swift">Download VersionFileKind.swift</a>

```swift
/// Kind of change recorded in a corpus version.
public enum VersionFileKind: String, Codable, Equatable, Sendable {
    case added = "added"
    case modified = "modified"
    case deleted = "deleted"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="VersionFileKind.kt" href="/reference/models/VersionFileKind.kt">Download VersionFileKind.kt</a>

```kotlin
@Serializable
enum class VersionFileKind {
    @SerialName("added") Added,
    @SerialName("modified") Modified,
    @SerialName("deleted") Deleted
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="VersionFileKind.cs" href="/reference/models/VersionFileKind.cs">Download VersionFileKind.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<VersionFileKind>))]
public enum VersionFileKind
{
    [JsonStringEnumMemberName("added")] Added,
    [JsonStringEnumMemberName("modified")] Modified,
    [JsonStringEnumMemberName("deleted")] Deleted
}
```

</Tab>
</Tabs>
