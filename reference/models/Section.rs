/// Structural node containing ordered children.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Section {
    /// Identity within the document.
    pub id: u64,
    /// Namespaced semantic role, such as bible:chapter or paper:section.
    pub kind: String,
    /// Optional display title.
    pub title: Option<String>,
    /// Ordered nested sections and blocks.
    pub children: Vec<Node>,
    /// Descriptive properties.
    pub metadata: Metadata,
}
