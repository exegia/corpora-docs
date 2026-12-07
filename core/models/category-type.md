# CategoryType (https://docs.exegia.co/core/models/category-type)

## Values [#values]

`biblical` · `religious` · `literary` · `historical` · `paratext`

**Used by** [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="CategoryType.ts" href="/reference/models/CategoryType.ts">Download CategoryType.ts</a>

```typescript
/** Content category for categorized book types. */
export type CategoryType = "biblical" | "religious" | "literary" | "historical" | "paratext"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="CategoryType.rs" href="/reference/models/CategoryType.rs">Download CategoryType.rs</a>

```rust
/// Content category for categorized book types.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CategoryType {
    /// `biblical`
    #[serde(rename = "biblical")]
    Biblical,
    /// `religious`
    #[serde(rename = "religious")]
    Religious,
    /// `literary`
    #[serde(rename = "literary")]
    Literary,
    /// `historical`
    #[serde(rename = "historical")]
    Historical,
    /// `paratext`
    #[serde(rename = "paratext")]
    Paratext,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="CategoryType.py" href="/reference/models/CategoryType.py">Download CategoryType.py</a>

```python
type CategoryType = Literal["biblical", "religious", "literary", "historical", "paratext"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="CategoryType.swift" href="/reference/models/CategoryType.swift">Download CategoryType.swift</a>

```swift
/// Content category for categorized book types.
public enum CategoryType: String, Codable, Equatable, Sendable {
    case biblical = "biblical"
    case religious = "religious"
    case literary = "literary"
    case historical = "historical"
    case paratext = "paratext"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="CategoryType.kt" href="/reference/models/CategoryType.kt">Download CategoryType.kt</a>

```kotlin
@Serializable
enum class CategoryType {
    @SerialName("biblical") Biblical,
    @SerialName("religious") Religious,
    @SerialName("literary") Literary,
    @SerialName("historical") Historical,
    @SerialName("paratext") Paratext
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="CategoryType.cs" href="/reference/models/CategoryType.cs">Download CategoryType.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<CategoryType>))]
public enum CategoryType
{
    [JsonStringEnumMemberName("biblical")] Biblical,
    [JsonStringEnumMemberName("religious")] Religious,
    [JsonStringEnumMemberName("literary")] Literary,
    [JsonStringEnumMemberName("historical")] Historical,
    [JsonStringEnumMemberName("paratext")] Paratext
}
```

</Tab>
</Tabs>
