/// GET .../versions row - history.yml.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusVersion {
    /// Version id.
    pub id: String,
    /// Version label.
    pub label: String,
    /// Version title.
    pub title: String,
    /// Version timestamp.
    pub at: String,
    /// True for the current version.
    pub current: bool,
    /// Snapshot storage key.
    pub snapshot_key: Option<String>,
    /// Changed files.
    pub files: Option<Vec<CorpusVersionFile>>,
    /// Version notes.
    pub notes: Option<Vec<String>>,
}
