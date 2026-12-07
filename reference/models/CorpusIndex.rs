/// GET .../index response.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusIndex {
    /// Raw table of contents.
    pub toc: serde_json::Value,
    /// Section hierarchy.
    pub sections: Option<IndexSections>,
    /// Node type statistics.
    pub node_types: Vec<NodeTypeCount>,
}
