/// Corpus archive imported into a project, with conversion metadata from the corpora-py contract.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusDocument {
    /// Record identity.
    pub id: uuid::Uuid,
    /// Owning project.
    pub project_id: uuid::Uuid,
    /// Corpus name.
    pub name: String,
    /// Origin: upload or huggingface.
    pub source: CorpusSource,
    /// Storage path for uploads, the full URL for Hugging Face.
    pub path: String,
    /// Original filename.
    pub filename: Option<String>,
    /// Conversion job id for explore routes; null on uploads.
    pub job_id: Option<String>,
    /// Upload time.
    pub uploaded_at: chrono::DateTime<chrono::Utc>,
    /// Manifest type; null on legacy rows.
    pub corpus_type: Option<CorpusType>,
    /// source_format as sent to POST /convert (text-fabric, tei, ...).
    pub source_format: Option<String>,
    /// Licence from the manifest.
    pub licence: Option<String>,
    /// Language from the manifest.
    pub language: Option<String>,
    /// Archive size in bytes.
    pub size_bytes: Option<i64>,
    /// Document count.
    pub docs_count: Option<i64>,
    /// Total node count.
    pub nodes: Option<i64>,
    /// Total word count.
    pub words: Option<i64>,
    /// Processing status.
    pub status: Option<DocumentStatus>,
    /// Conversion completion time.
    pub converted_at: Option<chrono::DateTime<chrono::Utc>>,
    /// Manifest description, captured at conversion time.
    pub description: Option<String>,
    /// toc.yml section rows captured at conversion time.
    pub toc: Option<Vec<CorpusTocSection>>,
}
