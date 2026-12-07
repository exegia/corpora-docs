/// One toc.yml section row (mirrors corpus-archive's CorpusSection).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusTocSection {
    /// Section title.
    pub title: String,
    /// Node count.
    pub nodes: Option<i64>,
    /// Word count.
    pub words: Option<i64>,
}
