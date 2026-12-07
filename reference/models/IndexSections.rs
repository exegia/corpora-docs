/// Hierarchical section index.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct IndexSections {
    /// Section level names.
    pub levels: Vec<String>,
    /// Top-level items.
    pub items: Vec<IndexItem>,
}
