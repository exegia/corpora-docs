/// Owner-scoped export of a corpus report operation on an immutable source archive.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusReport {
    /// Digest of the worker version, input archive and operation options.
    pub cache_key: String,
    /// SHA-256 of the input ZIP bytes.
    pub source_digest: String,
    /// Report operation used to create the export.
    pub operation: String,
    /// Base64-encoded ZIP containing the portable report files.
    pub archive_base64: String,
    /// TEI validation outcome when applicable.
    pub validation_passed: Option<bool>,
}
