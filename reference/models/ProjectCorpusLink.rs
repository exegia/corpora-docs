/// Library corpora loaded alongside a project's dataset.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ProjectCorpusLink {
    /// Project.
    pub project_id: uuid::Uuid,
    /// Library corpus.
    pub corpus_id: String,
    /// Link creation time.
    pub linked_at: chrono::DateTime<chrono::Utc>,
}
