# License (https://docs.exegia.co/core/models/license)

## Properties [#properties]

| Wire key | Type | Purpose |
| --- | --- | --- |
| `id` | `String` | SPDX or custom identifier. |
| `title` | `String` | Licence title. |
| `url` | `String?` | Reference URL. |
| `domain_content` | `bool` | Applies to content. |
| `domain_data` | `bool` | Applies to data. |
| `domain_software` | `bool` | Applies to software. |
| `family` | `String?` | Licence family (CC, GPL, ...). |
| `maintainer` | `String?` | Maintaining organization. |
| `status` | `LicenseStatus` | Lifecycle status. |
| `is_generic` | `bool` | Generic licence flag. |
| `legacy_ids` | `String[]?` | Previous identifiers. |
| `od_conformance` | `LicenseConformance?` | Open Definition conformance. |
| `osd_conformance` | `LicenseConformance?` | Open Source Definition conformance. |
| `full_text` | `String?` | Downloaded or edited licence text, null until first fetched. |
| `created_at` | `Timestamp` | Creation time. |
| `updated_at` | `Timestamp?` | Last update time. |

**Depends on** [LicenseConformance](/core/models/license-conformance), [LicenseStatus](/core/models/license-status), [Timestamp](/core/models/timestamp)

**Used by** [ProjectLicense](/core/models/project-license)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="License.ts" href="/reference/models/License.ts">Download License.ts</a>

```typescript
/** Licence catalog entry. */
export interface License {
  /** SPDX or custom identifier. */
  id: string
  /** Licence title. */
  title: string
  /** Reference URL. */
  url: string | null
  /** Applies to content. */
  domainContent: boolean
  /** Applies to data. */
  domainData: boolean
  /** Applies to software. */
  domainSoftware: boolean
  /** Licence family (CC, GPL, ...). */
  family: string | null
  /** Maintaining organization. */
  maintainer: string | null
  /** Lifecycle status. */
  status: LicenseStatus
  /** Generic licence flag. */
  isGeneric: boolean
  /** Previous identifiers. */
  legacyIds: string[] | null
  /** Open Definition conformance. */
  odConformance: LicenseConformance | null
  /** Open Source Definition conformance. */
  osdConformance: LicenseConformance | null
  /** Downloaded or edited licence text, null until first fetched. */
  fullText: string | null
  /** Creation time. */
  createdAt: string
  /** Last update time. */
  updatedAt: string | null
}
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="License.rs" href="/reference/models/License.rs">Download License.rs</a>

```rust
/// Licence catalog entry.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct License {
    /// SPDX or custom identifier.
    pub id: String,
    /// Licence title.
    pub title: String,
    /// Reference URL.
    pub url: Option<String>,
    /// Applies to content.
    pub domain_content: bool,
    /// Applies to data.
    pub domain_data: bool,
    /// Applies to software.
    pub domain_software: bool,
    /// Licence family (CC, GPL, ...).
    pub family: Option<String>,
    /// Maintaining organization.
    pub maintainer: Option<String>,
    /// Lifecycle status.
    pub status: LicenseStatus,
    /// Generic licence flag.
    pub is_generic: bool,
    /// Previous identifiers.
    pub legacy_ids: Option<Vec<String>>,
    /// Open Definition conformance.
    pub od_conformance: Option<LicenseConformance>,
    /// Open Source Definition conformance.
    pub osd_conformance: Option<LicenseConformance>,
    /// Downloaded or edited licence text, null until first fetched.
    pub full_text: Option<String>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last update time.
    pub updated_at: Option<chrono::DateTime<chrono::Utc>>,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="License.py" href="/reference/models/License.py">Download License.py</a>

