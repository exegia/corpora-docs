# LicenseStatus (https://docs.exegia.co/core/models/license-status)

## Values [#values]

`active` · `retired` · `superseded`

**Used by** [License](/core/models/license)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="LicenseStatus.ts" href="/reference/models/LicenseStatus.ts">Download LicenseStatus.ts</a>

```typescript
/** Lifecycle status of a licence. */
export type LicenseStatus = "active" | "retired" | "superseded"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="LicenseStatus.rs" href="/reference/models/LicenseStatus.rs">Download LicenseStatus.rs</a>

```rust
/// Lifecycle status of a licence.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LicenseStatus {
    /// `active`
    #[serde(rename = "active")]
    Active,
    /// `retired`
    #[serde(rename = "retired")]
    Retired,
    /// `superseded`
    #[serde(rename = "superseded")]
    Superseded,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="LicenseStatus.py" href="/reference/models/LicenseStatus.py">Download LicenseStatus.py</a>

```python
type LicenseStatus = Literal["active", "retired", "superseded"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="LicenseStatus.swift" href="/reference/models/LicenseStatus.swift">Download LicenseStatus.swift</a>

```swift
/// Lifecycle status of a licence.
public enum LicenseStatus: String, Codable, Equatable, Sendable {
    case active = "active"
    case retired = "retired"
    case superseded = "superseded"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="LicenseStatus.kt" href="/reference/models/LicenseStatus.kt">Download LicenseStatus.kt</a>

```kotlin
@Serializable
enum class LicenseStatus {
    @SerialName("active") Active,
    @SerialName("retired") Retired,
    @SerialName("superseded") Superseded
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="LicenseStatus.cs" href="/reference/models/LicenseStatus.cs">Download LicenseStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<LicenseStatus>))]
public enum LicenseStatus
{
    [JsonStringEnumMemberName("active")] Active,
    [JsonStringEnumMemberName("retired")] Retired,
    [JsonStringEnumMemberName("superseded")] Superseded
}
```

</Tab>
</Tabs>
