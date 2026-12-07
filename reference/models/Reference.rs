/// Cross-reference to another corpus location.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Reference {
    /// Target corpus.
    pub corpus: String,
    /// Target document.
    pub document: String,
    /// Target node, or the whole document.
    pub node: Option<u64>,
    /// Optional Unicode scalar range; requires a block node.
    pub range: Option<TextRange>,
}
