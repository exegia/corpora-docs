/// Discovery metadata from corpus manifests.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusDescriptor {
    /// Manifest display name.
    pub name: Option<String>,
    /// Manifest description.
    pub description: Option<String>,
    /// Manifest language identifier.
    pub language: Option<String>,
    /// Extensible manifest type.
    pub kind: Option<CorpusType>,
    /// Source corpus version; distinct from crate version.
    pub version: Option<String>,
    /// Manifest licence statement.
    pub licence: Option<String>,
}
