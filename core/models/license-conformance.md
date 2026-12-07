# LicenseConformance (https://docs.exegia.co/core/models/license-conformance)

## Values [#values]

`not reviewed` · `approved` · `rejected`

**Used by** [License](/core/models/license)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="LicenseConformance.ts" href="/reference/models/LicenseConformance.ts">Download LicenseConformance.ts</a>

```typescript
/** Open Definition / OSD review verdict. */
export type LicenseConformance = "not reviewed" | "approved" | "rejected"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="LicenseConformance.rs" href="/reference/models/LicenseConformance.rs">Download LicenseConformance.rs</a>

```rust
/// Open Definition / OSD review verdict.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LicenseConformance {
    /// `not reviewed`
    #[serde(rename = "not reviewed")]
    NotReviewed,
    /// `approved`
    #[serde(rename = "approved")]
    Approved,
    /// `rejected`
    #[serde(rename = "rejected")]
    Rejected,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="LicenseConformance.py" href="/reference/models/LicenseConformance.py">Download LicenseConformance.py</a>

```python
type LicenseConformance = Literal["not reviewed", "approved", "rejected"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="LicenseConformance.swift" href="/reference/models/LicenseConformance.swift">Download LicenseConformance.swift</a>

```swift
/// Open Definition / OSD review verdict.
public enum LicenseConformance: String, Codable, Equatable, Sendable {
    case notReviewed = "not reviewed"
    case approved = "approved"
    case rejected = "rejected"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="LicenseConformance.kt" href="/reference/models/LicenseConformance.kt">Download LicenseConformance.kt</a>

```kotlin
@Serializable
enum class LicenseConformance {
    @SerialName("not reviewed") NotReviewed,
    @SerialName("approved") Approved,
    @SerialName("rejected") Rejected
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="LicenseConformance.cs" href="/reference/models/LicenseConformance.cs">Download LicenseConformance.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<LicenseConformance>))]
public enum LicenseConformance
{
    [JsonStringEnumMemberName("not reviewed")] NotReviewed,
    [JsonStringEnumMemberName("approved")] Approved,
    [JsonStringEnumMemberName("rejected")] Rejected
}
```

</Tab>
</Tabs>
