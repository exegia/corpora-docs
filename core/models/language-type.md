# LanguageType (https://docs.exegia.co/core/models/language-type)

## Values [#values]

`hebrew` · `greek` · `syriac` · `arabic` · `aramaic` · `protoCuneiform` · `akkadian` · `ugaritic` · `pali` · `latin` · `dutch` · `french` · `italian` · `english`

**Used by** [Project](/core/models/project)

## Language reference [#language-reference]

<Tabs items={["TypeScript","Rust","Python","Swift","Kotlin","C#"]}>
<Tab value="TypeScript">

Generated Core binding. <a download="LanguageType.ts" href="/reference/models/LanguageType.ts">Download LanguageType.ts</a>

```typescript
/** Source languages for scriptural works. */
export type LanguageType = "hebrew" | "greek" | "syriac" | "arabic" | "aramaic" | "protoCuneiform" | "akkadian" | "ugaritic" | "pali" | "latin" | "dutch" | "french" | "italian" | "english"
```

</Tab>
<Tab value="Rust">

Generated Core binding. <a download="LanguageType.rs" href="/reference/models/LanguageType.rs">Download LanguageType.rs</a>

```rust
/// Source languages for scriptural works.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum LanguageType {
    /// `hebrew`
    #[serde(rename = "hebrew")]
    Hebrew,
    /// `greek`
    #[serde(rename = "greek")]
    Greek,
    /// `syriac`
    #[serde(rename = "syriac")]
    Syriac,
    /// `arabic`
    #[serde(rename = "arabic")]
    Arabic,
    /// `aramaic`
    #[serde(rename = "aramaic")]
    Aramaic,
    /// `protoCuneiform`
    #[serde(rename = "protoCuneiform")]
    ProtoCuneiform,
    /// `akkadian`
    #[serde(rename = "akkadian")]
    Akkadian,
    /// `ugaritic`
    #[serde(rename = "ugaritic")]
    Ugaritic,
    /// `pali`
    #[serde(rename = "pali")]
    Pali,
    /// `latin`
    #[serde(rename = "latin")]
    Latin,
    /// `dutch`
    #[serde(rename = "dutch")]
    Dutch,
    /// `french`
    #[serde(rename = "french")]
    French,
    /// `italian`
    #[serde(rename = "italian")]
    Italian,
    /// `english`
    #[serde(rename = "english")]
    English,
}
```

</Tab>
<Tab value="Python">

Wire-shape example. <a download="LanguageType.py" href="/reference/models/LanguageType.py">Download LanguageType.py</a>

```python
type LanguageType = Literal["hebrew", "greek", "syriac", "arabic", "aramaic", "protoCuneiform", "akkadian", "ugaritic", "pali", "latin", "dutch", "french", "italian", "english"]
```

</Tab>
<Tab value="Swift">

Generated Core binding. <a download="LanguageType.swift" href="/reference/models/LanguageType.swift">Download LanguageType.swift</a>

```swift
/// Source languages for scriptural works.
public enum LanguageType: String, Codable, Equatable, Sendable {
    case hebrew = "hebrew"
    case greek = "greek"
    case syriac = "syriac"
    case arabic = "arabic"
    case aramaic = "aramaic"
    case protoCuneiform = "protoCuneiform"
    case akkadian = "akkadian"
    case ugaritic = "ugaritic"
    case pali = "pali"
    case latin = "latin"
    case dutch = "dutch"
    case french = "french"
    case italian = "italian"
    case english = "english"
}
```

</Tab>
<Tab value="Kotlin">

Wire-shape example. <a download="LanguageType.kt" href="/reference/models/LanguageType.kt">Download LanguageType.kt</a>

```kotlin
@Serializable
enum class LanguageType {
    @SerialName("hebrew") Hebrew,
    @SerialName("greek") Greek,
    @SerialName("syriac") Syriac,
    @SerialName("arabic") Arabic,
    @SerialName("aramaic") Aramaic,
    @SerialName("protoCuneiform") ProtoCuneiform,
    @SerialName("akkadian") Akkadian,
    @SerialName("ugaritic") Ugaritic,
    @SerialName("pali") Pali,
    @SerialName("latin") Latin,
    @SerialName("dutch") Dutch,
    @SerialName("french") French,
    @SerialName("italian") Italian,
    @SerialName("english") English
}
```

</Tab>
<Tab value="C#">

Wire-shape example. <a download="LanguageType.cs" href="/reference/models/LanguageType.cs">Download LanguageType.cs</a>

```csharp
[JsonConverter(typeof(JsonStringEnumConverter<LanguageType>))]
public enum LanguageType
{
    [JsonStringEnumMemberName("hebrew")] Hebrew,
    [JsonStringEnumMemberName("greek")] Greek,
    [JsonStringEnumMemberName("syriac")] Syriac,
    [JsonStringEnumMemberName("arabic")] Arabic,
    [JsonStringEnumMemberName("aramaic")] Aramaic,
    [JsonStringEnumMemberName("protoCuneiform")] ProtoCuneiform,
    [JsonStringEnumMemberName("akkadian")] Akkadian,
    [JsonStringEnumMemberName("ugaritic")] Ugaritic,
    [JsonStringEnumMemberName("pali")] Pali,
    [JsonStringEnumMemberName("latin")] Latin,
    [JsonStringEnumMemberName("dutch")] Dutch,
    [JsonStringEnumMemberName("french")] French,
    [JsonStringEnumMemberName("italian")] Italian,
    [JsonStringEnumMemberName("english")] English
}
```

</Tab>
</Tabs>
