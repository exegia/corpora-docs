/// Bibliographic and descriptive metadata.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Metadata {
    /// Bibliographic title.
    pub title: Option<String>,
    /// Ordered creator names as supplied by the source.
    pub creators: Vec<String>,
    /// Language identifier as supplied; no normalization is imposed.
    pub language: Option<String>,
    /// Publisher name.
    pub publisher: Option<String>,
    /// Publication date, preserving uncertain or partial dates.
    pub date: Option<String>,
    /// Descriptive summary.
    pub description: Option<String>,
    /// External bibliographic identifier; distinct from domain identity.
    pub identifier: Option<String>,
    /// Rights or licence statement.
    pub rights: Option<String>,
    /// Subject terms.
    pub subjects: Vec<String>,
    /// Ordered, repeatable descriptive properties.
    pub properties: Vec<Property>,
}
