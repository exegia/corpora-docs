/// Leaf content node carrying canonical text.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Block {
    /// Identity within the document.
    pub id: u64,
    /// Namespaced semantic role, such as text:paragraph or manuscript:line.
    pub kind: String,
    /// Canonical text to which byte offsets apply.
    pub text: String,
    /// Descriptive properties.
    pub metadata: Metadata,
}
