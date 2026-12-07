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
