/// One commit from the corpus' nested .git, newest first.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusCommit {
    /// Commit record identity.
    pub id: uuid::Uuid,
    /// Parent corpus document.
    pub document_id: uuid::Uuid,
    /// Commit SHA.
    pub sha: String,
    /// Commit message.
    pub message: String,
    /// Author name.
    pub author_name: Option<String>,
    /// Author email.
    pub author_email: Option<String>,
    /// Branch name.
    pub branch: Option<String>,
    /// Commit timestamp.
    pub committed_at: Option<chrono::DateTime<chrono::Utc>>,
}