```python
License = TypedDict("License", {
    "id": "str",
    "title": "str",
    "url": "str | None",
    "domain_content": "bool",
    "domain_data": "bool",
    "domain_software": "bool",
    "family": "str | None",
    "maintainer": "str | None",
    "status": "LicenseStatus",
    "is_generic": "bool",
    "legacy_ids": "list[str] | None",
    "od_conformance": "LicenseConformance | None",
    "osd_conformance": "LicenseConformance | None",
    "full_text": "str | None",
    "created_at": "str",
    "updated_at": "str | None",
})
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="License.swift" href="/reference/models/License.swift">Download License.swift</a>

```swift
/// Licence catalog entry.
public struct License: Codable, Equatable, Sendable {
    /// SPDX or custom identifier.
    public var id: String
    /// Licence title.
    public var title: String
    /// Reference URL.
    public var url: String?
    /// Applies to content.
    public var domainContent: Bool
    /// Applies to data.
    public var domainData: Bool
    /// Applies to software.
    public var domainSoftware: Bool
    /// Licence family (CC, GPL, ...).
    public var family: String?
    /// Maintaining organization.
    public var maintainer: String?
    /// Lifecycle status.
    public var status: LicenseStatus
    /// Generic licence flag.
    public var isGeneric: Bool
    /// Previous identifiers.
    public var legacyIds: [String]?
    /// Open Definition conformance.
    public var odConformance: LicenseConformance?
    /// Open Source Definition conformance.
    public var osdConformance: LicenseConformance?
    /// Downloaded or edited licence text, null until first fetched.
    public var fullText: String?
    /// Creation time.
    public var createdAt: Date
    /// Last update time.
    public var updatedAt: Date?

    private enum CodingKeys: String, CodingKey {
        case id
        case title
        case url
        case domainContent = "domain_content"
        case domainData = "domain_data"
        case domainSoftware = "domain_software"
        case family
        case maintainer
        case status
        case isGeneric = "is_generic"
        case legacyIds = "legacy_ids"
        case odConformance = "od_conformance"
        case osdConformance = "osd_conformance"
        case fullText = "full_text"
        case createdAt = "created_at"
        case updatedAt = "updated_at"
    }

    public init(id: String, title: String, url: String? = nil, domainContent: Bool, domainData: Bool, domainSoftware: Bool, family: String? = nil, maintainer: String? = nil, status: LicenseStatus, isGeneric: Bool, legacyIds: [String]? = nil, odConformance: LicenseConformance? = nil, osdConformance: LicenseConformance? = nil, fullText: String? = nil, createdAt: Date, updatedAt: Date? = nil) {
        self.id = id
        self.title = title
        self.url = url
        self.domainContent = domainContent
        self.domainData = domainData
        self.domainSoftware = domainSoftware
        self.family = family
        self.maintainer = maintainer
        self.status = status
        self.isGeneric = isGeneric
        self.legacyIds = legacyIds
        self.odConformance = odConformance
        self.osdConformance = osdConformance
        self.fullText = fullText
        self.createdAt = createdAt
        self.updatedAt = updatedAt
    }
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="License.kt" href="/reference/models/License.kt">Download License.kt</a>

```kotlin
@Serializable
data class License(
    val `id`: String,
    val `title`: String,
    val `url`: String?,
    val `domain_content`: Boolean,
    val `domain_data`: Boolean,
    val `domain_software`: Boolean,
    val `family`: String?,
    val `maintainer`: String?,
    val `status`: LicenseStatus,
    val `is_generic`: Boolean,
    val `legacy_ids`: List<String>?,
    val `od_conformance`: LicenseConformance?,
    val `osd_conformance`: LicenseConformance?,
    val `full_text`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="License.cs" href="/reference/models/License.cs">Download License.cs</a>

```csharp
public record License
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("url")]
    public required string? @url { get; init; }
    [JsonPropertyName("domain_content")]
    public required bool @domain_content { get; init; }
    [JsonPropertyName("domain_data")]
    public required bool @domain_data { get; init; }
    [JsonPropertyName("domain_software")]
    public required bool @domain_software { get; init; }
    [JsonPropertyName("family")]
    public required string? @family { get; init; }
    [JsonPropertyName("maintainer")]
    public required string? @maintainer { get; init; }
    [JsonPropertyName("status")]
    public required LicenseStatus @status { get; init; }
    [JsonPropertyName("is_generic")]
    public required bool @is_generic { get; init; }
    [JsonPropertyName("legacy_ids")]
    public required List<string>? @legacy_ids { get; init; }
    [JsonPropertyName("od_conformance")]
    public required LicenseConformance? @od_conformance { get; init; }
    [JsonPropertyName("osd_conformance")]
    public required LicenseConformance? @osd_conformance { get; init; }
    [JsonPropertyName("full_text")]
    public required string? @full_text { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}
```

</Tab>
</Tabs>
