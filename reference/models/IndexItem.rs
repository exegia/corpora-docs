/// Index entry with resolved children.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct IndexItem {
    /// Section title.
    pub title: String,
    /// Section reference.
    #[serde(rename = "ref")]
    pub r#ref: String,
    /// Node type.
    pub otype: Option<String>,
    /// Number of children.
    pub child_count: Option<i64>,
    /// Node count.
    pub nodes: Option<i64>,
    /// Word count.
    pub words: Option<i64>,
    /// Children truncated.
    pub truncated: Option<bool>,
    /// Child sections.
    pub children: Vec<SectionEntry>,
}
