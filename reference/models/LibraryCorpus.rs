/// Published corpus in the library catalog.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct LibraryCorpus {
    /// Unique corpus identifier.
    pub uid: String,
    /// Display name.
    pub name: String,
    /// Primary language.
    pub language: Option<String>,
    /// Corpus type.
    #[serde(rename = "type")]
    pub r#type: Option<String>,
    /// Content category.
    pub category: Option<String>,
    /// Corpus version.
    pub version: String,
    /// Availability flag.
    pub available: bool,
}
