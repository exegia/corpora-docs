/// A document content node: a structural section or a leaf block.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
#[serde(tag = "type", rename_all = "snake_case")]
pub enum Node {
    /// A `Section` node.
    Section(Section),
    /// A `Block` node.
    Block(Block),
}
