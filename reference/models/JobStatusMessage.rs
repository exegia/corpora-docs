/// ConversionJob.to_dict() - identical shape for polling and WS frames.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct JobStatusMessage {
    /// Job id.
    pub id: String,
    /// Input format.
    pub source_format: String,
    /// Original file name.
    pub name: String,
    /// Source-derived title; null while queued.
    pub display_name: Option<String>,
    /// Job status.
    pub status: JobStatus,
    /// Job creation time.
    pub created_at: i64,
    /// Processing start time.
    pub started_at: Option<i64>,
    /// Completion time.
    pub finished_at: Option<i64>,
    /// Error message.
    pub error: Option<String>,
    /// Log lines.
    pub logs: Vec<String>,
    /// Most recent log line.
    pub last_log: Option<String>,
    /// Slug of display_name, always *.corpus.
    pub result_filename: String,
    /// Archive available for download.
    pub download_ready: bool,
}
