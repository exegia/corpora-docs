/// A single document within a corpus.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Document {
    /// Identity within its corpus.
    pub id: String,
    /// Optional display title.
    pub title: Option<String>,
    /// Ordered document content.
    pub children: Vec<Node>,
    /// Descriptive properties.
    pub metadata: Metadata,
    /// Origin and transformations of this document.
    pub provenance: Vec<Provenance>,
}
