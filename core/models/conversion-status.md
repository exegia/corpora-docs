# ConversionStatus (https://docs.exegia.co/core/models/conversion-status)

## Values [#values]

`uploading` · `queued` · `converting` · `validating` · `ready` · `success` · `error`

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="ConversionStatus.ts" href="/reference/models/ConversionStatus.ts">Download ConversionStatus.ts</a>

```typescript
/** Client-side conversion tracking (corpora-py UploadStatus). */
export type ConversionStatus = "uploading" | "queued" | "converting" | "validating" | "ready" | "success" | "error"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="ConversionStatus.rs" href="/reference/models/ConversionStatus.rs">Download ConversionStatus.rs</a>

```rust
/// Client-side conversion tracking (corpora-py UploadStatus).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ConversionStatus {
    /// `uploading`
    #[serde(rename = "uploading")]
    Uploading,
    /// `queued`
    #[serde(rename = "queued")]
    Queued,
    /// `converting`
    #[serde(rename = "converting")]
    Converting,
    /// `validating`
    #[serde(rename = "validating")]
    Validating,
    /// `ready`
    #[serde(rename = "ready")]
    Ready,
    /// `success`
    #[serde(rename = "success")]
    Success,
    /// `error`
    #[serde(rename = "error")]
    Error,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="ConversionStatus.py" href="/reference/models/ConversionStatus.py">Download ConversionStatus.py</a>

```python
type ConversionStatus = Literal["uploading", "queued", "converting", "validating", "ready", "success", "error"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="ConversionStatus.swift" href="/reference/models/ConversionStatus.swift">Download ConversionStatus.swift</a>

```swift
/// Client-side conversion tracking (corpora-py UploadStatus).
public enum ConversionStatus: String, Codable, Equatable, Sendable {
    case uploading = "uploading"
    case queued = "queued"
    case converting = "converting"
    case validating = "validating"
    case ready = "ready"
    case success = "success"
    case error = "error"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="ConversionStatus.kt" href="/reference/models/ConversionStatus.kt">Download ConversionStatus.kt</a>

```kotlin
@Serializable
enum class ConversionStatus {
    @SerialName("uploading") Uploading,
    @SerialName("queued") Queued,
    @SerialName("converting") Converting,
    @SerialName("validating") Validating,
    @SerialName("ready") Ready,
    @SerialName("success") Success,
    @SerialName("error") Error
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="ConversionStatus.cs" href="/reference/models/ConversionStatus.cs">Download ConversionStatus.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<ConversionStatus>))]
public enum ConversionStatus
{
    [JsonStringEnumMemberName("uploading")] Uploading,
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("converting")] Converting,
    [JsonStringEnumMemberName("validating")] Validating,
    [JsonStringEnumMemberName("ready")] Ready,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}
```

</Tab>
</Tabs>
